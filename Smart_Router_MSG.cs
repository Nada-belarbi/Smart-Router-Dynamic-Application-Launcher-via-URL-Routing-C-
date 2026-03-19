using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Windows.Forms;

namespace Smart_Router
{
    internal class Smart_Router_MSG
    {
        // Constantes internes
        private const string ContextFolderPath = @"C:\Temp";
        private const string ContextFileName = "Current_Context.txt";

        // Journalisation centralisée
        private readonly LOGS logs = new LOGS();

        // Récupère dans App.config la configuration liée à un TOPIC.
        // Format attendu : "ApplicationPath||FORMAT_ARGUMENT"
        public (string Topic, string Application, string Argument) Comparer_Argument(string TOPIC)
        {
            string Topic = "";
            string Application = "";
            string Argument = "";

            try
            {
                string value = ConfigurationManager.AppSettings[TOPIC];

                if (!string.IsNullOrWhiteSpace(value))
                {
                    string[] parts = value.Split(new[] { "||" }, StringSplitOptions.None);

                    Topic = TOPIC;
                    Application = parts.Length > 0 ? parts[0].Trim() : "";
                    Argument = parts.Length > 1 ? parts[1].Trim() : "";
                }
                else
                {
                    MessageBox.Show("Topic introuvable dans App.config : " + TOPIC);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lecture App.config : " + ex.Message);
            }

            return (Topic, Application, Argument);
        }

        // Lance l'application cible avec les arguments construits.
        public void Lancer_Application(string cheminExe, string arguments)
        {
            try
            {
                var processStartInfo = new System.Diagnostics.ProcessStartInfo
                {
                    FileName = cheminExe,
                    Arguments = arguments,
                    UseShellExecute = true,
                    WorkingDirectory = Path.GetDirectoryName(cheminExe)
                };

                System.Diagnostics.Process.Start(processStartInfo);
                logs.writeLog($"Application {cheminExe} lancée avec arguments : {arguments}", "historique");
            }
            catch (Exception ex)
            {
                logs.writeLog($"Code_1: Erreur lors du lancement de l'application {cheminExe} : {ex.Message}", "log");
                MessageBox.Show("Arguments eronnés, veuillez contacter l'équipe support", "Erreur: Code_1", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Génère un fichier de contexte texte pour l'application cible.
        // La signature est conservée pour compatibilité, même si application/topic ne sont pas exploités ici.
        private void GenererMessageTxt(string application, string topic, string[] argsArray)
        {
            try
            {
                if (!Directory.Exists(ContextFolderPath))
                {
                    Directory.CreateDirectory(ContextFolderPath);
                }

                string filePath = Path.Combine(ContextFolderPath, ContextFileName);

                using (StreamWriter writer = new StreamWriter(filePath, false))
                {
                    writer.WriteLine("[CONTEXT]");
                    writer.WriteLine();

                    foreach (string arg in argsArray)
                    {
                        int separatorIndex = arg.IndexOf(':');

                        if (separatorIndex > 0)
                        {
                            string key = arg.Substring(0, separatorIndex).Trim();
                            string value = arg.Substring(separatorIndex + 1).Trim();
                            writer.WriteLine($"{key}={value}");
                        }
                        else
                        {
                            writer.WriteLine(arg);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                logs.writeLog($"Erreur génération fichier contexte : {ex.Message}", "log");
                MessageBox.Show("Erreur lors de la génération du fichier de contexte.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Point d'entrée principal : lit l'argument reçu, valide le contenu,
        // construit les arguments attendus par l'application cible, puis lance cette application.
        public void Lire_Argument(string[] args)
        {
            if (args.Length == 0 || string.IsNullOrWhiteSpace(args[0]))
            {
                logs.writeLog("Code_2: Aucun paramètre reçu.", "log");
                MessageBox.Show("Arguments eronnés, veuillez contacter l'équipe support", "Erreur: Code_2", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string parametre = args[0];
            logs.writeLog($"Paramètre reçu : {parametre}", "trace");

            Uri uri;
            if (!Uri.TryCreate(parametre, UriKind.Absolute, out uri))
            {
                logs.writeLog($"Code_3: Format du paramètre incorrect : {parametre}", "log");
                MessageBox.Show("Arguments eronnés, veuillez contacter l'équipe support", "Erreur: Code_3", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var queryParams = HttpUtility.ParseQueryString(uri.Query);

            string EnvSms = queryParams["ENV"];
            string EnvMEs = Environment.GetEnvironmentVariable("DB_ROOT");
            string CibleEnvSms = ConfigurationManager.AppSettings[EnvMEs];

            if (CibleEnvSms != EnvSms)
            {
                logs.writeLog("Code_7: Les environements ne sont pas alignés entre SmartShop et MES", "log");
                MessageBox.Show("Les environements ne sont pas alignés entre SmartShop et MES .", "Erreur: Code_7", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string topicValeur = queryParams["TOPIC"];

            if (string.IsNullOrEmpty(topicValeur))
            {
                logs.writeLog("Code_4: Topic introuvable dans l'URL.", "log");
                MessageBox.Show("Arguments eronnés, veuillez contacter l'équipe support : Topic introuvable", "Erreur: Code_4", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var (topic, application, argumentBase) = Comparer_Argument(topicValeur);

            if (string.IsNullOrEmpty(application))
            {
                logs.writeLog($"Code_5: Aucune application trouvée pour le topic : {topicValeur}", "log");
                MessageBox.Show("Arguments eronnés, veuillez contacter l'équipe support : Aucune application trouvée", "Erreur: Code_5", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            logs.writeLog($"BDD : Topic={topic}, Application={application}, FormatArgument={argumentBase}", "trace");

            string formatFinal = argumentBase;

            // Extraction des noms d'arguments depuis le format de base.
            var matches = Regex.Matches(argumentBase, @"[A-Za-z0-9_]+");
            var nomArguments = matches.Cast<Match>()
                                      .SelectMany(m => m.Value.Split('_'))
                                      .Distinct()
                                      .OrderByDescending(s => s.Length)
                                      .ToList();

            foreach (var nom in nomArguments)
            {
                string valeur = queryParams[nom];
                string valueparam = ConfigurationManager.AppSettings[nom];

                if (string.IsNullOrEmpty(valueparam))
                {
                    valueparam = "NO";
                }

                if (!nom.Contains("fix"))
                {
                    if (string.IsNullOrEmpty(valeur) && valueparam == "NO")
                    {
                        logs.writeLog($"Code_6: Valeur manquante pour l'argument '{nom}'.", "log");
                        MessageBox.Show("Arguments eronnés, veuillez contacter l'équipe support.", "Erreur: Code_6", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                else
                {
                    valeur = nom.Replace("fix", "");
                }

                // Remplacement sécurisé des variables dans le format final.
                formatFinal = Regex.Replace(
                    formatFinal,
                    $@"(?<![A-Za-z0-9_]){Regex.Escape(nom)}(?![A-Za-z0-9_])|(?<=_){Regex.Escape(nom)}(?=_)|(?<=_){Regex.Escape(nom)}\b|\b{Regex.Escape(nom)}(?=_)",
                    valeur
                );
            }

            logs.writeLog($"Arguments formatés pour lancement : {formatFinal}", "trace");

            Lancer_Application(application, formatFinal);
            logs.writeLog($"Redirection terminée pour Topic={topic} vers Application={application}", "historique");

            var argumentsDict = queryParams.AllKeys
                                           .Where(k => k != null)
                                           .ToDictionary(k => k, k => queryParams[k]);

            string[] argsArray = argumentsDict.Select(kvp => $"{kvp.Key} : {kvp.Value}").ToArray();
            GenererMessageTxt(application, topic, argsArray);
        }
    }
}