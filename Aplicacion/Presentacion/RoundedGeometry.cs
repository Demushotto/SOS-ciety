using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SeguimientoEducativo.Presentacion
{
                                                                                     
    public static class RoundedGeometry
    {
        public static GraphicsPath GetPath(RectangleF bounds, float radius)
        {
            var path = new GraphicsPath();
            float diameter = System.Math.Min(
                System.Math.Max(0F, radius * 2F),
                System.Math.Min(bounds.Width, bounds.Height));
            if (diameter < 1F)
            {
                path.AddRectangle(bounds);
                return path;
            }

            path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180F, 90F);
            path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270F, 90F);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0F, 90F);
            path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90F, 90F);
            path.CloseFigure();
            return path;
        }

        public static Color GetOpaqueParentColor(Control control)
        {
            for (Control parent = control?.Parent; parent != null; parent = parent.Parent)
            {
                if (parent.BackColor.A > 0)
                    return parent.BackColor;
            }

            return SystemColors.Control;
        }
    }
}
