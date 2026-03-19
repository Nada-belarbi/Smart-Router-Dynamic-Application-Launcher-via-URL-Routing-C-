using Smart_Router;
using System;
using System.Windows.Forms;

class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        try
        {
            Smart_Router_MSG smartRouter = new Smart_Router_MSG();
            smartRouter.Lire_Argument(args);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Code_7", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}