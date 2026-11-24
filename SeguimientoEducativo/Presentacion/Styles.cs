using System;
using System.Drawing;
using System.Windows.Forms;

namespace SeguiminrioEducativo.Presentacion
{
    /// <summary>Utilidades compartidas de estilo para los forms.</summary>
    internal static class Styles
    {
        public static Color Hex(string c) => ColorTranslator.FromHtml(c);

        public static Font F(string fuente, float tamano)
        {
            try { return new Font(fuente, tamano); }
            catch (Exception) { return new Font("Segoe UI", tamano); }
        }
    }
}
