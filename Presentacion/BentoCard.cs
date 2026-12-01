using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SeguimientoEducativo.Presentacion
{
    /// <summary>Tarjeta Bento con un único fondo y borde redondeados.</summary>
    public class BentoCard : Panel
    {
        private float _borderRadius = 14F;
        private Color _fillColor = Color.White;
        private Color _borderColor = Color.FromArgb(229, 231, 235);
        private float _borderThickness = 1F;
        private bool _useThemeSurface = true;
        private bool _decorativeWave;
        private bool _hoverGrowthEnabled;
        private readonly Timer _hoverTimer = new Timer { Interval = 15 };
        private float _hoverProgress;
        private float _hoverStart;
        private float _hoverTarget;
        private int _hoverFrame;

        public BentoCard()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            DoubleBuffered = true;
            BackColor = _fillColor;
            Padding = new Padding(18);
            Margin = new Padding(6);
            _hoverTimer.Tick += AnimateHover;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public float BorderRadius
        {
            get => _borderRadius;
            set { _borderRadius = Math.Max(0F, value); Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color FillColor
        {
            get => _fillColor;
            set { _fillColor = value; BackColor = value; Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color BorderColor
        {
            get => _borderColor;
            set { _borderColor = value; Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public float BorderThickness
        {
            get => _borderThickness;
            set { _borderThickness = Math.Max(0F, value); Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool UseThemeSurface
        {
            get => _useThemeSurface;
            set { _useThemeSurface = value; Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool DecorativeWave
        {
            get => _decorativeWave;
            set { _decorativeWave = value; Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool HoverGrowthEnabled
        {
            get => _hoverGrowthEnabled;
            set
            {
                if (_hoverGrowthEnabled == value) return;
                _hoverGrowthEnabled = value;
                if (value)
                    foreach (Control child in Controls) TrackChild(child);
                Invalidate();
            }
        }

        protected override void OnControlAdded(ControlEventArgs e)
        {
            base.OnControlAdded(e);
            if (_hoverGrowthEnabled) TrackChild(e.Control);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            if (_hoverGrowthEnabled) SetHoverTarget(1F);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (_hoverGrowthEnabled && !PointerInsideCard()) SetHoverTarget(0F);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            // El fondo exterior se dibuja una sola vez en OnPaint.
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            graphics.Clear(RoundedGeometry.GetOpaqueParentColor(this));
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.PixelOffsetMode = PixelOffsetMode.Half;

            float cardInset = 4F - (3.2F * _hoverProgress);
            var bounds = new RectangleF(cardInset + 0.5F, cardInset + 0.5F,
                Math.Max(0F, ClientSize.Width - cardInset * 2F - 1F),
                Math.Max(0F, ClientSize.Height - cardInset * 2F - 1F));
            DrawSoftShadow(graphics, bounds, _hoverProgress);
            using (GraphicsPath path = RoundedGeometry.GetPath(bounds, _borderRadius))
            using (var fill = new SolidBrush(_fillColor))
            {
                graphics.FillPath(fill, path);
                if (_borderThickness > 0F)
                {
                    Color borderColor = _hoverGrowthEnabled
                        ? Blend(_borderColor, ColorTranslator.FromHtml("#F5B800"),
                            _hoverProgress * 0.58F)
                        : _borderColor;
                    using (var border = new Pen(borderColor,
                        _borderThickness + _hoverProgress * 0.45F))
                        graphics.DrawPath(border, path);
                }
            }

            if (_decorativeWave)
                DrawDecorativeWave(graphics, bounds, _fillColor);
        }

        private static void DrawDecorativeWave(Graphics graphics, RectangleF bounds, Color fillColor)
        {
            float left = bounds.Left + 12F;
            float right = bounds.Right - 12F;
            float width = Math.Max(1F, right - left);
            Color wave = fillColor.GetBrightness() < 0.45F
                ? ColorTranslator.FromHtml("#F5B800")
                : Color.FromArgb(210, 20, 20, 20);
            using (var pen = new Pen(wave,
                Math.Max(1.2F, 1.4F * graphics.DpiX / 96F)))
            using (var path = new GraphicsPath())
            {
                path.StartFigure();
                path.AddBezier(left, bounds.Top + 5F, left + width * .16F, bounds.Top + 10F,
                    left + width * .3F, bounds.Top + 1F, left + width * .48F, bounds.Top + 5F);
                path.AddBezier(left + width * .48F, bounds.Top + 5F, left + width * .67F, bounds.Top + 9F,
                    left + width * .83F, bounds.Top + 2F, right, bounds.Top + 5F);
                path.StartFigure();
                path.AddBezier(left, bounds.Bottom - 5F, left + width * .16F, bounds.Bottom - 10F,
                    left + width * .3F, bounds.Bottom - 1F, left + width * .48F, bounds.Bottom - 5F);
                path.AddBezier(left + width * .48F, bounds.Bottom - 5F, left + width * .67F, bounds.Bottom - 9F,
                    left + width * .83F, bounds.Bottom - 2F, right, bounds.Bottom - 5F);
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.DrawPath(pen, path);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _hoverTimer.Dispose();
            base.Dispose(disposing);
        }

        private void TrackChild(Control child)
        {
            child.MouseEnter -= ChildMouseEnter;
            child.MouseLeave -= ChildMouseLeave;
            child.MouseEnter += ChildMouseEnter;
            child.MouseLeave += ChildMouseLeave;
            child.ControlAdded -= ChildControlAdded;
            child.ControlAdded += ChildControlAdded;
            foreach (Control descendant in child.Controls)
                TrackChild(descendant);
        }

        private void ChildControlAdded(object sender, ControlEventArgs e) => TrackChild(e.Control);

        private void ChildMouseEnter(object sender, EventArgs e) => SetHoverTarget(1F);

        private void ChildMouseLeave(object sender, EventArgs e)
        {
            if (!PointerInsideCard()) SetHoverTarget(0F);
        }

        private bool PointerInsideCard() =>
            IsHandleCreated && RectangleToScreen(ClientRectangle).Contains(Cursor.Position);

        private void SetHoverTarget(float target)
        {
            _hoverTimer.Stop();
            _hoverStart = _hoverProgress;
            _hoverTarget = target;
            _hoverFrame = 0;
            _hoverTimer.Start();
        }

        private void AnimateHover(object sender, EventArgs e)
        {
            _hoverFrame++;
            float t = Math.Min(1F, _hoverFrame / 8F);
            float eased = 1F - (1F - t) * (1F - t);
            _hoverProgress = _hoverStart + (_hoverTarget - _hoverStart) * eased;
            Invalidate();
            if (_hoverFrame < 8) return;
            _hoverProgress = _hoverTarget;
            _hoverTimer.Stop();
        }

        private static Color Blend(Color from, Color to, float amount) => Color.FromArgb(
            (int)(from.R + (to.R - from.R) * amount),
            (int)(from.G + (to.G - from.G) * amount),
            (int)(from.B + (to.B - from.B) * amount));

        private void DrawSoftShadow(Graphics graphics, RectangleF bounds, float progress)
        {
            for (int layer = 6; layer >= 1; layer--)
            {
                float spread = layer * 0.45F;
                var shadowBounds = bounds;
                shadowBounds.Inflate(spread, spread);
                shadowBounds.Offset(0F, 1F + spread * 0.35F);
                int alpha = (7 - layer) * 2 + (int)(progress * 5F);
                using (GraphicsPath shadowPath = RoundedGeometry.GetPath(
                    shadowBounds, _borderRadius + spread))
                using (var shadow = new SolidBrush(Color.FromArgb(alpha, Color.Black)))
                    graphics.FillPath(shadow, shadowPath);
            }
        }
    }
}
