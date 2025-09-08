using System;
using System.Windows.Forms;

namespace GestorRestaurante
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm()); // Inicia con el menú principal
        }
    }
}
