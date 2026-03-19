using System;
using System.Configuration;
using System.IO;
using System.Threading.Tasks;

namespace Smart_Router
{
    internal class LOGS
    {
        private readonly string logP = ConfigurationManager.AppSettings["logprobleme"];
        private readonly string logT = ConfigurationManager.AppSettings["logtrace"];
        private readonly string logH = ConfigurationManager.AppSettings["loghistorique"];
        private readonly string logEnabled = ConfigurationManager.AppSettings["logEnabled"];

        // Ecriture d'un log de problème
        private async Task logProbleme(string message, string logFilePath)
        {
            using (StreamWriter sw = File.AppendText(logFilePath))
            {
                await sw.WriteLineAsync(message + "  date:" + DateTime.Now.ToString());
            }
        }

        // Ecriture d'un log de trace
        private async Task logTrace(string message, string logFilePath)
        {
            using (StreamWriter sw = File.AppendText(logFilePath))
            {
                await sw.WriteLineAsync(message + "  date:" + DateTime.Now.ToString());
            }
        }

        // Ecriture d'un log historique
        private async Task logHistorique(string message, string logFilePath)
        {
            using (StreamWriter sw = File.AppendText(logFilePath))
            {
                await sw.WriteLineAsync(message + "  date:" + DateTime.Now.ToString());
            }
        }

        // Vérifie l'état des logs avant écriture
        public void writeLog(string message, string type)
        {
            if (logEnabled == "0")
            {
                return;
            }

            if (logEnabled != "1")
            {
                return;
            }

            try
            {
                string hostname = Environment.MachineName;
                string formattedMessage = $"[{hostname}] {message}";
                string logFilePath = string.Empty;
                Task writeTask = null;

                if (type == "log" && ConfigurationManager.AppSettings["logproblemeState"] == "true")
                {
                    if (string.IsNullOrWhiteSpace(logP))
                        return;

                    Directory.CreateDirectory(logP);
                    logFilePath = Path.Combine(logP, $"{type}{DateTime.Now:dd-MM-yyyy}.log");
                    writeTask = logProbleme(formattedMessage, logFilePath);
                }
                else if (type == "trace" && ConfigurationManager.AppSettings["logtraceState"] == "true")
                {
                    if (string.IsNullOrWhiteSpace(logT))
                        return;

                    Directory.CreateDirectory(logT);
                    logFilePath = Path.Combine(logT, $"{type}{DateTime.Now:dd-MM-yyyy}.log");
                    writeTask = logTrace(formattedMessage, logFilePath);
                }
                else if (type == "historique" && ConfigurationManager.AppSettings["loghistoriqueState"] == "true")
                {
                    if (string.IsNullOrWhiteSpace(logH))
                        return;

                    Directory.CreateDirectory(logH);
                    logFilePath = Path.Combine(logH, $"{type}{DateTime.Now:dd-MM-yyyy}.log");
                    writeTask = logHistorique(formattedMessage, logFilePath);
                }

                if (writeTask != null)
                {
                    writeTask.GetAwaiter().GetResult();
                }
            }
            catch
            {
                // On évite qu'une erreur de log bloque l'application.
            }
        }
    }
}