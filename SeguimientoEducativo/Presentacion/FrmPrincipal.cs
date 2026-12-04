using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace SeguimientoEducativo.Presentacion
{
    public class FrmPrincipal : Form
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
            Controls.Add(CrearMenu());                            
        }

                                              
        MenuStrip CrearMenu()
        {
            var menu = new MenuStrip { BackColor = Color.White };
            var archivo = new ToolStripMenuItem("Archivo");
            archivo.DropDownItems.Add("Volver a estudiantes", null,
                (s, e) => Close());
            menu.Items.Add(archivo);
            menu.Items.Add(new ToolStripMenuItem("Ver"));
            menu.Items.Add(new ToolStripMenuItem("Herramientas"));
            menu.Items.Add(new ToolStripMenuItem("Ayuda"));
            MainMenuStrip = menu;
            return menu;
        }

                                              
        Panel CrearBarraLateral()
        {
            var lateral = new Panel { Dock = DockStyle.Left,
                                      Width = 232, BackColor = Navy };
            string[] modulos = { "Resumen", "Datos personales",
                "Asistencia", "Cursos", "Observaciones", "Progreso",
                "Reportes" };
            string[] iconos = { "", "", "", "",
                "", "", "" };

            var salir = BotonNav("", "Volver a estudiantes", false,
                                 DockStyle.Bottom);
            salir.Click += (s, e) => Close();
            lateral.Controls.Add(salir);

                                                        
            for (int i = modulos.Length - 1; i >= 0; i--)
            {
                string modulo = modulos[i];
                var boton = BotonNav(iconos[i], modulo, i == 0,
                                     DockStyle.Top);
                if (i > 0) boton.Click += (s, e) => AbrirModulo(modulo);
                lateral.Controls.Add(boton);
            }

            var marca = new Panel { Dock = DockStyle.Top, Height = 84,
                                    BackColor = Navy };
            marca.Controls.Add(Etiqueta("", Iconos, 22F,
                                        Amarillo, 20, 24));
            marca.Controls.Add(Etiqueta("SOS-ciety", "Segoe UI Semibold",
                                        14F, Color.White, 62, 18));
            marca.Controls.Add(Etiqueta("Seguimiento Educativo",
                                        "Segoe UI", 9F,
                                        Hex("#B8C4DA"), 64, 46));
            lateral.Controls.Add(marca);
            return lateral;
        }

        Button BotonNav(string icono, string texto, bool activo,
                        DockStyle dock)
        {
            var boton = new Button
            {
                Text = texto, Dock = dock, Height = 44,
                Cursor = Cursors.Hand, FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(52, 0, 0, 0),
                Font = F("Segoe UI", 10.5F),
                BackColor = activo ? Hex("#1E3F73") : Navy
            };
            boton.FlatAppearance.BorderSize = 0;
            boton.FlatAppearance.MouseOverBackColor = Hex("#1E3F73");

            var glifo = Etiqueta(icono, Iconos, 13F, Color.White, 20, 12);
            glifo.Click += (s, e) => boton.PerformClick();
            boton.Controls.Add(glifo);

            if (activo)                                               
                boton.Controls.Add(new Panel { Dock = DockStyle.Left,
                    Width = 4, BackColor = Amarillo });
            return boton;
        }

                                                
        StatusStrip CrearBarraEstado()
        {
            var barra = new StatusStrip { BackColor = Hex("#EEF1F6") };
            barra.Items.Add(new ToolStripStatusLabel("●")
                { ForeColor = Hex("#15803D") });
            barra.Items.Add(new ToolStripStatusLabel("Conectado a MySQL"));
            barra.Items.Add(new ToolStripStatusLabel { Spring = true });
            barra.Items.Add(new ToolStripStatusLabel("Rol: Educador"));
            return barra;
        }

                                           
        Panel CrearEncabezado()
        {
            var panel = new Panel { Dock = DockStyle.Top, Height = 84,
                                    BackColor = Color.White };
            panel.Controls.Add(Etiqueta(_nombreEstudiante,
                "Segoe UI Semibold", 18F, Navy, 24, 14));
            panel.Controls.Add(Etiqueta("Código " + _codigoEstudiante +
                "  ·  Fundación Estrellas en la Calle",
                "Segoe UI", 10F, Gris, 26, 50));

            string hoy = DateTime.Now.ToString(
                "dddd, d 'de' MMMM 'de' yyyy", new CultureInfo("es-BO"));
            panel.Controls.Add(new Label
            {
                Text = hoy, Dock = DockStyle.Right, Width = 340,
                AutoSize = false, ForeColor = Gris,
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(0, 0, 24, 0)
            });
            return panel;
        }

                                                   
        TableLayoutPanel CrearModulos()
        {
            var rejilla = new TableLayoutPanel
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
                "Ficha y datos de contacto.", Azul), 0, 0);
            rejilla.Controls.Add(Tarjeta("", "Asistencia",
                "Presentes y ausentes.", Rojo), 1, 0);
            rejilla.Controls.Add(Tarjeta("", "Cursos",
                "Cursos y actividades inscritas.", Amarillo), 2, 0);
            rejilla.Controls.Add(Tarjeta("", "Observaciones",
                "Comentarios de los educadores.", Azul), 0, 1);
            rejilla.Controls.Add(Tarjeta("", "Progreso",
                "Evaluaciones y avances.", Rojo), 1, 1);
            rejilla.Controls.Add(Tarjeta("", "Reportes",
                "Historial e indicadores.", Amarillo), 2, 1);
            return rejilla;
        }

        Panel Tarjeta(string icono, string titulo,
                      string detalle, Color acento)
        {
                                                                       
            var tarjeta = new Panel
            {
                Dock = DockStyle.Fill, Margin = new Padding(8),
                Padding = new Padding(1), BackColor = Hex("#E1E6EE"),
                Cursor = Cursors.Hand
            };
            var cuerpo = new Panel { Dock = DockStyle.Fill,
                                     BackColor = Color.White };
            tarjeta.Controls.Add(cuerpo);

            cuerpo.Controls.Add(new Panel { Dock = DockStyle.Top,
                Height = 4, BackColor = acento });
            cuerpo.Controls.Add(Etiqueta(icono, Iconos, 26F, Navy, 22, 28));
            cuerpo.Controls.Add(Etiqueta(titulo, "Segoe UI Semibold",
                13F, Hex("#111827"), 22, 88));
            cuerpo.Controls.Add(Etiqueta(detalle, "Segoe UI", 10F,
                Gris, 22, 122));
            cuerpo.Controls.Add(new Label
            {
                Text = "Abrir  →", Dock = DockStyle.Bottom, Height = 46,
                Font = F("Segoe UI Semibold", 10F),
                ForeColor = Azul, Padding = new Padding(22, 0, 0, 14),
                TextAlign = ContentAlignment.MiddleLeft
            });

                                                                      
            void Abrir(object s, EventArgs e) => AbrirModulo(titulo);
            tarjeta.Click += Abrir;
            cuerpo.Click += Abrir;
            foreach (Control c in cuerpo.Controls) c.Click += Abrir;
            return tarjeta;
        }

                                           
                                                                         
                                                                   
                                                                   
                                                       
        internal static Font F(string fuente, float tamano)
        {
            try
            {
                return new Font(fuente, tamano);
            }
            catch (Exception)
            {
                return new Font("Segoe UI", tamano);
            }
        }

        static Label Etiqueta(string texto, string fuente, float tamano,
                              Color color, int x, int y)
        {
            return new Label
            {
                Text = texto, Font = F(fuente, tamano),
                ForeColor = color, AutoSize = true,
                BackColor = Color.Transparent, Location = new Point(x, y)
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

                              
                                    
                                                  
                                                             
                                                               
