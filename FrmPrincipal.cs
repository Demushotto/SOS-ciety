using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace SeguimientoEducativo.Presentacion
{
    public class FrmPrincipal : BentoForm
    {
        internal static Color Hex(string c) => ColorTranslator.FromHtml(c);
        static readonly Color Navy = Hex("#0F2A52");
        static readonly Color Fondo = Hex("#F4F6FA");
        static readonly Color Gris = Hex("#4B5563");
        static readonly Color Azul = Hex("#1D4ED8");
        static readonly Color Rojo = Hex("#D62F2F");
        static readonly Color Amarillo = Hex("#F5B800");
        const string Iconos = "Segoe MDL2 Assets";
        readonly string _nombreEstudiante, _codigoEstudiante;
        Form _moduloAbierto;

        public FrmPrincipal(string nombre, string codigo)
        {
            _nombreEstudiante = nombre;
            _codigoEstudiante = codigo;
            Text = "Seguimiento Educativo - " + nombre;
            Size = new Size(1160, 720);
            MinimumSize = new Size(1000, 640);
            StartPosition = FormStartPosition.CenterScreen;
            Font = F("Segoe UI", 10F);
            BackColor = Fondo;

                                                                    
            Controls.Add(CrearModulos());              
            Controls.Add(CrearEncabezado());          
            Controls.Add(CrearBarraLateral());         
            Controls.Add(CrearBarraEstado());            
        }

                                              
        Panel CrearMenu()
        {
            var menu = SettingsMenu.CreateContextMenu(
                closeAction: () => Close(), closeText: "Volver a estudiantes");
            var acciones = new BufferedFlowLayoutPanel
            {
                Size = new Size(92, 40),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.White,
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            var avisos = new RoundedButton
            {
                Name = "btnNotificacionesPrincipal",
                AccessibleName = "Notificaciones",
                IconGlyph = string.Empty,
                Image = BrandingAssets.Campana,
                ImageAlign = ContentAlignment.MiddleCenter,
                IconSize = 17F,
                IconColor = Navy,
                ForeColor = Navy,
                BackColor = Color.White,
                BorderRadius = 10F,
                Size = new Size(40, 40),
                Margin = new Padding(0, 0, 4, 0),
                Padding = Padding.Empty
            };
            avisos.Click += (sender, args) =>
            {
                if (Sesion.IdDocente <= 0) return;
                using var ventana = new FrmNotificaciones(Sesion.IdDocente);
                ventana.ShowDialog(this);
            };
            var gear = new RoundedButton
            {
                Name = "btnConfiguracionPrincipal",
                AccessibleName = "Configuración",
                IconGlyph = "\uE713",
                IconSize = 17F,
                IconColor = Navy,
                ForeColor = Navy,
                BackColor = Color.White,
                BorderRadius = 10F,
                Size = new Size(40, 40),
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                ContextMenuStrip = menu
            };
            gear.Click += (sender, args) =>
                menu.Show(gear, new Point(Math.Max(0, gear.Width - menu.Width), gear.Height));
            acciones.Controls.Add(avisos);
            acciones.Controls.Add(gear);
            return acciones;
        }

                                              
        Panel CrearBarraLateral()
        {
            var lateral = new BufferedTableLayoutPanel
            {
                Dock = DockStyle.Left, Width = 232, BackColor = Navy,
                Margin = Padding.Empty, Padding = Padding.Empty,
                ColumnCount = 1, RowCount = 2
            };
            lateral.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            lateral.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
            lateral.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var marca = new BufferedPanel { Dock = DockStyle.Fill, BackColor = Navy };
            marca.Controls.Add(BrandingAssets.CrearInsignia(12, 15, 52));
            marca.Controls.Add(Etiqueta("SOS-ciety", "Segoe UI Semibold", 14F,
                                        Color.White, 76, 18));
            marca.Controls.Add(Etiqueta("Seguimiento Educativo", "Segoe UI", 9F,
                                        Hex("#B8C4DA"), 78, 46));
            lateral.Controls.Add(marca, 0, 0);

            var navigation = new SidebarNavigationPanel(Navy);
            string[] modulos = { "Resumen", "Datos personales",
                "Asistencia", "Cursos", "Observaciones", "Progreso",
                "Reportes" };
            string[] iconos = { "", "", "", "",
                "", "", "" };

            for (int i = 0; i < modulos.Length; i++)
            {
                string modulo = modulos[i];
                var boton = BotonNav(iconos[i], modulo, i == 0);
                if (i > 0) boton.Click += (s, e) => AbrirModulo(modulo);
                navigation.AddItem(boton);
            }

            var salir = BotonNav("", "Volver a estudiantes", false);
            salir.Click += (s, e) => Close();
            navigation.SetFooter(salir);
            lateral.Controls.Add(navigation, 0, 1);
            return lateral;
        }

        RoundedButton BotonNav(string icono, string texto, bool activo)
        {
            var boton = new RoundedButton
            {
                Text = texto, Height = 44, Margin = new Padding(5),
                Cursor = Cursors.Hand, FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(52, 0, 0, 0),
                Font = F("Segoe UI Medium", 10F),
                BackColor = Navy,
                BorderRadius = 10F,
                IconGlyph = icono,
                IconColor = Color.White,
                IconSize = 13F,
                NavigationItem = true,
                NavigationActive = activo
            };
            boton.FlatAppearance.BorderSize = 0;
            boton.FlatAppearance.MouseOverBackColor = Hex("#1E3F73");
            return boton;
        }

                                                
        StatusStrip CrearBarraEstado()
        {
            var barra = new AccentStatusStrip();
            barra.Items.Add(new ToolStripStatusLabel("●")
                { ForeColor = Color.Black });
            barra.Items.Add(new ToolStripStatusLabel("Conectado a MySQL") { ForeColor = Color.Black });
            barra.Items.Add(new ToolStripStatusLabel { Spring = true });
            barra.Items.Add(new ToolStripStatusLabel(DateTime.Now.ToString(
                "dddd, d 'de' MMMM 'de' yyyy  ·  HH:mm", new CultureInfo("es-BO")))
            {
                ForeColor = Color.Black,
                Font = Theme.Font(9F, FontWeight.Bold)
            });
            barra.Items.Add(new ToolStripStatusLabel { Spring = true });
            barra.Items.Add(new ToolStripStatusLabel("Rol: Educador") { ForeColor = Color.Black });
            return barra;
        }

                                           
        Panel CrearEncabezado()
        {
            var panel = new BufferedPanel
            {
                Dock = DockStyle.Top,
                Height = 104,
                BackColor = Color.White,
                Padding = new Padding(14, 8, 14, 8)
            };
            var layout = new BufferedTableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                BackColor = Color.White,
                Padding = Padding.Empty,
                Margin = Padding.Empty
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            Color fichaAmarillo = Hex("#F5C400");
            var identidad = new BentoCard
            {
                Dock = DockStyle.Fill,
                FillColor = fichaAmarillo,
                BorderColor = Color.FromArgb(25, 25, 25),
                BorderThickness = 1.5F,
                BorderRadius = 14F,
                Padding = new Padding(12, 6, 12, 6),
                Margin = new Padding(0, 2, 0, 2),
                UseThemeSurface = false,
                DecorativeWave = true
            };
            var datosIdentidad = new BufferedTableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = fichaAmarillo,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };
            datosIdentidad.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            datosIdentidad.RowStyles.Add(new RowStyle(SizeType.Percent, 58F));
            datosIdentidad.RowStyles.Add(new RowStyle(SizeType.Percent, 42F));
            datosIdentidad.Controls.Add(new Label
            {
                Text = _nombreEstudiante,
                Dock = DockStyle.Fill,
                AutoSize = false,
                AutoEllipsis = true,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = Theme.Font(17F, FontWeight.Regular, "Segoe Print"),
                ForeColor = Color.FromArgb(25, 25, 25),
                Margin = Padding.Empty
            }, 0, 0);
            datosIdentidad.Controls.Add(new Label
            {
                Text = "Código " + _codigoEstudiante + "  ·  Fundación Estrellas en la Calle",
                Dock = DockStyle.Fill,
                AutoSize = false,
                AutoEllipsis = true,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = Theme.Font(9.5F, FontWeight.Regular, "Segoe Print"),
                ForeColor = Color.FromArgb(25, 25, 25),
                Margin = Padding.Empty
            }, 0, 1);
            identidad.Controls.Add(datosIdentidad);
            layout.Controls.Add(identidad, 1, 0);
            var opciones = CrearMenu();
            opciones.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            opciones.Margin = Padding.Empty;
            layout.Controls.Add(opciones, 2, 0);

            panel.Controls.Add(layout);
            return panel;
        }

                                                   
        TableLayoutPanel CrearModulos()
        {
            var rejilla = new BufferedTableLayoutPanel
            {
                Dock = DockStyle.Fill, BackColor = Fondo,
                ColumnCount = 3, RowCount = 2, Padding = new Padding(16)
            };
            for (int i = 0; i < 3; i++)
                rejilla.ColumnStyles.Add(
                    new ColumnStyle(SizeType.Percent, 100F / 3));
            for (int i = 0; i < 2; i++)
                rejilla.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

            rejilla.Controls.Add(Tarjeta("", "Datos personales",
                "Ficha y datos de contacto.", Hex("#F5D900")), 0, 0);
            rejilla.Controls.Add(Tarjeta("", "Asistencia",
                "Presentes y ausentes.", Hex("#4774E8")), 1, 0);
            rejilla.Controls.Add(Tarjeta("", "Cursos",
                "Cursos y actividades inscritas.", Hex("#F5D900")), 2, 0);
            rejilla.Controls.Add(Tarjeta("", "Observaciones",
                "Comentarios de los educadores.", Hex("#4774E8")), 0, 1);
            rejilla.Controls.Add(Tarjeta("", "Progreso",
                "Evaluaciones y avances.", Hex("#F5D900")), 1, 1);
            rejilla.Controls.Add(Tarjeta("", "Reportes",
                "Historial e indicadores.", Hex("#4774E8")), 2, 1);
            return rejilla;
        }

        Panel Tarjeta(string icono, string titulo,
                      string detalle, Color acento)
        {
                                                                       
            var tarjeta = new BentoCard
            {
                Dock = DockStyle.Fill, Margin = new Padding(8),
                Padding = new Padding(18), FillColor = Color.White,
                BorderColor = Hex("#E5E7EB"), BorderThickness = 1F,
                BorderRadius = 14F,
                Cursor = Cursors.Hand
            };
            var contenido = new BufferedTableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                ColumnCount = 1,
                RowCount = 3,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };
            contenido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            contenido.RowStyles.Add(new RowStyle(SizeType.Percent, 28F));
            contenido.RowStyles.Add(new RowStyle(SizeType.Percent, 44F));
            contenido.RowStyles.Add(new RowStyle(SizeType.Percent, 28F));

            var etiquetaDetalle = new Label
            {
                Text = detalle,
                Dock = DockStyle.Fill,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = Theme.Font(10F, FontWeight.Regular),
                ForeColor = Gris,
                Padding = new Padding(4, 0, 4, 0),
                BackColor = Color.White
            };
            var insignia = new InsigniaIcono(icono, acento)
            {
                Size = new Size(82, 82),
                Anchor = AnchorStyles.None,
                Margin = Padding.Empty
            };
            var etiquetaTitulo = new Label
            {
                Text = titulo,
                Dock = DockStyle.Fill,
                AutoSize = false,
                TextAlign = ContentAlignment.TopCenter,
                Font = Theme.Font(14F, FontWeight.Bold),
                ForeColor = Hex("#111827"),
                Padding = new Padding(0, 4, 0, 0),
                BackColor = Color.White
            };

            contenido.Controls.Add(etiquetaDetalle, 0, 0);
            contenido.Controls.Add(insignia, 0, 1);
            contenido.Controls.Add(etiquetaTitulo, 0, 2);
            tarjeta.Controls.Add(contenido);

                                                                      
            void Abrir(object s, EventArgs e) => AbrirModulo(titulo);
            tarjeta.Click += Abrir;
            contenido.Click += Abrir;
            etiquetaDetalle.Click += Abrir;
            insignia.Click += Abrir;
            etiquetaTitulo.Click += Abrir;
            tarjeta.HoverGrowthEnabled = true;
            return tarjeta;
        }

        sealed class InsigniaIcono : Control
        {
            readonly string _glifo;
            readonly Color _relleno;

            public InsigniaIcono(string glifo, Color relleno)
            {
                _glifo = glifo ?? "";
                _relleno = relleno;
                SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                    ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
                BackColor = Color.White;
                Cursor = Cursors.Hand;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Parent?.BackColor ?? Color.White);
                int diametro = Math.Min(ClientSize.Width, ClientSize.Height) - 4;
                var circulo = new RectangleF(
                    (ClientSize.Width - diametro) / 2F,
                    (ClientSize.Height - diametro) / 2F,
                    diametro, diametro);
                using (var brocha = new SolidBrush(_relleno))
                    g.FillEllipse(brocha, circulo);
                TextRenderer.DrawText(g, _glifo,
                    F(Iconos, 27F), Rectangle.Round(circulo), Navy,
                    TextFormatFlags.HorizontalCenter |
                    TextFormatFlags.VerticalCenter |
                    TextFormatFlags.NoPadding);
            }
        }

                                           
                                                                         
                                                                   
                                                                   
                                                       
        internal static Font F(string fuente, float tamano)
        {
            return Styles.F(fuente, tamano);
        }

        static Label Etiqueta(string texto, string fuente, float tamano,
                              Color color, int x, int y)
        {
            return new Label
            {
                Text = texto, Font = F(fuente, tamano),
                ForeColor = color, AutoSize = true,
                 Location = new Point(x, y)
            };
        }

        void AbrirModulo(string modulo)
        {
            if (_moduloAbierto != null && !_moduloAbierto.IsDisposed)
            {
                _moduloAbierto.Close();
                _moduloAbierto = null;
            }

            Form siguiente = null;
            switch (modulo)
            {
                case "Datos personales":
                    siguiente = new FrmDatosPersonales(_nombreEstudiante,
                                                       _codigoEstudiante);
                    break;
                case "Asistencia":
                    siguiente = new FrmAsistenciaEstudiante(_nombreEstudiante,
                                                            _codigoEstudiante);
                    break;
                case "Cursos":
                    siguiente = new FrmCursos(_nombreEstudiante, _codigoEstudiante);
                    break;
                case "Progreso":
                    siguiente = new FrmProgreso(_nombreEstudiante, _codigoEstudiante);
                    break;
                case "Observaciones":
                    siguiente = new FrmObservaciones(_nombreEstudiante, _codigoEstudiante);
                    break;
                case "Reportes":
                    siguiente = new FrmReportes(_nombreEstudiante, _codigoEstudiante);
                    break;
                default:
                    MessageBox.Show("Este módulo está en construcción.",
                        modulo + " - " + _nombreEstudiante,
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    break;
            }

            if (siguiente != null)
            {
                _moduloAbierto = siguiente;
                siguiente.FormClosed += (s, e) =>
                {
                    if (ReferenceEquals(_moduloAbierto, siguiente))
                        _moduloAbierto = null;
                };
                siguiente.Show(this);
            }
        }
    }
}

                              
                                    
                                                  
                                                             
                                                               
<<<<<<< HEAD:FrmPrincipal.cs

=======

>>>>>>> 88e360e (version final semana 18):Presentacion/FrmPrincipal.cs
