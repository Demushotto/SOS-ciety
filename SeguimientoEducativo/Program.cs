using System;
using System.Windows.Forms;
using SeguiminrioEducativo.Presentacion;
using SeguimientoEducativo.Presentacion;

namespace SeGuiminrioEducativo
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Login del docente que entra (ID, nombre y contraseña).
            var login = new FrmLoginDocente();
            if (login.ShowDialog() == DialogResult.OK)
            {
                Application.Run(new FrmPrincipal(
                    login.NombreDocente, login.IdDocente.ToString()));
            }
        }
    }
}

