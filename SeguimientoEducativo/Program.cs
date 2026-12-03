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

            // Ciclo de sesión: seleccionar rol -> iniciar sesión -> lista.
            // Al cerrar la lista se vuelve a la selección de rol.
            while (true)
            {
                var seleccion = new FrmSeleccionRol();
                if (seleccion.ShowDialog() != DialogResult.OK)
                    return;

                var login = new FrmLoginDocente(seleccion.EsAdmin);
                if (login.ShowDialog() != DialogResult.OK)
                    continue;

                Application.Run(new FrmListaEstudiantes(
                    login.NombreDocente, login.IdDocente, seleccion.EsAdmin));
            }
        }
    }
}
