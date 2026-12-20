using System;
using System.Windows.Forms;

namespace ComercialElProgreso
{
    internal static class Programa
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            if (!InicializadorBD.Asegurar()) return;
            Application.Run(new frmPrincipal());
        }
    }
}
