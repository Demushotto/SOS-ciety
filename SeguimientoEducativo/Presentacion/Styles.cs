using System;
using System.Drawing;
using System.Windows.Forms;

namespace SeguimientoEducativo.Presentacion
{
    /// <summary>Utilidades y colores compartidos por las ventanas.</summary>
    internal static class Styles
    {
        public static readonly Color Navy = Hex("#0F2A52");
        public static readonly Color NavyClaro = Hex("#1E3F73");
        public static readonly Color Fondo = Hex("#F4F6FA");
        public static readonly Color Blanco = Color.White;
        public static readonly Color Gris = Hex("#4B5563");
        public static readonly Color GrisSuave = Hex("#6B7280");
        public static readonly Color GrisClaro = Hex("#E5E7EB");
        public static readonly Color Borde = Hex("#E1E6EE");
        public static readonly Color Azul = Hex("#1D4ED8");
        public static readonly Color AzulSuave = Hex("#EFF6FF");
        public static readonly Color Rojo = Hex("#D62F2F");
        public static readonly Color Amarillo = Hex("#F5B800");
        public static readonly Color Verde = Hex("#15803D");
        public static readonly Color Texto = Hex("#111827");
        public static readonly Color TextoSuave = Hex("#B8C4DA");

        public const string Iconos = "Segoe MDL2 Assets";

        public static Color Hex(string c) => ColorTranslator.FromHtml(c);

        public static Font F(string fuente, float tamano)
        {
            try { return new Font(fuente, tamano); }
            catch (Exception) { return new Font("Segoe UI", tamano); }
        }

        public static Font F(string fuente, float tamano, FontStyle estilo)
        {
            try { return new Font(fuente, tamano, estilo); }
            catch (Exception) { return new Font("Segoe UI", tamano, estilo); }
        }

        /// <summary>Etiqueta transparente con posición absoluta.</summary>
        public static Label Etiqueta(string texto, string fuente, float tamano,
                                     Color color, int x, int y)
        {
            return new Label
            {
                Text = texto,
                Font = F(fuente, tamano),
                ForeColor = color,
                AutoSize = true,
                BackColor = Color.Transparent,
                Location = new Point(x, y)
            };
        }

        /// <summary>Etiqueta transparente con posición absoluta y negrita.</summary>
        public static Label EtiquetaFuerte(string texto, float tamano,
                                           Color color, int x, int y)
        {
            return new Label
            {
                Text = texto,
                Font = F("Segoe UI Semibold", tamano),
                ForeColor = color,
                AutoSize = true,
                BackColor = Color.Transparent,
                Location = new Point(x, y)
            };
        }

        /// <summary>Botón plano de acción principal.</summary>
        public static Button Boton(string texto, Color fondo, Color letra)
        {
            var b = new Button
            {
                Text = texto,
                Height = 40,
                FlatStyle = FlatStyle.Flat,
                BackColor = fondo,
                ForeColor = letra,
                Font = F("Segoe UI Semibold", 10F),
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        /// <summary>Botón plano con borde (acción secundaria).</summary>
        public static Button BotonContorno(string texto, Color borde, Color letra)
        {
            var b = new Button
            {
                Text = texto,
                Height = 40,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = letra,
                Font = F("Segoe UI", 10F),
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            b.FlatAppearance.BorderSize = 1;
            b.FlatAppearance.BorderColor = borde;
            return b;
        }
    }
}
