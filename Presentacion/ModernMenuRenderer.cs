using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SeguimientoEducativo.Presentacion
{
    /// <summary>Renderizador suave para las opciones existentes del MenuStrip.</summary>
    public sealed class ModernMenuRenderer : ToolStripProfessionalRenderer
    {
        public ModernMenuRenderer() : base(new ProfessionalColorTable())
        {
            RoundedEdges = false;
        }

        protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            if (e.ToolStrip is ToolStripDropDown)
            {
                g.Clear(Theme.Background);
                var bounds = new RectangleF(1F, 1F,
                    System.Math.Max(0F, e.ToolStrip.Width - 3F),
                    System.Math.Max(0F, e.ToolStrip.Height - 3F));
                using (GraphicsPath path = RoundedGeometry.GetPath(bounds, 12F))
                using (var fill = new SolidBrush(Theme.Card))
                    g.FillPath(fill, path);
            }
            else
            {
                using (var fill = new SolidBrush(Theme.Card))
                    g.FillRectangle(fill, e.AffectedBounds);
            }
        }

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            if (!e.Item.Selected && !e.Item.Pressed) return;

            Rectangle bounds = e.Item.Bounds;
            bounds.Inflate(-3, -1);
            if (bounds.Width <= 0 || bounds.Height <= 0) return;

            Color wash = e.Item.Pressed
                ? Color.FromArgb(34, Theme.Accent)
                : Color.FromArgb(20, Theme.Accent);
            using (GraphicsPath path = RoundedGeometry.GetPath(bounds, 7F))
            using (var brush = new SolidBrush(wash))
                e.Graphics.FillPath(brush, path);
        }

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            if (!(e.ToolStrip is ToolStripDropDown)) return;
            var bounds = new RectangleF(1F, 1F,
                System.Math.Max(0F, e.ToolStrip.Width - 3F),
                System.Math.Max(0F, e.ToolStrip.Height - 3F));
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = RoundedGeometry.GetPath(bounds, 12F))
            using (var pen = new Pen(Theme.Border, 1F))
                e.Graphics.DrawPath(pen, path);
        }

        protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
        {
            Rectangle area = e.Item.ContentRectangle;
            int y = area.Top + area.Height / 2;
            using (var pen = new Pen(Theme.Border))
                e.Graphics.DrawLine(pen, area.Left + 10, y, area.Right - 10, y);
        }
    }
}
