using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using MySqlConnector;

namespace SeguimientoEducativo.Presentacion
{
    /// <summary>
    /// Ventana independiente con el listado completo de estudiantes.
    /// Desde aquí se puede pasar lista o abrir la información de un
    /// estudiante con doble clic (o con el botón "Ver información").
    /// </summary>
    public class FrmListaEstudiantes : Form
    {
        readonly string _nombreDocente;
        readonly int _idDocente;
        readonly bool _esAdmin;

        DataGridView _grid;
        TextBox _txtBuscar;
        Label _lblTotal;
        Label _lblResumen;

        public FrmListaEstudiantes(string nombreDocente, int idDocente,
                                   bool esAdmin = false)
        {
            _nombreDocente = nombreDocente ?? "";
            _idDocente = idDocente;
            _esAdmin = esAdmin;

            Text = "Lista de estudiantes - Seguimiento Educativo";
            Size = new Size(1180, 760);
            MinimumSize = new Size(980, 620);
            StartPosition = FormStartPosition.CenterScreen;
            Font = Styles.F("Segoe UI", 10F);
            BackColor = Styles.Fondo;
            AutoScaleMode = AutoScaleMode.Dpi;

            var menu = CrearMenu();
            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2,
                Margin = new Padding(0),
                Padding = new Padding(0),
                BackColor = Styles.Fondo
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 236F));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 88F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            root.Controls.Add(CrearMarca(), 0, 0);
            root.Controls.Add(CrearNavegacion(), 0, 1);
            root.Controls.Add(CrearEncabezado(), 1, 0);
            root.Controls.Add(CrearContenido(), 1, 1);

            Controls.Add(root);       // Fill
            Controls.Add(CrearBarraEstado()); // Bottom
            Controls.Add(menu);       // Top
            MainMenuStrip = menu;

            CargarEstudiantes();
        }

        // ══════════════════════════════════════════════════════════════
        //  Menú superior
        // ══════════════════════════════════════════════════════════════
        MenuStrip CrearMenu()
        {
            var menu = new MenuStrip { BackColor = Color.White };

            var archivo = new ToolStripMenuItem("Archivo");
            archivo.DropDownItems.Add("Cerrar sesión", null,
                (s, e) => Close());
            menu.Items.Add(archivo);

            var ver = new ToolStripMenuItem("Ver");
            ver.DropDownItems.Add("Actualizar lista", null,
                (s, e) => CargarEstudiantes());
            menu.Items.Add(ver);

            menu.Items.Add(new ToolStripMenuItem("Herramientas"));
            menu.Items.Add(new ToolStripMenuItem("Ayuda"));
            return menu;
        }

        // ══════════════════════════════════════════════════════════════
        //  Marca / barra lateral
        // ══════════════════════════════════════════════════════════════
        Panel CrearMarca()
        {
            var p = new Panel { Dock = DockStyle.Fill, BackColor = Styles.Navy };
            p.Controls.Add(Styles.Etiqueta("\uE7BE", Styles.Iconos, 22F,
                Styles.Amarillo, 20, 24));
            p.Controls.Add(Styles.EtiquetaFuerte("SOS-ciety", 14F,
                Color.White, 62, 20));
            p.Controls.Add(Styles.Etiqueta("Seguimiento Educativo",
                "Segoe UI", 8.5F, Styles.TextoSuave, 64, 48));
            return p;
        }

        Panel CrearNavegacion()
        {
            var p = new Panel { Dock = DockStyle.Fill, BackColor = Styles.Navy };

            var btnSalir = BotonNav("\uE7E8", "Cerrar sesión", false);
            btnSalir.Dock = DockStyle.Bottom;
            btnSalir.Height = 48;
            btnSalir.Click += (s, e) => Close();
            p.Controls.Add(btnSalir);

            var btnAsistencia = BotonNav("\uE9D5", "Asistencia", false);
            btnAsistencia.Dock = DockStyle.Top;
            btnAsistencia.Click += (s, e) => AbrirAsistencia();
            p.Controls.Add(btnAsistencia);

            // Solo el administrador ve Docentes y Materias.
            if (_esAdmin)
            {
                var btnMaterias = BotonNav("\uE8F1", "Materias", false);
                btnMaterias.Dock = DockStyle.Top;
                btnMaterias.Click += (s, e) => AbrirMaterias();
                p.Controls.Add(btnMaterias);

                var btnDocentes = BotonNav("\uE716", "Docentes", false);
                btnDocentes.Dock = DockStyle.Top;
                btnDocentes.Click += (s, e) => AbrirDocentes();
                p.Controls.Add(btnDocentes);
            }

            var btnLista = BotonNav("\uE716", "Lista de estudiantes", true);
            btnLista.Dock = DockStyle.Top;
            p.Controls.Add(btnLista);

            return p;
        }

        Button BotonNav(string icono, string texto, bool activo)
        {
            var b = new Button
            {
                Text = texto,
                Height = 46,
                FlatStyle = FlatStyle.Flat,
                BackColor = activo ? Styles.NavyClaro : Styles.Navy,
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(52, 0, 0, 0),
                Font = Styles.F("Segoe UI", 10.5F),
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = Styles.NavyClaro;

            var glifo = Styles.Etiqueta(icono, Styles.Iconos, 13F,
                Color.White, 20, 14);
            glifo.Click += (s, e) => b.PerformClick();
            b.Controls.Add(glifo);

            if (activo)
            {
                b.Controls.Add(new Panel
                {
                    Dock = DockStyle.Left,
                    Width = 4,
                    BackColor = Styles.Amarillo
                });
            }
            return b;
        }

        // ══════════════════════════════════════════════════════════════
        //  Encabezado
        // ══════════════════════════════════════════════════════════════
        Panel CrearEncabezado()
        {
            var p = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            p.Controls.Add(Styles.EtiquetaFuerte("Lista de estudiantes",
                19F, Styles.Navy, 28, 16));
            p.Controls.Add(Styles.Etiqueta(
                "Fundación Estrellas en la Calle · Estudiantes registrados",
                "Segoe UI", 9.5F, Styles.Gris, 30, 52));

            string hoy = DateTime.Now.ToString(
                "dddd, d 'de' MMMM 'de' yyyy", new CultureInfo("es-BO"));
            var fecha = new Label
            {
                Text = hoy,
                Dock = DockStyle.Right,
                Width = 320,
                AutoSize = false,
                ForeColor = Styles.Gris,
                Font = Styles.F("Segoe UI", 9.5F),
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(0, 0, 28, 0),
                BackColor = Color.Transparent
            };
            p.Controls.Add(fecha);
            return p;
        }

        // ══════════════════════════════════════════════════════════════
        //  Contenido: búsqueda, tabla y acciones
        // ══════════════════════════════════════════════════════════════
        Panel CrearContenido()
        {
            var contenedor = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Styles.Fondo,
                Padding = new Padding(24, 20, 24, 20)
            };

            var borde = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Styles.Borde,
                Padding = new Padding(1)
            };
            var cuerpo = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            borde.Controls.Add(cuerpo);
            contenedor.Controls.Add(borde);

            _grid = CrearGrid();
            var pie = CrearPie();
            var barra = CrearBarraBusqueda();

            cuerpo.Controls.Add(_grid);   // Fill
            cuerpo.Controls.Add(pie);     // Bottom
            cuerpo.Controls.Add(barra);   // Top
            return contenedor;
        }

        Panel CrearBarraBusqueda()
        {
            var p = new Panel
            {
                Dock = DockStyle.Top,
                Height = 64,
                BackColor = Color.White,
                Padding = new Padding(18, 14, 18, 12)
            };

            var caja = new Panel
            {
                Left = 18,
                Top = 14,
                Width = 440,
                Height = 36,
                BackColor = Styles.Hex("#F3F4F6"),
                Anchor = AnchorStyles.Top | AnchorStyles.Left
            };
            caja.Controls.Add(Styles.Etiqueta("\uE721", Styles.Iconos,
                11F, Styles.GrisSuave, 10, 10));

            _txtBuscar = new TextBox
            {
                Left = 34,
                Top = 7,
                Width = 390,
                BorderStyle = BorderStyle.None,
                BackColor = Styles.Hex("#F3F4F6"),
                Font = Styles.F("Segoe UI", 10.5F),
                PlaceholderText = "Buscar por nombre, apellido o código..."
            };
            _txtBuscar.TextChanged += (s, e) => FiltrarEstudiantes();
            caja.Controls.Add(_txtBuscar);
            p.Controls.Add(caja);

            _lblTotal = new Label
            {
                Text = "Estudiantes: 0",
                Dock = DockStyle.Right,
                Width = 220,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleRight,
                ForeColor = Styles.Gris,
                Font = Styles.F("Segoe UI Semibold", 9.5F),
                Padding = new Padding(0, 0, 4, 0),
                BackColor = Color.Transparent
            };
            p.Controls.Add(_lblTotal);
            return p;
        }

        DataGridView CrearGrid()
        {
            var g = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                RowHeadersVisible = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BorderStyle = BorderStyle.None,
                BackgroundColor = Color.White,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                EnableHeadersVisualStyles = false,
                ColumnHeadersHeight = 42,
                GridColor = Styles.Hex("#EEF1F6"),
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                Font = Styles.F("Segoe UI", 10F)
            };
            g.RowTemplate.Height = 40;
            g.DefaultCellStyle.Padding = new Padding(10, 0, 10, 0);
            g.DefaultCellStyle.BackColor = Color.White;
            g.DefaultCellStyle.ForeColor = Styles.Texto;
            g.DefaultCellStyle.SelectionBackColor = Styles.Hex("#DBEAFE");
            g.DefaultCellStyle.SelectionForeColor = Styles.Navy;
            g.AlternatingRowsDefaultCellStyle.BackColor = Styles.Hex("#FAFBFD");
            g.ColumnHeadersDefaultCellStyle.BackColor = Styles.Navy;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font =
                Styles.F("Segoe UI Semibold", 10F);
            g.ColumnHeadersDefaultCellStyle.Padding =
                new Padding(10, 0, 10, 0);
            g.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;

            g.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "IdEstudiante",
                Visible = false
            });
            g.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Codigo",
                HeaderText = "Código",
                FillWeight = 18
            });
            g.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Nombre",
                HeaderText = "Nombre",
                FillWeight = 27
            });
            g.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Apellido",
                HeaderText = "Apellido",
                FillWeight = 27
            });
            g.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Contacto",
                HeaderText = "Contacto",
                FillWeight = 18
            });
            g.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Cursos",
                HeaderText = "Cursos",
                FillWeight = 10
            });

            foreach (DataGridViewColumn col in g.Columns)
            {
                col.HeaderCell.Style.BackColor = Styles.Navy;
                col.HeaderCell.Style.ForeColor = Color.White;
                col.HeaderCell.Style.SelectionBackColor = Styles.Navy;
                col.HeaderCell.Style.SelectionForeColor = Color.White;
                col.HeaderCell.Style.Font = Styles.F("Segoe UI Semibold", 10F);
                col.HeaderCell.Style.Padding = new Padding(10, 0, 10, 0);
            }

            g.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0) AbrirEstudiante(g.Rows[e.RowIndex]);
            };
            g.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter && g.CurrentRow != null)
                {
                    e.Handled = true;
                    AbrirEstudiante(g.CurrentRow);
                }
            };
            return g;
        }

        Panel CrearPie()
        {
            var p = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 70,
                BackColor = Color.White,
                Padding = new Padding(18, 14, 18, 14)
            };

            _lblResumen = new Label
            {
                Text = "Doble clic en un estudiante para abrir su información.",
                Dock = DockStyle.Fill,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Styles.Gris,
                Font = Styles.F("Segoe UI", 9.5F),
                BackColor = Color.Transparent
            };
            p.Controls.Add(_lblResumen);

            var acciones = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                AutoSize = true,
                BackColor = Color.White
            };

            var btnAgregar = Styles.Boton("Añadir estudiante",
                Styles.Verde, Color.White);
            btnAgregar.Width = 160;
            btnAgregar.Margin = new Padding(8, 0, 0, 0);
            btnAgregar.Click += (s, e) => AbrirAgregarEstudiante();
            acciones.Controls.Add(btnAgregar);

            var btnInfo = Styles.Boton("Ver información",
                Styles.Azul, Color.White);
            btnInfo.Width = 160;
            btnInfo.Margin = new Padding(8, 0, 0, 0);
            btnInfo.Click += (s, e) => AbrirEstudiante(_grid.CurrentRow);
            acciones.Controls.Add(btnInfo);

            var btnAsistencia = Styles.Boton("Pasar lista",
                Styles.Navy, Color.White);
            btnAsistencia.Width = 150;
            btnAsistencia.Margin = new Padding(8, 0, 0, 0);
            btnAsistencia.Click += (s, e) => AbrirAsistencia();
            acciones.Controls.Add(btnAsistencia);

            p.Controls.Add(acciones);
            return p;
        }

        StatusStrip CrearBarraEstado()
        {
            var barra = new StatusStrip
            {
                BackColor = Styles.Hex("#EEF1F6"),
                SizingGrip = false
            };
            barra.Items.Add(new ToolStripStatusLabel("●")
            { ForeColor = Styles.Verde });
            barra.Items.Add(new ToolStripStatusLabel("Conectado a MySQL"));
            barra.Items.Add(new ToolStripStatusLabel { Spring = true });
            barra.Items.Add(new ToolStripStatusLabel(
                (_esAdmin ? "Administrador: " : "Docente: ") + _nombreDocente));
            return barra;
        }

        // ══════════════════════════════════════════════════════════════
        //  Datos
        // ══════════════════════════════════════════════════════════════
        void CargarEstudiantes()
        {
            _grid.Rows.Clear();
            int count = 0;
            try
            {
                using (var conn = Conexion.Abrir())
                {
                    conn.Open();
                    using var cmd = new MySqlCommand(
                        "SELECT e.id_estudiante, e.codigo_estudiante, " +
                        "e.nombre, e.apellido, e.numero_contacto, " +
                        "COUNT(i.id_inscripcion) AS cursos " +
                        "FROM estudiante e " +
                        "LEFT JOIN inscripciones i " +
                        "ON i.id_estudiante = e.id_estudiante " +
                        "GROUP BY e.id_estudiante, e.codigo_estudiante, " +
                        "e.nombre, e.apellido, e.numero_contacto " +
                        "ORDER BY e.apellido, e.nombre", conn);
                    using var dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        _grid.Rows.Add(
                            Convert.ToInt32(dr["id_estudiante"]),
                            dr["codigo_estudiante"].ToString(),
                            dr["nombre"].ToString(),
                            dr["apellido"].ToString(),
                            dr.IsDBNull(dr.GetOrdinal("numero_contacto"))
                                ? "" : dr["numero_contacto"].ToString(),
                            dr["cursos"].ToString());
                        count++;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo cargar la lista de estudiantes:\n" + Conexion.MensajeError(ex),
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            _lblTotal.Text = "Estudiantes: " + count;
            if (_lblResumen != null)
                _lblResumen.Text = count +
                    " estudiantes · doble clic para abrir su información.";
            FiltrarEstudiantes();
        }

        void FiltrarEstudiantes()
        {
            string filtro = (_txtBuscar.Text ?? "").Trim().ToLowerInvariant();
            int visibles = 0;
            foreach (DataGridViewRow row in _grid.Rows)
            {
                if (row.IsNewRow) continue;
                string codigo = Texto(row, "Codigo").ToLowerInvariant();
                string nombre = Texto(row, "Nombre").ToLowerInvariant();
                string apellido = Texto(row, "Apellido").ToLowerInvariant();
                bool coincide = filtro.Length == 0 ||
                    codigo.Contains(filtro) ||
                    nombre.Contains(filtro) ||
                    apellido.Contains(filtro);
                row.Visible = coincide;
                if (coincide) visibles++;
            }
            _lblTotal.Text = "Estudiantes: " + visibles;
        }

        static string Texto(DataGridViewRow row, string columna)
        {
            object v = row.Cells[columna].Value;
            return v == null ? "" : v.ToString();
        }

        // ══════════════════════════════════════════════════════════════
        //  Navegación
        // ══════════════════════════════════════════════════════════════
        void AbrirEstudiante(DataGridViewRow row)
        {
            if (row == null)
            {
                MessageBox.Show("Seleccione un estudiante de la lista.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string codigo = Texto(row, "Codigo");
            string nombre = (Texto(row, "Nombre") + " " +
                             Texto(row, "Apellido")).Trim();

            Hide();
            var frm = new FrmPrincipal(nombre, codigo);
            frm.FormClosed += (s, e) => { Show(); Activate(); };
            frm.Show();
        }

        void AbrirAsistencia()
        {
            Hide();
            var frm = new FrmAsistencia();
            frm.FormClosed += (s, e) => { Show(); Activate(); };
            frm.Show();
        }

        void AbrirAgregarEstudiante()
        {
            using var dlg = new FrmAgregarEstudiante();
            if (dlg.ShowDialog(this) == DialogResult.OK)
                CargarEstudiantes();
        }

        void AbrirDocentes()
        {
            Hide();
            var frm = new FrmDocentes(_nombreDocente, _idDocente);
            frm.FormClosed += (s, e) =>
            {
                Show();
                Activate();
                CargarEstudiantes();
            };
            frm.Show();
        }

        void AbrirMaterias()
        {
            Hide();
            var frm = new FrmMaterias(_nombreDocente, _idDocente);
            frm.FormClosed += (s, e) =>
            {
                Show();
                Activate();
                CargarEstudiantes();
            };
            frm.Show();
        }
    }
}
