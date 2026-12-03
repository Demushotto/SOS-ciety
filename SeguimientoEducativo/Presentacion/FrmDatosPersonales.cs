using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using MySqlConnector;

namespace SeguimientoEducativo.Presentacion
{
    /// <summary>
    /// Ficha de datos personales del estudiante. La ventana es
    /// redimensionable y el contenido tiene desplazamiento para que
    /// ningún dato quede cortado.
    /// </summary>
    public class FrmDatosPersonales : Form
    {
        readonly string _nombreEstudiante;
        readonly string _codigoEstudiante;

        Label _lblSubtitulo;
        Label _lblPerfilNombre;
        Label _lblPerfilCodigo;
        Label _lblCodigo;
        Label _lblNombre;
        Label _lblApellido;
        Label _lblTelefono;
        Label _lblDireccion;
        Label _lblEstado;
        FlowLayoutPanel _cursos;
        AvatarPanel _avatar;

        public FrmDatosPersonales(string nombreEstudiante,
                                  string codigoEstudiante)
        {
            _nombreEstudiante = nombreEstudiante ?? "";
            _codigoEstudiante = codigoEstudiante ?? "";

            Text = "Datos personales - " + _nombreEstudiante;
            Size = new Size(1080, 820);
            MinimumSize = new Size(760, 600);
            StartPosition = FormStartPosition.CenterScreen;
            Font = Styles.F("Segoe UI", 10F);
            BackColor = Styles.Fondo;
            AutoScaleMode = AutoScaleMode.Dpi;

            var header = CrearEncabezado();
            var footer = CrearPie();
            var contenido = CrearContenido();

            Controls.Add(contenido); // Fill
            Controls.Add(footer);    // Bottom
            Controls.Add(header);    // Top

            CargarDatos();
        }

        // ══════════════════════════════════════════════════════════════
        //  Encabezado y pie
        // ══════════════════════════════════════════════════════════════
        Panel CrearEncabezado()
        {
            var p = new Panel
            {
                Dock = DockStyle.Top,
                Height = 96,
                BackColor = Styles.Navy
            };
            p.Controls.Add(Styles.EtiquetaFuerte("Datos personales",
                20F, Color.White, 28, 18));

            _lblSubtitulo = new Label
            {
                Text = "Cargando información del estudiante...",
                Font = Styles.F("Segoe UI", 9.5F),
                ForeColor = Styles.TextoSuave,
                AutoSize = true,
                BackColor = Color.Transparent,
                Location = new Point(30, 56)
            };
            p.Controls.Add(_lblSubtitulo);

            var btnCerrar = new Button
            {
                Text = "\uE8BB",
                Font = Styles.F(Styles.Iconos, 12F),
                FlatStyle = FlatStyle.Flat,
                BackColor = Styles.Navy,
                ForeColor = Color.White,
                Dock = DockStyle.Right,
                Width = 56,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            btnCerrar.FlatAppearance.BorderSize = 0;
            btnCerrar.FlatAppearance.MouseOverBackColor = Styles.NavyClaro;
            btnCerrar.Click += (s, e) => Close();
            p.Controls.Add(btnCerrar);
            return p;
        }

        Panel CrearPie()
        {
            var p = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 64,
                BackColor = Color.White,
                Padding = new Padding(24, 12, 24, 12)
            };

            p.Controls.Add(new Label
            {
                Text = "Información obtenida de la base de datos sos_star.",
                Dock = DockStyle.Fill,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Styles.Gris,
                Font = Styles.F("Segoe UI", 9F),
                BackColor = Color.Transparent
            });

            var btnCerrar = Styles.Boton("Cerrar", Styles.Navy, Color.White);
            btnCerrar.Dock = DockStyle.Right;
            btnCerrar.Width = 150;
            btnCerrar.Click += (s, e) => Close();
            p.Controls.Add(btnCerrar);
            return p;
        }

        // ══════════════════════════════════════════════════════════════
        //  Contenido desplazable
        // ══════════════════════════════════════════════════════════════
        Panel CrearContenido()
        {
            var contenido = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Styles.Fondo,
                Padding = new Padding(28, 24, 28, 24),
                AutoScroll = true
            };

            var stack = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = Styles.Fondo,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            stack.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            stack.RowStyles.Add(new RowStyle(SizeType.Absolute, 144F));
            stack.RowStyles.Add(new RowStyle(SizeType.Absolute, 268F));
            stack.RowStyles.Add(new RowStyle(SizeType.Absolute, 184F));

            stack.Controls.Add(CrearPerfil(), 0, 0);
            stack.Controls.Add(CrearDosTarjetas(), 0, 1);
            stack.Controls.Add(CrearCursos(), 0, 2);

            contenido.Controls.Add(stack);
            return contenido;
        }

        Panel CrearPerfil()
        {
            var borde = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Styles.Borde,
                Padding = new Padding(1),
                Margin = new Padding(0, 0, 0, 16)
            };
            var cuerpo = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            borde.Controls.Add(cuerpo);

            _avatar = new AvatarPanel
            {
                Location = new Point(24, 20),
                Size = new Size(96, 96)
            };
            cuerpo.Controls.Add(_avatar);

            _lblPerfilNombre = new Label
            {
                Text = "",
                Font = Styles.F("Segoe UI Semibold", 19F),
                ForeColor = Styles.Navy,
                AutoSize = true,
                BackColor = Color.Transparent,
                Location = new Point(142, 22)
            };
            cuerpo.Controls.Add(_lblPerfilNombre);

            _lblPerfilCodigo = new Label
            {
                Text = "",
                Font = Styles.F("Segoe UI Semibold", 9.5F),
                ForeColor = Styles.Azul,
                BackColor = Styles.AzulSuave,
                AutoSize = true,
                Padding = new Padding(10, 4, 10, 4),
                Location = new Point(144, 64)
            };
            cuerpo.Controls.Add(_lblPerfilCodigo);

            cuerpo.Controls.Add(new Label
            {
                Text = "Fundación Estrellas en la Calle · Estudiante",
                Font = Styles.F("Segoe UI", 9.5F),
                ForeColor = Styles.Gris,
                AutoSize = true,
                BackColor = Color.Transparent,
                Location = new Point(144, 102)
            });

            var estado = new Label
            {
                Text = "● Estudiante activo",
                Dock = DockStyle.Right,
                Width = 220,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleRight,
                ForeColor = Styles.Verde,
                Font = Styles.F("Segoe UI Semibold", 9.5F),
                Padding = new Padding(0, 0, 24, 0),
                BackColor = Color.Transparent
            };
            cuerpo.Controls.Add(estado);

            return borde;
        }

        TableLayoutPanel CrearDosTarjetas()
        {
            var grid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Styles.Fondo,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var datos = CrearTarjeta("Datos personales", "\uE77B",
                Styles.Azul, out Panel areaDatos);
            datos.Margin = new Padding(0, 0, 8, 16);
            grid.Controls.Add(datos, 0, 0);

            var contacto = CrearTarjeta("Contacto", "\uE717",
                Styles.Amarillo, out Panel areaContacto);
            contacto.Margin = new Padding(8, 0, 0, 16);
            grid.Controls.Add(contacto, 1, 0);

            _lblCodigo = CrearValor();
            _lblNombre = CrearValor();
            _lblApellido = CrearValor();
            AgregarFilas(areaDatos, new[]
            {
                ("Código", _lblCodigo, 48),
                ("Nombre", _lblNombre, 48),
                ("Apellido", _lblApellido, 48)
            });

            _lblTelefono = CrearValor();
            _lblDireccion = CrearValor();
            _lblEstado = CrearValor();
            _lblEstado.ForeColor = Styles.Verde;
            AgregarFilas(areaContacto, new[]
            {
                ("Número de contacto", _lblTelefono, 48),
                ("Dirección", _lblDireccion, 64),
                ("Estado", _lblEstado, 44)
            });

            return grid;
        }

        Panel CrearCursos()
        {
            var cursos = CrearTarjeta("Cursos inscritos", "\uE82D",
                Styles.Rojo, out Panel area);
            cursos.Margin = new Padding(0, 0, 0, 16);

            _cursos = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                AutoScroll = true,
                BackColor = Color.White,
                Padding = new Padding(0)
            };
            area.Controls.Add(_cursos);
            return cursos;
        }

        /// <summary>
        /// Crea una tarjeta blanca con barra de color, icono, título
        /// y un área interior donde se colocan los datos.
        /// </summary>
        Panel CrearTarjeta(string titulo, string icono, Color acento,
                           out Panel area)
        {
            var borde = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Styles.Borde,
                Padding = new Padding(1)
            };
            var cuerpo = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };

            var cabecera = new Panel { Dock = DockStyle.Top, Height = 64,
                                       BackColor = Color.White };
            cabecera.Controls.Add(Styles.Etiqueta(icono, Styles.Iconos,
                18F, acento, 24, 20));
            cabecera.Controls.Add(Styles.EtiquetaFuerte(titulo, 13F,
                Styles.Navy, 56, 20));

            area = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(24, 2, 24, 18)
            };

            cuerpo.Controls.Add(area);      // Fill
            cuerpo.Controls.Add(cabecera);  // Top
            cuerpo.Controls.Add(new Panel   // Top (último = arriba)
            {
                Dock = DockStyle.Top,
                Height = 4,
                BackColor = acento
            });
            borde.Controls.Add(cuerpo);
            return borde;
        }

        Label CrearValor()
        {
            return new Label
            {
                Text = "—",
                Dock = DockStyle.Fill,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Styles.Texto,
                Font = Styles.F("Segoe UI Semibold", 10.5F),
                AutoEllipsis = true,
                Margin = new Padding(0),
                BackColor = Color.Transparent
            };
        }

        void AgregarFilas(Panel area,
            (string etiqueta, Label valor, int alto)[] filas)
        {
            var tabla = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = filas.Length,
                BackColor = Color.White,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            for (int i = 0; i < filas.Length; i++)
            {
                tabla.RowStyles.Add(new RowStyle(SizeType.Absolute,
                    filas[i].alto));

                var nombre = new Label
                {
                    Text = filas[i].etiqueta,
                    Dock = DockStyle.Fill,
                    AutoSize = false,
                    TextAlign = ContentAlignment.MiddleLeft,
                    ForeColor = Styles.Gris,
                    Font = Styles.F("Segoe UI", 9.5F),
                    Margin = new Padding(0),
                    BackColor = Color.Transparent
                };
                tabla.Controls.Add(nombre, 0, i);
                tabla.Controls.Add(filas[i].valor, 1, i);
            }
            area.Controls.Add(tabla);
        }

        // ══════════════════════════════════════════════════════════════
        //  Datos desde MySQL
        // ══════════════════════════════════════════════════════════════
        void CargarDatos()
        {
            string codigo = _codigoEstudiante;
            string nombre = "";
            string apellido = "";
            string telefono = "";
            string direccion = "";
            int idEstudiante = 0;
            bool encontrado = false;

            try
            {
                using (var conn = Conexion.Abrir())
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand(
                        "SELECT id_estudiante, codigo_estudiante, nombre, " +
                        "apellido, numero_contacto, direccion " +
                        "FROM estudiante WHERE codigo_estudiante = @codigo " +
                        "LIMIT 1", conn))
                    {
                        cmd.Parameters.AddWithValue("@codigo",
                            _codigoEstudiante);
                        using var dr = cmd.ExecuteReader();
                        if (dr.Read())
                        {
                            encontrado = true;
                            idEstudiante = Convert.ToInt32(
                                dr["id_estudiante"]);
                            codigo = Valor(dr, "codigo_estudiante");
                            nombre = Valor(dr, "nombre");
                            apellido = Valor(dr, "apellido");
                            telefono = Valor(dr, "numero_contacto");
                            direccion = Valor(dr, "direccion");
                        }
                    }

                    if (idEstudiante > 0)
                    {
                        using var cmdCursos = new MySqlCommand(
                            "SELECT c.nombre FROM inscripciones i " +
                            "INNER JOIN curso c ON c.id_curso = i.id_curso " +
                            "WHERE i.id_estudiante = @id " +
                            "ORDER BY c.nombre", conn);
                        cmdCursos.Parameters.AddWithValue("@id", idEstudiante);
                        using var drCursos = cmdCursos.ExecuteReader();
                        while (drCursos.Read())
                            AgregarCurso(drCursos["nombre"].ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudieron cargar los datos personales:\n" +
                    ex.Message, Text, MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

            if (!encontrado)
            {
                nombre = _nombreEstudiante;
                _lblSubtitulo.Text = "No se encontró el estudiante en la base de datos.";
                MessageBox.Show(
                    "No se encontró el estudiante con código " +
                    _codigoEstudiante + ".", Text, MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            else
            {
                _lblSubtitulo.Text = (nombre + " " + apellido).Trim() +
                    "  ·  Código " + codigo;
            }

            string nombreCompleto = (nombre + " " + apellido).Trim();
            _lblPerfilNombre.Text = nombreCompleto.Length > 0
                ? nombreCompleto : _nombreEstudiante;
            _lblPerfilCodigo.Text = "Código " + codigo;
            _avatar.Iniciales = Iniciales(nombre, apellido);

            _lblCodigo.Text = codigo.Length > 0 ? codigo : "—";
            _lblNombre.Text = nombre.Length > 0 ? nombre : "—";
            _lblApellido.Text = apellido.Length > 0 ? apellido : "—";
            _lblTelefono.Text = telefono.Length > 0 ? telefono : "—";
            _lblDireccion.Text = direccion.Length > 0 ? direccion : "—";
            _lblEstado.Text = "● Activo";

            if (_cursos.Controls.Count == 0)
            {
                _cursos.Controls.Add(new Label
                {
                    Text = "Sin cursos registrados.",
                    AutoSize = true,
                    ForeColor = Styles.Gris,
                    Font = Styles.F("Segoe UI", 10F),
                    Margin = new Padding(0, 4, 0, 0)
                });
            }
        }

        void AgregarCurso(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre)) return;
            _cursos.Controls.Add(new Label
            {
                Text = nombre,
                AutoSize = true,
                BackColor = Styles.AzulSuave,
                ForeColor = Styles.Azul,
                Font = Styles.F("Segoe UI Semibold", 9F),
                Padding = new Padding(10, 6, 10, 6),
                Margin = new Padding(0, 0, 8, 8)
            });
        }

        static string Valor(MySqlDataReader dr, string columna)
        {
            int i = dr.GetOrdinal(columna);
            return dr.IsDBNull(i) ? "" : dr.GetString(i);
        }

        static string Iniciales(string nombre, string apellido)
        {
            return (PrimeraLetra(nombre) + PrimeraLetra(apellido))
                .ToUpperInvariant();
        }

        static string PrimeraLetra(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto)) return "";
            string[] partes = texto.Trim().Split(new[] { ' ' },
                StringSplitOptions.RemoveEmptyEntries);
            return partes.Length == 0 ? "" : partes[0].Substring(0, 1);
        }

        /// <summary>Círculo con las iniciales del estudiante.</summary>
        sealed class AvatarPanel : Panel
        {
            string _iniciales = "";

            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public string Iniciales
            {
                get => _iniciales;
                set { _iniciales = value ?? ""; Invalidate(); }
            }

            public AvatarPanel()
            {
                DoubleBuffered = true;
                BackColor = Color.White;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                var circulo = new Rectangle(1, 1, Width - 3, Height - 3);

                using (var relleno = new SolidBrush(Styles.AzulSuave))
                    e.Graphics.FillEllipse(relleno, circulo);
                using (var borde = new Pen(Styles.Hex("#BFDBFE"), 2))
                    e.Graphics.DrawEllipse(borde, circulo);
                using (var fuente = Styles.F("Segoe UI Semibold", 28F))
                using (var pincel = new SolidBrush(Styles.Navy))
                using (var formato = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                })
                {
                    e.Graphics.DrawString(_iniciales, fuente, pincel,
                        new RectangleF(0, 0, Width, Height), formato);
                }
            }
        }
    }
}
