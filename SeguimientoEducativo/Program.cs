using System;
using System.Windows.Forms;
using SeguimientoEducativo.Presentacion;

namespace SeguimientoEducativo
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Login del docente que entra (ID, nombre y contrasena).
            var login = new FrmLoginDocente();
            if (login.ShowDialog() == DialogResult.OK)
            {
                // Despues del login se abre el menu del docente
                // con las opciones "Lista" e "Info de estudiante".
                Application.Run(new FrmMenuDocente(
                    login.NombreDocente, login.IdDocente));
            }
        }
    }
}
