using System;
using System.Windows.Forms;

namespace LaHueseraEscritorio
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación de escritorio La Huesera.
        /// Inicia por el Control de Acceso (LoginForm) contactado con el API.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LoginForm());
        }
    }
}
