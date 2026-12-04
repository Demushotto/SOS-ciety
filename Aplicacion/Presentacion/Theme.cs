using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace SeguimientoEducativo.Presentacion
{
                                                                                       
    public static class Theme
    {
        private static readonly ConditionalWeakTable<ToolStripDropDown, object> AnimatedMenus =
            new ConditionalWeakTable<ToolStripDropDown, object>();
        private static readonly ToolStripRenderer MenuRenderer = new ModernMenuRenderer();
        private static readonly Color HeaderSurface = ColorTranslator.FromHtml("#20385B");

        public static readonly Color Accent = ColorTranslator.FromHtml("#4F46E5");
        public static readonly Color LightBackground = ColorTranslator.FromHtml("#F4F5F7");
        public static readonly Color LightCard = ColorTranslator.FromHtml("#FFFFFF");
        public static readonly Color LightBorder = ColorTranslator.FromHtml("#E5E7EB");
        public static readonly Color LightText = ColorTranslator.FromHtml("#111827");
        public static readonly Color LightSecondary = ColorTranslator.FromHtml("#6B7280");
        public static readonly Color DarkBackground = ColorTranslator.FromHtml("#121212");
        public static readonly Color DarkCard = ColorTranslator.FromHtml("#1E1E1E");
        public static readonly Color DarkBorder = ColorTranslator.FromHtml("#2A2A2A");
        public static readonly Color DarkText = ColorTranslator.FromHtml("#F3F4F6");
        public static readonly Color DarkSecondary = ColorTranslator.FromHtml("#9CA3AF");
        public static Color DisabledSurface => _darkMode
            ? ColorTranslator.FromHtml("#3A3A3A")
            : ColorTranslator.FromHtml("#D1D5DB");

        private static bool _darkMode;
        public static bool IsDarkMode => _darkMode;
        public static Color Background => _darkMode ? DarkBackground : LightBackground;
        public static Color Card => _darkMode ? DarkCard : LightCard;
        public static Color Border => _darkMode ? DarkBorder : LightBorder;
        public static Color Text => _darkMode ? DarkText : LightText;
        public static Color TextSecondary => _darkMode ? DarkSecondary : LightSecondary;
        public static Color InputFocusSurface => _darkMode
            ? ColorTranslator.FromHtml("#29243D")
            : ColorTranslator.FromHtml("#F1F0FF");
        public static Font BodyFont => Font(10F, FontWeight.Bold);

        public static Font Font(float size, FontWeight weight, string familyOverride = null) =>
            FontManager.GetFont(size, weight, familyOverride);

        public static void Apply(Form form)
        {
            if (form == null || form.IsDisposed) return;
            form.SuspendLayout();
            form.BackColor = Background;
            form.ForeColor = Text;
            form.Font = BodyFont;
            ApplyToControls(form.Controls);
            form.ResumeLayout(true);
            form.Invalidate(true);
        }

        public static void SetDarkMode(bool enabled)
        {
            _darkMode = enabled;
            foreach (Form form in Application.OpenForms)
                Apply(form);
        }

        public static void ToggleMode()
        {
            SetDarkMode(!_darkMode);
        }

        public static bool PaintPageBackground(Control control, Graphics graphics)
        {
            if (control == null) return false;
            if (IsWaveHeader(control))
            {
                PaintWaveHeader(control, graphics);
                return true;
            }
            if (!IsCanvasColor(control.BackColor)) return false;

            graphics.Clear(control.BackColor);
            PaintFineDots(control, graphics);
            return true;
        }

        private static void PaintFineDots(Control control, Graphics graphics)
        {
            float scale = Math.Max(1F, graphics.DpiX / 96F);
            float spacing = 17F * scale;
            float diameter = 1.45F * scale;
            using (var brush = new SolidBrush(_darkMode
                ? Color.FromArgb(36, 156, 163, 222)
                : Color.FromArgb(32, 74, 91, 132)))
            {
                for (float y = 7F * scale; y < control.ClientSize.Height; y += spacing)
                    for (float x = 7F * scale; x < control.ClientSize.Width; x += spacing)
                        graphics.FillEllipse(brush, x, y, diameter, diameter);
            }
        }

        private static bool IsWaveHeader(Control control) =>
            control is BufferedPanel && control.Height >= 70 &&
            control.Width >= control.Height * 1.8F &&
            (IsDarkSurface(control.BackColor) ||
             Near(control.BackColor, ColorTranslator.FromHtml("#102F5B")));

        private static void PaintWaveHeader(Control control, Graphics graphics)
        {
            RectangleF bounds = new RectangleF(0, 0, control.ClientSize.Width, control.ClientSize.Height);
            if (bounds.Width <= 0 || bounds.Height <= 0) return;

            Color parentColor = control.Parent?.BackColor ?? Background;
            graphics.Clear(parentColor);
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            float waveY = Math.Max(0F, bounds.Height - 13F);
            float centerX = bounds.Width * 0.52F;
            using (var shape = new GraphicsPath())
            {
                shape.StartFigure();
                shape.AddLine(0, 0, bounds.Width, 0);
                shape.AddLine(bounds.Width, 0, bounds.Width, waveY);
                shape.AddBezier(bounds.Width, waveY, bounds.Width * .82F, waveY + 10F,
                    centerX + 100F, waveY - 7F, centerX, waveY + 1F);
                shape.AddBezier(centerX, waveY + 1F, centerX - 115F, waveY + 9F,
                    bounds.Width * .16F, waveY - 6F, 0, waveY + 2F);
                shape.CloseFigure();
                using (var fill = new SolidBrush(control.BackColor))
                    graphics.FillPath(fill, shape);
            }

            using (var wave = new GraphicsPath())
            using (var pen = new Pen(ColorTranslator.FromHtml("#F5B800"), Math.Max(1.5F, 1.8F * graphics.DpiX / 96F)))
            {
                wave.StartFigure();
                wave.AddBezier(0, waveY + 2F, bounds.Width * .16F, waveY - 6F,
                    centerX - 115F, waveY + 9F, centerX, waveY + 1F);
                wave.AddBezier(centerX, waveY + 1F, centerX + 100F, waveY - 7F,
                    bounds.Width * .82F, waveY + 10F, bounds.Width, waveY);
                graphics.DrawPath(pen, wave);
            }
        }

        private static void ApplyToControls(Control.ControlCollection controls)
        {
            foreach (Control control in controls)
            {
                ApplyControl(control);
                if (control.HasChildren) ApplyToControls(control.Controls);
            }
        }

        private static void ApplyControl(Control control)
        {
            ApplyFont(control);
            if (control is SidebarNavigationPanel navigationPanel)
            {
                navigationPanel.BackColor = Styles.Navy;
                navigationPanel.ForeColor = Color.White;
            }
            else if (FindSidebarPanel(control.Parent) != null &&
                     (control is Panel || control is TableLayoutPanel ||
                      control is FlowLayoutPanel))
            {
                control.BackColor = Styles.Navy;
                control.ForeColor = Color.White;
            }
            else if (control is BentoCard card)
            {
                if (card.UseThemeSurface)
                {
                    card.FillColor = Card;
                    card.BorderColor = Border;
                    card.ForeColor = Text;
                }
                else
                {
                    card.ForeColor = Color.FromArgb(25, 25, 25);
                }
            }
            else if (FindFixedSurfaceCard(control.Parent) is BentoCard fixedCard)
            {
                StyleFixedCardChild(control, fixedCard);
            }
            else if (control is DataGridView grid)
            {
                StyleGrid(grid);
            }
            else if (IsWaveHeader(control))
            {
                control.BackColor = HeaderSurface;
            }
            else if (control is RoundedButton rounded)
            {
                StyleButton(rounded);
            }
            else if (control is Button button)
            {
                StyleButton(button);
            }
            else if (control is TextBoxBase textBox)
            {
                textBox.BackColor = Card;
                textBox.ForeColor = Text;
                if (textBox is TextBox plain)
                    plain.BorderStyle = plain.Parent is AnimatedSearchBox
                        ? BorderStyle.None : BorderStyle.FixedSingle;
            }
            else if (control is ComboBox combo)
            {
                combo.FlatStyle = FlatStyle.Flat;
                combo.BackColor = Card;
                combo.ForeColor = Text;
            }
            else if (control is MenuStrip menu)
            {
                menu.BackColor = Card;
                menu.ForeColor = Text;
                menu.RenderMode = ToolStripRenderMode.ManagerRenderMode;
                menu.Renderer = MenuRenderer;
                StyleToolStripItems(menu.Items);
            }
            else if (control is AccentStatusStrip status)
            {
                StyleStatusStrip(status);
            }
            else if (control is ToolStrip strip)
            {
                strip.BackColor = Card;
                strip.ForeColor = Text;
                strip.RenderMode = ToolStripRenderMode.ManagerRenderMode;
                strip.Renderer = MenuRenderer;
                StyleToolStripItems(strip.Items);
            }
            else if (control is Panel || control is TableLayoutPanel || control is FlowLayoutPanel ||
                     control is GroupBox || control is TabPage)
            {
                control.BackColor = MapSurface(control.BackColor);
                control.ForeColor = Text;
            }
            else if (control is Label label)
            {
                bool onDarkSurface = IsDarkSurface(label.Parent?.BackColor ?? Color.Empty);
                if (!IsSemanticColor(label.ForeColor))
                    label.ForeColor = onDarkSurface ?
                        (IsSecondary(label.ForeColor) ? TextSecondary : Color.White) :
                        IsSecondary(label.ForeColor) ? TextSecondary : Text;
                if (IsWaveHeader(label.Parent) || label.BackColor.IsEmpty ||
                    label.BackColor == Color.Transparent || IsNeutralLight(label.BackColor) ||
                    IsCanvasColor(label.BackColor))
                    label.BackColor = Color.Transparent;
                else
                    label.BackColor = MapSurface(label.BackColor);
            }
            else
            {
                control.ForeColor = Text;
                if (IsNeutralLight(control.BackColor)) control.BackColor = Card;
            }

        }

        private static void StyleButton(Button button)
        {
            string caption = (button.Text ?? string.Empty).Trim().ToLowerInvariant();
            if (button is RoundedButton navigation && !string.IsNullOrEmpty(navigation.IconGlyph) &&
                navigation.NavigationItem)
            {
                Color parentSurface = button.Parent?.BackColor ?? Background;
                navigation.BackColor = navigation.NavigationActive
                    ? (_darkMode ? ColorTranslator.FromHtml("#293241") : ColorTranslator.FromHtml("#1E3F73"))
                    : parentSurface;
                navigation.ForeColor = Color.White;
                navigation.IconColor = Color.White;
                navigation.FlatAppearance.BorderSize = 0;
                return;
            }

            if (button is RoundedButton iconButton && !string.IsNullOrEmpty(iconButton.IconGlyph))
            {
                iconButton.BackColor = iconButton.Parent?.BackColor ?? Card;
                iconButton.ForeColor = Text;
                iconButton.IconColor = Text;
                iconButton.FlatAppearance.BorderSize = 0;
                iconButton.FlatAppearance.MouseOverBackColor = _darkMode
                    ? ColorTranslator.FromHtml("#3A3A3A")
                    : ColorTranslator.FromHtml("#EEF0F4");
                return;
            }

<<<<<<< HEAD:Aplicacion/Presentacion/Theme.cs
=======
                                                                            
                                                                               
            if (button is RoundedButton customAction && customAction.PreserveActionColor)
            {
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderSize = 0;
                button.Cursor = Cursors.Hand;
                button.UseVisualStyleBackColor = false;
                return;
            }

>>>>>>> 88e360e (version final semana 18):Presentacion/Theme.cs
            bool primary = caption.Contains("guardar") || caption.Contains("ingresar") ||
                caption.Contains("asignar") || caption.Contains("crear") ||
                caption.Contains("inscribir") || caption.Contains("buscar") ||
                caption.Contains("aceptar") || caption.Contains("registrar") ||
                caption.Contains("aplicar") || caption.Contains("generar");
            bool onDarkSurface = IsDarkSurface(button.Parent?.BackColor ?? Color.Empty);

            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;
            bool iconFont = button.Font != null &&
                string.Equals(button.Font.FontFamily.Name, "Segoe MDL2 Assets",
                    StringComparison.OrdinalIgnoreCase);
            if (!iconFont)
                button.Font = Font(Math.Max(9F, button.Font.Size),
                    FontWeight.Bold);
            if (primary)
            {
                button.BackColor = Accent;
                button.ForeColor = Color.White;
                button.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml("#4338CA");
                button.FlatAppearance.MouseDownBackColor = ColorTranslator.FromHtml("#3730A3");
            }
            else if (onDarkSurface)
            {
                button.BackColor = button.Parent.BackColor;
                button.ForeColor = Color.White;
                button.FlatAppearance.MouseOverBackColor = _darkMode ? DarkCard :
                    ColorTranslator.FromHtml("#1E3F73");
                button.FlatAppearance.MouseDownBackColor = _darkMode ? DarkBorder :
                    ColorTranslator.FromHtml("#294D82");
            }
            else
            {
                button.BackColor = _darkMode ? ColorTranslator.FromHtml("#303030") :
                    ColorTranslator.FromHtml("#EEF0F4");
                button.ForeColor = Text;
                button.FlatAppearance.MouseOverBackColor = _darkMode ?
                    ColorTranslator.FromHtml("#3A3A3A") : ColorTranslator.FromHtml("#E5E7EB");
                button.FlatAppearance.MouseDownBackColor = Border;
            }
        }

        private static void StyleGrid(DataGridView grid)
        {
            grid.BorderStyle = BorderStyle.None;
            grid.BackgroundColor = Card;
            grid.GridColor = Border;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersDefaultCellStyle.BackColor = _darkMode
                ? ColorTranslator.FromHtml("#1A2B42") : HeaderSurface;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = _darkMode
                ? ColorTranslator.FromHtml("#1A2B42") : HeaderSurface;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            grid.Font = Font(10F, FontWeight.Bold);
            grid.DefaultCellStyle.Font = Font(10F, FontWeight.Bold);
            grid.ColumnHeadersDefaultCellStyle.Font = Font(9F, FontWeight.Bold);
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 4, 8, 4);
            grid.ColumnHeadersHeight = Math.Max(grid.ColumnHeadersHeight, 42);
            grid.RowTemplate.Height = Math.Max(grid.RowTemplate.Height, 40);
            grid.DefaultCellStyle.BackColor = Card;
            grid.DefaultCellStyle.ForeColor = Text;
            grid.DefaultCellStyle.SelectionBackColor = _darkMode ?
                ColorTranslator.FromHtml("#3730A3") : ColorTranslator.FromHtml("#E0E7FF");
            grid.DefaultCellStyle.SelectionForeColor = Text;
            grid.DefaultCellStyle.Padding = new Padding(7, 3, 7, 3);
            grid.AlternatingRowsDefaultCellStyle.BackColor = _darkMode ?
                ColorTranslator.FromHtml("#242424") : ColorTranslator.FromHtml("#FAFAFC");
            grid.AlternatingRowsDefaultCellStyle.ForeColor = Text;

            grid.ColumnAdded -= StyleGridColumn;
            grid.ColumnAdded += StyleGridColumn;
            foreach (DataGridViewColumn column in grid.Columns)
                StyleGridColumn(grid, new DataGridViewColumnEventArgs(column));
            if (!(grid is WavyHeaderGridView))
            {
                grid.Paint -= PaintGridHeaderAccent;
                grid.Paint += PaintGridHeaderAccent;
            }
        }

        private static void StyleGridColumn(object sender, DataGridViewColumnEventArgs e)
        {
            Color header = _darkMode ? ColorTranslator.FromHtml("#1A2B42") : HeaderSurface;
            e.Column.HeaderCell.Style.BackColor = header;
            e.Column.HeaderCell.Style.ForeColor = Color.White;
            e.Column.HeaderCell.Style.SelectionBackColor = header;
            e.Column.HeaderCell.Style.SelectionForeColor = Color.White;
            e.Column.HeaderCell.Style.Font = Font(9F, FontWeight.Bold);
        }

        internal static void PaintGridHeaderAccent(DataGridView grid, Graphics graphics)
        {
            if (grid == null || grid.ColumnHeadersHeight <= 0 || grid.ClientSize.Width <= 0)
                return;
            float y = grid.ColumnHeadersHeight - 1.5F;
            float width = grid.ClientSize.Width;
            float center = width * .52F;
            using (var path = new GraphicsPath())
            using (var pen = new Pen(ColorTranslator.FromHtml("#F5B800"),
                Math.Max(1.5F, 1.8F * graphics.DpiX / 96F)))
            {
                path.StartFigure();
                path.AddBezier(0, y, width * .18F, y - 2.8F,
                    center - width * .08F, y + 2.4F, center, y);
                path.AddBezier(center, y, center + width * .08F, y - 2.4F,
                    width * .84F, y + 2.6F, width, y - 1F);
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.DrawPath(pen, path);
            }
        }

        private static void PaintGridHeaderAccent(object sender, PaintEventArgs e)
        {
            PaintGridHeaderAccent(sender as DataGridView, e.Graphics);
        }

        private static void StyleToolStripItems(ToolStripItemCollection items)
        {
            foreach (ToolStripItem item in items)
            {
                bool topLevel = item.Owner is MenuStrip;
                if (!string.Equals(item.Tag as string, "settings-icon", StringComparison.Ordinal))
                    item.Font = Font(10F, FontWeight.Bold);
                item.ForeColor = Text;
                item.Margin = topLevel ? new Padding(3, 2, 3, 2) : new Padding(2, 2, 2, 2);
                if (!(item is ToolStripSeparator))
                    item.Padding = topLevel ? new Padding(9, 5, 9, 5) : new Padding(12, 7, 20, 7);
                if (item is ToolStripDropDownItem dropDown)
                {
                    dropDown.DropDown.RenderMode = ToolStripRenderMode.ManagerRenderMode;
                    dropDown.DropDown.Renderer = MenuRenderer;
                    dropDown.DropDown.BackColor = Background;
                    dropDown.DropDown.Padding = new Padding(4);
                    dropDown.DropDown.DropShadowEnabled = true;
                    if (!AnimatedMenus.TryGetValue(dropDown.DropDown, out _))
                    {
                        AnimatedMenus.Add(dropDown.DropDown, new object());
                        dropDown.DropDown.Opened += (_, __) => AnimateMenuRows(dropDown.DropDown);
                    }
                    StyleToolStripItems(dropDown.DropDownItems);
                }
            }
        }

        private static void StyleStatusStrip(AccentStatusStrip strip)
        {
            Color statusSurface = ColorTranslator.FromHtml("#F5B800");
            Color statusInk = Color.FromArgb(20, 20, 20);
            strip.BackColor = statusSurface;
            strip.ForeColor = statusInk;
            foreach (ToolStripItem item in strip.Items)
            {
                item.BackColor = statusSurface;
                item.ForeColor = statusInk;
                item.Font = Font(9F, FontWeight.Bold);
            }
        }

        private static void AnimateMenuRows(ToolStripDropDown menu)
        {
            ToolStripItem[] rows = menu.Items.Cast<ToolStripItem>()
                .Where(item => !(item is ToolStripSeparator) && item.Available).ToArray();
            if (rows.Length == 0) return;

            var targetColors = rows.Select(item => item.ForeColor).ToArray();
            for (int i = 0; i < rows.Length; i++)
            {
                rows[i].ForeColor = Blend(Background, targetColors[i], 0F);
                rows[i].Invalidate();
            }

            int frame = 0;
            var timer = new Timer { Interval = 16 };
            timer.Tick += (_, __) =>
            {
                frame++;
                for (int i = 0; i < rows.Length; i++)
                {
                    float progress = Math.Max(0F, Math.Min(1F, (frame - i * 2) / 6F));
                    float eased = progress * progress * (3F - 2F * progress);
                    rows[i].ForeColor = Blend(Background, targetColors[i], eased);
                    rows[i].Invalidate();
                }

                if (frame >= (rows.Length - 1) * 2 + 6)
                {
                    for (int i = 0; i < rows.Length; i++)
                        rows[i].ForeColor = targetColors[i];
                    timer.Stop();
                    timer.Dispose();
                }
            };
            timer.Start();
        }

        private static Color Blend(Color from, Color to, float amount) => Color.FromArgb(
            (int)(from.R + (to.R - from.R) * amount),
            (int)(from.G + (to.G - from.G) * amount),
            (int)(from.B + (to.B - from.B) * amount));

        private static Color MapSurface(Color source)
        {
            if (source == Color.Transparent) return Color.Transparent;
            if (Near(source, Styles.Navy) || Near(source, Styles.NavyClaro) ||
                Near(source, HeaderSurface)) return source;
            if (Near(source, DarkBackground) || Near(source, LightBackground) ||
                Near(source, ColorTranslator.FromHtml("#F4F6FA")) ||
                Near(source, ColorTranslator.FromHtml("#EEF1F6")) ||
                Near(source, ColorTranslator.FromHtml("#FAFBFD"))) return Background;
            if (Near(source, DarkCard) || Near(source, LightCard)) return Card;
            if (Near(source, DarkBorder) || Near(source, LightBorder)) return Border;
            if (IsVibrantColor(source)) return _darkMode ? DarkBorder : LightBorder;
            if (IsDarkSurface(source))
                return _darkMode ? DarkBackground : source;
            if (IsCanvasColor(source)) return Background;
            return IsNeutralLight(source) ? Card : source;
        }

        private static BentoCard FindFixedSurfaceCard(Control control)
        {
            for (Control current = control; current != null; current = current.Parent)
                if (current is BentoCard card && !card.UseThemeSurface)
                    return card;
            return null;
        }

        private static SidebarNavigationPanel FindSidebarPanel(Control control)
        {
            for (Control current = control; current != null; current = current.Parent)
                if (current is SidebarNavigationPanel navigation)
                    return navigation;
            return null;
        }

        private static void StyleFixedCardChild(Control control, BentoCard card)
        {
            bool darkFill = card.FillColor.GetBrightness() < 0.45F;
            Color ink = darkFill ? Color.White : Color.FromArgb(25, 25, 25);
            if (control is Label label)
            {
                bool icon = label.Font != null &&
                    string.Equals(label.Font.FontFamily.Name, "Segoe MDL2 Assets",
                        StringComparison.OrdinalIgnoreCase);
                if (!icon)
                {
                    float size = label.Font?.Size ?? 10F;
                    label.Font = Font(size, FontWeight.Regular, "Segoe Print");
                }
                label.ForeColor = icon && darkFill
                    ? ColorTranslator.FromHtml("#F5B800") : ink;
                label.BackColor = Color.Transparent;
                return;
            }

            if (control is Panel || control is TableLayoutPanel || control is FlowLayoutPanel)
                control.BackColor = card.FillColor;
            else if (control is TextBoxBase textBox)
                textBox.BackColor = card.FillColor;
            else if (control is ComboBox combo)
                combo.BackColor = card.FillColor;
            control.ForeColor = ink;
        }

        private static void ApplyFont(Control control)
        {
            if (control is BentoCard || control is BufferedPanel ||
                control is TableLayoutPanel || control is FlowLayoutPanel ||
                control is Panel || control is ToolStrip) return;
            if (control.Font == null || control.Font.FontFamily.Name.Equals(
                    "Segoe MDL2 Assets", StringComparison.OrdinalIgnoreCase)) return;
            float size = control.Font.Size > 0 ? control.Font.Size : 10F;
            control.Font = Font(size, FontWeight.Bold);
        }

        private static bool IsCanvasColor(Color color) =>
            Near(color, ColorTranslator.FromHtml("#F4F6FA")) ||
            Near(color, ColorTranslator.FromHtml("#F4F5F7")) ||
            Near(color, ColorTranslator.FromHtml("#EEF1F6")) ||
            Near(color, ColorTranslator.FromHtml("#FAFBFD"));

        private static bool Near(Color left, Color right) =>
            Math.Abs(left.R - right.R) < 8 && Math.Abs(left.G - right.G) < 8 &&
            Math.Abs(left.B - right.B) < 8;

        private static bool IsNeutralLight(Color color) =>
            color.A == 0 || color.GetBrightness() > 0.82F && Math.Abs(color.R - color.G) < 24 && Math.Abs(color.G - color.B) < 24;

        private static bool IsDarkSurface(Color color) =>
            color.A > 0 && color.GetBrightness() < 0.28F;

        private static bool IsSecondary(Color color) =>
            color.GetBrightness() > 0.32F && color.GetBrightness() < 0.78F &&
            Math.Abs(color.R - color.G) < 45 && Math.Abs(color.G - color.B) < 45;

        private static bool IsSemanticColor(Color color) =>
            Near(color, ColorTranslator.FromHtml("#15803D")) ||
            Near(color, ColorTranslator.FromHtml("#D62F2F"));

        private static bool IsVibrantColor(Color color)
        {
            float max = Math.Max(color.R, Math.Max(color.G, color.B));
            float min = Math.Min(color.R, Math.Min(color.G, color.B));
            return max - min > 70 && color.GetBrightness() > 0.48F;
        }
    }
}
