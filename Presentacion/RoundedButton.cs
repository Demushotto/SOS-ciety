using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SeguimientoEducativo.Presentacion
{
    /// <summary>Botón dibujado por completo en un único paso y sin región de recorte.</summary>
    public class RoundedButton : Button
    {
        private bool _hovered;
        private bool _pressed;
        private float _borderRadius = 10F;
        private string _iconGlyph = string.Empty;
        private string _iconFontFamily = "Segoe MDL2 Assets";
        private Color _iconColor = Color.White;
        private float _iconSize = 13F;
        private bool _navigationActive;
        private bool _navigationItem;
        private bool _preserveActionColor;
        private bool _useShadow;
        private Color _borderColor = Color.Transparent;
        private float _borderThickness;
        private Color _baseColor = Theme.Accent;
        private readonly Timer _hoverTimer = new Timer { Interval = 15 };
        private float _hoverScale = 1F;
        private float _hoverStart = 1F;
        private float _hoverTarget = 1F;
        private int _hoverFrame;

        public RoundedButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            UseVisualStyleBackColor = false;
            Cursor = Cursors.Hand;
            Height = 40;
            TextAlign = ContentAlignment.MiddleCenter;
            Font = Theme.BodyFont;
            BackColor = Theme.Accent;
            ForeColor = Color.White;
            _baseColor = BackColor;
            _hoverTimer.Tick += AnimateHoverScale;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public float BorderRadius
        {
            get => _borderRadius;
            set { _borderRadius = Math.Max(0F, value); Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string IconGlyph
        {
            get => _iconGlyph;
            set { _iconGlyph = value ?? string.Empty; Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string IconFontFamily
        {
            get => _iconFontFamily;
            set { _iconFontFamily = string.IsNullOrWhiteSpace(value) ? "Segoe UI" : value; Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color IconColor
        {
            get => _iconColor;
            set { _iconColor = value; Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public float IconSize
        {
            get => _iconSize;
            set { _iconSize = Math.Max(6F, value); Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool NavigationActive
        {
            get => _navigationActive;
            set { _navigationActive = value; Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool NavigationItem
        {
            get => _navigationItem;
            set { _navigationItem = value; Invalidate(); }
        }

        /// <summary>
        /// Mantiene el color de fondo y de texto elegidos al crear el botón.
        /// Evita que <see cref="Theme"/> los sustituya por el gris neutro.
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool PreserveActionColor
        {
            get => _preserveActionColor;
            set { _preserveActionColor = value; Invalidate(); }
        }

        /// <summary>Dibuja una sombra suave debajo del botón.</summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool UseShadow
        {
            get => _useShadow;
            set { _useShadow = value; Invalidate(); }
        }

        /// <summary>Color del contorno; transparente para ocultarlo.</summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color BorderColor
        {
            get => _borderColor;
            set { _borderColor = value; Invalidate(); }
        }

        /// <summary>Grosor del contorno en píxeles; 0 para ocultarlo.</summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public float BorderThickness
        {
            get => _borderThickness;
            set { _borderThickness = Math.Max(0F, value); Invalidate(); }
        }

        protected override void OnBackColorChanged(EventArgs e)
        {
            base.OnBackColorChanged(e);
            _baseColor = BackColor;
            Invalidate();
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _hovered = true;
            AnimateTo(_navigationItem ? 1.035F : 1.015F);
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _hovered = false;
            _pressed = false;
            AnimateTo(1F);
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left) _pressed = true;
            Invalidate();
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            _pressed = false;
            Invalidate();
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            // Evita que el pintado nativo dibuje una segunda capa cuadrada.
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            graphics.Clear(RoundedGeometry.GetOpaqueParentColor(this));
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.PixelOffsetMode = PixelOffsetMode.Half;

            bool navigationItem = _navigationItem;
            float hoverProgress = Math.Max(0F, Math.Min(1F,
                (_hoverScale - 1F) / (navigationItem ? 0.035F : 0.015F)));
            float inset = _pressed ? 3.5F : navigationItem
                ? 2.5F - (1.9F * hoverProgress)
                : _hovered ? 0.75F : 2.5F;
            if (_useShadow && !_pressed)
                inset = Math.Max(inset, 4.5F);
            var bounds = new RectangleF(inset, inset,
                Math.Max(0F, ClientSize.Width - inset * 2F),
                Math.Max(0F, ClientSize.Height - inset * 2F));
            Color navigationHover = ColorTranslator.FromHtml("#F5B800");
            Color surface = _pressed ? Blend(_baseColor, Color.Black, 0.12F) :
                navigationItem
                    ? Blend(_baseColor, navigationHover, 0.94F * hoverProgress)
                    : _hovered ? Blend(_baseColor, Color.White, 0.10F) : _baseColor;

            // El pill de navegación se expande dentro de su área, sin escalar
            // el Graphics, para conservar el tamaño y posición del texto.
            float scale = navigationItem ? 1F : _pressed ? 0.99F : _hoverScale;
            GraphicsState state = graphics.Save();
            if (scale != 1F)
            {
                graphics.TranslateTransform(ClientSize.Width / 2F, ClientSize.Height / 2F);
                graphics.ScaleTransform(scale, scale);
                graphics.TranslateTransform(-ClientSize.Width / 2F, -ClientSize.Height / 2F);
            }
            if (_useShadow && Enabled && !_pressed)
            {
                for (int layer = 3; layer >= 1; layer--)
                {
                    float grow = layer * 0.85F;
                    var shadowBounds = new RectangleF(
                        bounds.X - grow * 0.55F,
                        bounds.Y + 1.1F + layer * 0.4F,
                        bounds.Width + grow * 1.1F,
                        bounds.Height + grow);
                    using GraphicsPath shadowPath =
                        RoundedGeometry.GetPath(shadowBounds, _borderRadius + grow * 0.5F);
                    using var shadowBrush = new SolidBrush(
                        Color.FromArgb(6 + layer * 4, 15, 42, 82));
                    graphics.FillPath(shadowBrush, shadowPath);
                }
            }

            using (GraphicsPath path = RoundedGeometry.GetPath(bounds, _borderRadius))
            {
                using (var brush = new SolidBrush(Enabled ? surface : Theme.DisabledSurface))
                    graphics.FillPath(brush, path);

                if (_borderThickness > 0F && _borderColor.A > 0)
                {
                    float half = _borderThickness / 2F;
                    var borderBounds = RectangleF.Inflate(bounds, -half, -half);
                    using GraphicsPath borderPath = RoundedGeometry.GetPath(
                        borderBounds, Math.Max(0F, _borderRadius - half));
                    using var pen = new Pen(_borderColor, _borderThickness);
                    graphics.DrawPath(pen, borderPath);
                }
            }

            if (navigationItem && hoverProgress > 0.02F)
            {
                float markerHeight = 12F + 14F * hoverProgress;
                var marker = new RectangleF(bounds.Left + 3.2F,
                    (ClientSize.Height - markerHeight) / 2F,
                    3.2F, markerHeight);
                using (GraphicsPath markerPath = RoundedGeometry.GetPath(marker, 2F))
                using (var markerBrush = new SolidBrush(ColorTranslator.FromHtml("#0F2A52")))
                    graphics.FillPath(markerBrush, markerPath);
            }

            Color iconColor = navigationItem
                ? Blend(_iconColor, ColorTranslator.FromHtml("#0F2A52"), hoverProgress)
                : _iconColor;
            Color textColor = navigationItem
                ? Blend(ForeColor, ColorTranslator.FromHtml("#0F2A52"), hoverProgress)
                : ForeColor;
            DrawIconAndText(graphics, textColor, iconColor);
            graphics.Restore(state);
            if (Focused && ShowFocusCues)
            {
                using (GraphicsPath path = RoundedGeometry.GetPath(bounds, _borderRadius))
                using (var pen = new Pen(Theme.Accent, 1F))
                {
                    pen.DashStyle = DashStyle.Dot;
                    graphics.DrawPath(pen, path);
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _hoverTimer.Dispose();
            base.Dispose(disposing);
        }

        private void AnimateTo(float target)
        {
            _hoverTimer.Stop();
            _hoverStart = _hoverScale;
            _hoverTarget = target;
            _hoverFrame = 0;
            _hoverTimer.Start();
        }

        private void AnimateHoverScale(object sender, EventArgs e)
        {
            _hoverFrame++;
            float t = Math.Min(1F, _hoverFrame / 8F);
            float eased = 1F - (1F - t) * (1F - t);
            _hoverScale = _hoverStart + (_hoverTarget - _hoverStart) * eased;
            Invalidate();
            if (_hoverFrame < 8) return;
            _hoverScale = _hoverTarget;
            _hoverTimer.Stop();
        }

        private void DrawIconAndText(Graphics graphics, Color textColor, Color iconColor)
        {
            var textBounds = ClientRectangle;
            textBounds.X += Padding.Left;
            textBounds.Y += Padding.Top;
            textBounds.Width = Math.Max(0, textBounds.Width - Padding.Horizontal);
            textBounds.Height = Math.Max(0, textBounds.Height - Padding.Vertical);

            if (!string.IsNullOrEmpty(_iconGlyph))
            {
                bool iconOnly = string.IsNullOrEmpty(Text);
                int iconWidth = iconOnly ? ClientRectangle.Width :
                    Math.Max(22, (int)Math.Ceiling(_iconSize * 2.2F));
                int iconX = iconOnly ? ClientRectangle.Left :
                    ClientRectangle.Left + Math.Max(8, Padding.Left - iconWidth - 6);
                var iconBounds = new Rectangle(iconX, ClientRectangle.Top,
                    iconWidth, ClientRectangle.Height);
                Font iconFont = Theme.Font(_iconSize, FontWeight.Regular, _iconFontFamily);
                TextRenderer.DrawText(graphics, _iconGlyph, iconFont, iconBounds,
                    Enabled ? iconColor : Theme.TextSecondary,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                    TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
                if (iconOnly)
                    textBounds.Width = 0;
                else
                {
                    textBounds.X = Math.Max(textBounds.X, iconX + iconWidth + 4);
                    textBounds.Width = Math.Max(0, ClientRectangle.Right - Padding.Right - textBounds.X);
                }
            }

            if (Image != null)
            {
                var imageBounds = AlignImage(Image.Size, ImageAlign);
                graphics.DrawImage(Image, imageBounds);
                if (TextImageRelation == TextImageRelation.ImageBeforeText)
                {
                    textBounds.X = imageBounds.Right + 6;
                    textBounds.Width = Math.Max(0, ClientRectangle.Right - Padding.Right - textBounds.X);
                }
            }

            TextRenderer.DrawText(graphics, Text, Font, textBounds,
                Enabled ? textColor : Theme.TextSecondary,
                AlignmentFlags(TextAlign) | TextFormatFlags.EndEllipsis |
                TextFormatFlags.NoPrefix);
        }

        private Rectangle AlignImage(Size size, ContentAlignment alignment)
        {
            int x = alignment == ContentAlignment.TopLeft || alignment == ContentAlignment.MiddleLeft || alignment == ContentAlignment.BottomLeft
                ? Padding.Left
                : alignment == ContentAlignment.TopRight || alignment == ContentAlignment.MiddleRight || alignment == ContentAlignment.BottomRight
                    ? ClientSize.Width - Padding.Right - size.Width
                    : (ClientSize.Width - size.Width) / 2;
            int y = alignment == ContentAlignment.TopLeft || alignment == ContentAlignment.TopCenter || alignment == ContentAlignment.TopRight
                ? Padding.Top
                : alignment == ContentAlignment.BottomLeft || alignment == ContentAlignment.BottomCenter || alignment == ContentAlignment.BottomRight
                    ? ClientSize.Height - Padding.Bottom - size.Height
                    : (ClientSize.Height - size.Height) / 2;
            return new Rectangle(x, y, size.Width, size.Height);
        }

        private static Color Blend(Color first, Color second, float amount)
        {
            amount = Math.Max(0F, Math.Min(1F, amount));
            return Color.FromArgb(first.A,
                (int)(first.R + (second.R - first.R) * amount),
                (int)(first.G + (second.G - first.G) * amount),
                (int)(first.B + (second.B - first.B) * amount));
        }

        private static TextFormatFlags AlignmentFlags(ContentAlignment alignment)
        {
            TextFormatFlags flags = TextFormatFlags.VerticalCenter;
            switch (alignment)
            {
                case ContentAlignment.TopLeft:
                case ContentAlignment.MiddleLeft:
                case ContentAlignment.BottomLeft:
                    flags |= TextFormatFlags.Left;
                    break;
                case ContentAlignment.TopRight:
                case ContentAlignment.MiddleRight:
                case ContentAlignment.BottomRight:
                    flags |= TextFormatFlags.Right;
                    break;
                default:
                    flags |= TextFormatFlags.HorizontalCenter;
                    break;
            }

            if (alignment == ContentAlignment.TopLeft || alignment == ContentAlignment.TopCenter || alignment == ContentAlignment.TopRight)
                flags = (flags & ~TextFormatFlags.VerticalCenter) | TextFormatFlags.Top;
            else if (alignment == ContentAlignment.BottomLeft || alignment == ContentAlignment.BottomCenter || alignment == ContentAlignment.BottomRight)
                flags = (flags & ~TextFormatFlags.VerticalCenter) | TextFormatFlags.Bottom;
            return flags;
        }
    }
}
