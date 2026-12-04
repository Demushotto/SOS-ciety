using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace SeguimientoEducativo.Presentacion
{
                                                                                         
    internal static class BrandingAssets
    {
        static readonly Lazy<Image> _logo = new Lazy<Image>(() => LoadImage(
            "SeguimientoEducativo.Branding.FundacionEstrellas.png"));
        static readonly Lazy<Image> _campanaOriginal = new Lazy<Image>(() => LoadImage(
            "SeguimientoEducativo.Branding.CampanaNotificaciones.png"));
        static readonly Lazy<Image> _campana = new Lazy<Image>(() =>
            new Bitmap(_campanaOriginal.Value, new Size(28, 28)));

        public static Image Logo => _logo.Value;
        public static Image Campana => _campana.Value;

        public static Panel CrearInsignia(int x, int y, int size)
        {
            var badge = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(size, size),
                BackColor = Color.White,
                Padding = Padding.Empty
            };
            using (var path = new GraphicsPath())
            {
                path.AddEllipse(0, 0, size - 1, size - 1);
                badge.Region = new Region(path);
            }
            badge.Controls.Add(new PictureBox
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                SizeMode = PictureBoxSizeMode.Zoom,
                Image = new Bitmap(Logo),
                Margin = Padding.Empty
            });
            return badge;
        }

        static Image LoadImage(string resourceName)
        {
            using (Stream stream = Assembly.GetExecutingAssembly()
                .GetManifestResourceStream(resourceName))
            {
                if (stream == null)
                    throw new InvalidOperationException(
                        "No se encontró el recurso gráfico: " + resourceName);
                using (Image source = Image.FromStream(stream))
                    return new Bitmap(source);
            }
        }
    }
}
