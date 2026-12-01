using System;
using System.Drawing;
using System.Windows.Forms;

namespace SeguimientoEducativo.Presentacion
{
    /// <summary>Controles de composición con doble búfer sin reflexión.</summary>
    public class BufferedPanel : Panel
    {
        public BufferedPanel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            DoubleBuffered = true;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (!Theme.PaintPageBackground(this, e.Graphics))
                base.OnPaintBackground(e);
        }
    }

    public class BufferedTableLayoutPanel : TableLayoutPanel
    {
        public BufferedTableLayoutPanel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            DoubleBuffered = true;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (!Theme.PaintPageBackground(this, e.Graphics))
                base.OnPaintBackground(e);
        }
    }

    public class BufferedFlowLayoutPanel : FlowLayoutPanel
    {
        public BufferedFlowLayoutPanel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            DoubleBuffered = true;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (!Theme.PaintPageBackground(this, e.Graphics))
                base.OnPaintBackground(e);
        }
    }

    /// <summary>DataGridView con un remate curvo amarillo bajo la cabecera azul.</summary>
    public sealed class WavyHeaderGridView : DataGridView
    {
        public WavyHeaderGridView()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Theme.PaintGridHeaderAccent(this, e.Graphics);
        }
    }

    /// <summary>Un botón de búsqueda que se abre como una píldora con un único icono fijo.</summary>
    public sealed class AnimatedSearchBox : UserControl
    {
        private const int ClosedWidth = 44;
        private const int OpenWidth = 360;
        private readonly Timer _motion = new Timer { Interval = 15 };
        private readonly TextBox _input;
        private int _currentWidth = ClosedWidth;
        private int _startWidth;
        private int _targetWidth;
        private int _frame;
        private bool _isOpen;
        private bool _hovered;
        private bool _pressed;

        public TextBox Input => _input;

        public AnimatedSearchBox()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            DoubleBuffered = true;
            BackColor = Color.Transparent;
            Size = new Size(ClosedWidth, 40);
            MinimumSize = new Size(ClosedWidth, 40);
            MaximumSize = new Size(OpenWidth, 40);
            Cursor = Cursors.Hand;

            _input = new TextBox
            {
                BorderStyle = BorderStyle.None,
                BackColor = Color.White,
                ForeColor = Theme.Text,
                Font = Theme.Font(10F, FontWeight.Bold),
                PlaceholderText = "Buscar estudiante...",
                Visible = false
            };
            _input.TextChanged += (sender, args) => Invalidate();
            _input.KeyDown += (sender, args) =>
            {
                if (args.KeyCode != Keys.Escape) return;
                _input.Clear();
                _isOpen = false;
                AnimateTo(ClosedWidth);
                args.Handled = true;
                args.SuppressKeyPress = true;
            };
            _input.LostFocus += (sender, args) => BeginInvoke((Action)CloseIfEmpty);
            Controls.Add(_input);
            _motion.Tick += AnimateWidth;
            MouseEnter += (sender, args) => { _hovered = true; Invalidate(); };
            MouseLeave += (sender, args) => { _hovered = false; Invalidate(); };
            MouseDown += (sender, args) => { _pressed = true; Invalidate(); };
            MouseUp += (sender, args) => { _pressed = false; Invalidate(); };
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.Clear(Parent?.BackColor ?? Color.White);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            float inset = _pressed ? 1.2F : 0.7F;
            var bounds = new RectangleF(inset, inset, Width - inset * 2F - 1F,
                Height - inset * 2F - 1F);
            if (bounds.Width <= 0 || bounds.Height <= 0) return;
            Color surface = _hovered && !Theme.IsDarkMode
                ? ColorTranslator.FromHtml("#F9FAFF") : Theme.Card;
            using (var path = RoundedGeometry.GetPath(bounds, bounds.Height / 2F))
            using (var fill = new SolidBrush(surface))
            using (var edge = new Pen(_isOpen && ContainsFocus ? Theme.Accent : Theme.Border, 1F))
            {
                g.FillPath(fill, path);
                g.DrawPath(edge, path);
            }

            float centerY = Height / 2F;
            using (var lens = new Pen(Theme.TextSecondary, 1.65F))
            {
                g.DrawEllipse(lens, 13F, centerY - 6.5F, 12F, 12F);
                g.DrawLine(lens, 22F, centerY + 3F, 27F, centerY + 8F);
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (_input == null) return;
            int inputHeight = Math.Min(Height, _input.PreferredHeight);
            int inputTop = Math.Max(0, (Height - inputHeight) / 2);
            _input.SetBounds(48, inputTop, Math.Max(0, Width - 62), inputHeight);
            _input.Visible = Width > ClosedWidth + 12;
            Invalidate();
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            Open();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _motion.Dispose();
            base.Dispose(disposing);
        }

        private void Open()
        {
            _isOpen = true;
            _input.Visible = true;
            AnimateTo(OpenWidth);
            _input.Focus();
        }

        private void CloseIfEmpty()
        {
            if (_input.TextLength > 0 || ContainsFocus) return;
            _isOpen = false;
            AnimateTo(ClosedWidth);
        }

        private void AnimateTo(int width)
        {
            _motion.Stop();
            _startWidth = Width;
            _targetWidth = width;
            _currentWidth = _startWidth;
            _frame = 0;
            _motion.Start();
        }

        private void AnimateWidth(object sender, EventArgs e)
        {
            _frame++;
            float t = Math.Min(1F, _frame / 12F);
            float eased = t * t * (3F - 2F * t);
            _currentWidth = (int)Math.Round(_startWidth + (_targetWidth - _startWidth) * eased);
            Width = _currentWidth;
            if (_frame < 12) return;
            Width = _targetWidth;
            _motion.Stop();
            if (!_isOpen) _input.Visible = false;
        }
    }

    /// <summary>Barra de estado amarilla con un remate negro discreto.</summary>
    public sealed class AccentStatusStrip : StatusStrip
    {
        public AccentStatusStrip()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = ColorTranslator.FromHtml("#F5B800");
            ForeColor = Color.FromArgb(20, 20, 20);
            RenderMode = ToolStripRenderMode.ManagerRenderMode;
            Renderer = new StatusRenderer();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (ClientSize.Width <= 0) return;
            using (var path = new System.Drawing.Drawing2D.GraphicsPath())
            using (var pen = new Pen(Color.FromArgb(20, 20, 20),
                Math.Max(1.3F, 1.5F * e.Graphics.DpiX / 96F)))
            {
                path.StartFigure();
                path.AddBezier(0, 1.5F, ClientSize.Width * .22F, 4F,
                    ClientSize.Width * .43F, -1F, ClientSize.Width * .61F, 1.4F);
                path.AddBezier(ClientSize.Width * .61F, 1.4F,
                    ClientSize.Width * .79F, 4F, ClientSize.Width * .9F, -1F,
                    ClientSize.Width, 1.2F);
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                e.Graphics.DrawPath(pen, path);
            }
        }

        private sealed class StatusRenderer : ToolStripProfessionalRenderer
        {
            protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
            {
                using (var fill = new SolidBrush(((AccentStatusStrip)e.ToolStrip).BackColor))
                    e.Graphics.FillRectangle(fill, e.AffectedBounds);
            }

            protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e) { }
        }
    }

    /// <summary>Menú vertical con márgenes uniformes y botón de salida fijado abajo.</summary>
    public sealed class SidebarNavigationPanel : BufferedTableLayoutPanel
    {
        private readonly BufferedPanel _viewport;
        private readonly BufferedTableLayoutPanel _items;
        private readonly Color _surface;
        private int _itemCount;

        public SidebarNavigationPanel(Color surface)
        {
            _surface = surface;
            Dock = DockStyle.Fill;
            BackColor = surface;
            Margin = Padding.Empty;
            Padding = Padding.Empty;
            ColumnCount = 1;
            RowCount = 2;
            ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));

            _viewport = new BufferedPanel
            {
                Dock = DockStyle.Fill,
                BackColor = surface,
                AutoScroll = true,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };
            _items = new BufferedTableLayoutPanel
            {
                Dock = DockStyle.Top,
                BackColor = surface,
                AutoSize = false,
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                ColumnCount = 1,
                RowCount = 0,
                GrowStyle = TableLayoutPanelGrowStyle.AddRows
            };
            _items.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _viewport.Controls.Add(_items);
            _viewport.SizeChanged += (_, __) => UpdateItemWidths();
            Controls.Add(_viewport, 0, 0);
        }

        public void AddItem(RoundedButton button)
        {
            button.Margin = new Padding(5);
            button.Height = 46;
            button.Dock = DockStyle.Fill;
            button.BackColor = _surface;
            _items.RowCount = _itemCount + 1;
            _items.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            _items.Height = (_itemCount + 1) * 56;
            _items.Controls.Add(button, 0, _itemCount);
            _itemCount++;
            UpdateItemWidths();
        }

        public void SetFooter(RoundedButton button)
        {
            button.Dock = DockStyle.Fill;
            button.Margin = new Padding(5, 3, 5, 5);
            button.BackColor = _surface;
            Controls.Add(button, 0, 1);
        }

        protected override void OnSizeChanged(System.EventArgs e)
        {
            base.OnSizeChanged(e);
            UpdateItemWidths();
        }

        private void UpdateItemWidths()
        {
            if (_items == null) return;
            if (_viewport == null || _items == null) return;
            int width = Math.Max(40, _viewport.ClientSize.Width);
            if (_items.Width != width) _items.Width = width;
        }

    }

    /// <summary>TextBox con una pulsación de color breve al escribir y enfocar.</summary>
    public class AnimatedTextBox : TextBox
    {
        private readonly Timer _inkTimer;
        private int _animationStep;
        private Color _restBackColor = Theme.Card;

        public AnimatedTextBox()
        {
            _inkTimer = new Timer { Interval = 20 };
            _inkTimer.Tick += AnimateInk;
            BorderStyle = BorderStyle.FixedSingle;
            BackColor = Theme.Card;
        }

        protected override void OnEnter(System.EventArgs e)
        {
            base.OnEnter(e);
            _restBackColor = BackColor;
            BackColor = Theme.InputFocusSurface;
            StartInkAnimation();
        }

        protected override void OnLeave(System.EventArgs e)
        {
            base.OnLeave(e);
            BackColor = _restBackColor;
            ForeColor = Theme.Text;
        }

        protected override void OnTextChanged(System.EventArgs e)
        {
            base.OnTextChanged(e);
            if (Focused && TextLength > 0) StartInkAnimation();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _inkTimer.Dispose();
            base.Dispose(disposing);
        }

        private void StartInkAnimation()
        {
            _animationStep = 0;
            _inkTimer.Stop();
            _inkTimer.Start();
        }

        private void AnimateInk(object sender, System.EventArgs e)
        {
            _animationStep++;
            float t = System.Math.Min(1F, _animationStep / 8F);
            t = t * t * (3F - 2F * t);
            ForeColor = Blend(Theme.Accent, Theme.Text, t);
            if (_animationStep >= 8) _inkTimer.Stop();
        }

        private static Color Blend(Color from, Color to, float amount)
        {
            return Color.FromArgb(
                (int)(from.R + (to.R - from.R) * amount),
                (int)(from.G + (to.G - from.G) * amount),
                (int)(from.B + (to.B - from.B) * amount));
        }
    }
}
