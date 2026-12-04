using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using MySqlConnector;

namespace SeguimientoEducativo.Presentacion
{
                 
                                                                       
                                                                    
                                                       
                  
    public class FrmMaterias : Form
    {
        readonly string _nombreDocente;
        readonly int _idDocente;

        DataGridView _grid;
        ComboBox _cmbDocente, _cmbEstudiante;
        Label _lblSeleccion;
        Button _btnAsignarDocente, _btnAsignarAlumno;

        public FrmMaterias(string nombreDocente, int idDocente)
        {
            _nombreDocente = nombreDocente ?? "";
            _idDocente = idDocente;

            Text = "Materias - Seguimiento Educativo";
            Size = new Size(1140, 800);
            MinimumSize = new Size(960, 680);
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

            Controls.Add(root);
            Controls.Add(CrearBarraEstado());
            Controls.Add(menu);
            MainMenuStrip = menu;

            CargarMaterias();
        }

        MenuStrip CrearMenu()
        {
            var menu = new MenuStrip { BackColor = Color.White };
            var archivo = new ToolStripMenuItem("Archivo");
            archivo.DropDownItems.Add("Volver a la lista", null,
                (s, e) => Close());
            archivo.DropDownItems.Add(new ToolStripSeparator());
            archivo.DropDownItems.Add("Salir", null,
                (s, e) => Application.Exit());
            menu.Items.Add(archivo);

            var ver = new ToolStripMenuItem("Ver");
            ver.DropDownItems.Add("Actualizar materias", null,
                (s, e) => CargarMaterias());
            ver.DropDownItems.Add("Horario semanal", null,
                (s, e) => new FrmHorarioMaterias().ShowDialog(this));
            menu.Items.Add(ver);
            return menu;
        }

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

            var btnSalir = BotonNav("\uE72B", "Volver a la lista", false);
            btnSalir.Dock = DockStyle.Bottom;
            btnSalir.Height = 48;
            btnSalir.Click += (s, e) => Close();
            p.Controls.Add(btnSalir);

            var btnMaterias = BotonNav("\uE8F1", "Materias", true);
            btnMaterias.Dock = DockStyle.Top;
            p.Controls.Add(btnMaterias);

            var btnDocentes = BotonNav("\uE716", "Docentes", false);
            btnDocentes.Dock = DockStyle.Top;
            btnDocentes.Click += (s, e) => AbrirDocentes();
            p.Controls.Add(btnDocentes);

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
                b.Controls.Add(new Panel
                {
                    Dock = DockStyle.Left,
                    Width = 4,
                    BackColor = Styles.Amarillo
                });
            return b;
        }

        Panel CrearEncabezado()
        {
            var p = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            p.Controls.Add(Styles.EtiquetaFuerte("Materias",
                19F, Styles.Navy, 28, 16));
            p.Controls.Add(Styles.Etiqueta(
                "Cursos registrados, docente asignado y alumnos inscritos",
                "Segoe UI", 9.5F, Styles.Gris, 30, 52));

            string hoy = DateTime.Now.ToString(
                "dddd, d 'de' MMMM 'de' yyyy", new CultureInfo("es-BO"));
            p.Controls.Add(new Label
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
            });
            return p;
        }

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
            var asignacion = CrearPanelAsignacion();

            cuerpo.Controls.Add(_grid);               
            cuerpo.Controls.Add(asignacion);            
            cuerpo.Controls.Add(pie);                   
            return contenedor;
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

            g.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Id",
                HeaderText = "ID",
                FillWeight = 8
            });
            g.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Nombre",
                HeaderText = "Materia",
                FillWeight = 34
            });
            g.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Fecha",
                HeaderText = "Fecha",
                FillWeight = 12
            });
            g.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Docente",
                HeaderText = "Docente",
                FillWeight = 26
            });
            g.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Alumnos",
                HeaderText = "Alumnos",
                FillWeight = 10,
                DefaultCellStyle =
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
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

            g.SelectionChanged += (s, e) => ActualizarAsignacion();
            return g;
        }

        Panel CrearPanelAsignacion()
        {
            var p = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 140,
                BackColor = Styles.Hex("#F8FAFC"),
                Padding = new Padding(18, 10, 18, 10)
            };

            var filas = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = Color.Transparent,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            filas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            filas.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            filas.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            filas.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));

            _lblSeleccion = new Label
            {
                Text = "Selecciona una materia para asignarle docente y alumnos.",
                Dock = DockStyle.Fill,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Styles.Gris,
                Font = Styles.F("Segoe UI", 9.5F),
                BackColor = Color.Transparent,
                Margin = new Padding(0)
            };
            filas.Controls.Add(_lblSeleccion, 0, 0);

                                    
            var filaDocente = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent,
                Margin = new Padding(0)
            };
            filaDocente.Controls.Add(new Label
            {
                Text = "Docente:",
                Width = 76,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Styles.Gris,
                Font = Styles.F("Segoe UI", 9.5F),
                BackColor = Color.Transparent
            });
            _cmbDocente = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Width = 300,
                Font = Styles.F("Segoe UI", 10F),
                Enabled = false
            };
            filaDocente.Controls.Add(_cmbDocente);
            _btnAsignarDocente = Styles.Boton("Asignar docente",
                Styles.Azul, Color.White);
            _btnAsignarDocente.Width = 150;
            _btnAsignarDocente.Margin = new Padding(8, 0, 0, 0);
            _btnAsignarDocente.Enabled = false;
            _btnAsignarDocente.Click += (s, e) => AsignarDocente();
            filaDocente.Controls.Add(_btnAsignarDocente);
            filas.Controls.Add(filaDocente, 0, 1);

                                   
            var filaAlumno = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent,
                Margin = new Padding(0)
            };
            filaAlumno.Controls.Add(new Label
            {
                Text = "Alumno:",
                Width = 76,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Styles.Gris,
                Font = Styles.F("Segoe UI", 9.5F),
                BackColor = Color.Transparent
            });
            _cmbEstudiante = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Width = 300,
                Font = Styles.F("Segoe UI", 10F),
                Enabled = false
            };
            filaAlumno.Controls.Add(_cmbEstudiante);
            _btnAsignarAlumno = Styles.Boton("Asignar a alumno",
                Styles.Verde, Color.White);
            _btnAsignarAlumno.Width = 150;
            _btnAsignarAlumno.Margin = new Padding(8, 0, 0, 0);
            _btnAsignarAlumno.Enabled = false;
            _btnAsignarAlumno.Click += (s, e) => AsignarAlumno();
            filaAlumno.Controls.Add(_btnAsignarAlumno);
            filas.Controls.Add(filaAlumno, 0, 2);

            p.Controls.Add(filas);
            return p;
        }

        Panel CrearPie()
        {
            var p = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 64,
                BackColor = Color.White,
                Padding = new Padding(18, 12, 18, 12)
            };

            p.Controls.Add(new Label
            {
                Text = "Solo el administrador puede crear materias y asignarlas.",
                Dock = DockStyle.Fill,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Styles.Gris,
                Font = Styles.F("Segoe UI", 9.5F),
                BackColor = Color.Transparent
            });

            var btnAgregar = Styles.Boton("Añadir materia",
                Styles.Verde, Color.White);
            btnAgregar.Dock = DockStyle.Right;
            btnAgregar.Width = 160;
            btnAgregar.Click += (s, e) => AbrirAgregarMateria();
            p.Controls.Add(btnAgregar);

            var btnCerrar = Styles.BotonContorno("Volver",
                Styles.Borde, Styles.Navy);
            btnCerrar.Dock = DockStyle.Right;
            btnCerrar.Width = 110;
            btnCerrar.Margin = new Padding(0, 0, 8, 0);
            btnCerrar.Click += (s, e) => Close();
            p.Controls.Add(btnCerrar);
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
                "Admin: " + _nombreDocente));
            return barra;
        }

                                                                         
                 
                                                                         
        void CargarMaterias()
        {
            _grid.Rows.Clear();
            try
            {
                using var conn = Conexion.Abrir();
                conn.Open();
                using var cmd = new MySqlCommand(
                    "SELECT c.id_curso, c.nombre, c.fecha, " +
                    "CONCAT(u.nombre, ' ', u.apellido) AS docente, " +
                    "(SELECT COUNT(*) FROM inscripciones i " +
                    " WHERE i.id_curso = c.id_curso) AS alumnos " +
                    "FROM curso c " +
                    "LEFT JOIN usuario u ON u.id_usuario = c.id_docente " +
                    "ORDER BY c.nombre", conn);
                using var dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    _grid.Rows.Add(
                        dr["id_curso"].ToString(),
                        dr["nombre"].ToString(),
                        dr.IsDBNull(dr.GetOrdinal("fecha"))
                            ? "Sin fecha"
                            : Convert.ToDateTime(dr["fecha"])
                                .ToString("dd/MM/yyyy"),
                        dr.IsDBNull(dr.GetOrdinal("docente"))
                            ? "Sin docente" : dr["docente"].ToString(),
                        dr["alumnos"].ToString());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo cargar la lista de materias:\n" + Conexion.MensajeError(ex),
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            ActualizarAsignacion();
        }

        void ActualizarAsignacion()
        {
            bool haySeleccion = _grid.CurrentRow != null;
            _cmbDocente.Enabled = haySeleccion;
            _btnAsignarDocente.Enabled = haySeleccion;
            _cmbEstudiante.Enabled = haySeleccion;
            _btnAsignarAlumno.Enabled = haySeleccion;

            if (!haySeleccion)
            {
                _lblSeleccion.Text =
                    "Selecciona una materia para asignarle docente y alumnos.";
                return;
            }

            _lblSeleccion.Text = "Materia seleccionada: " +
                Texto(_grid.CurrentRow, "Nombre") +
                " · Docente: " + Texto(_grid.CurrentRow, "Docente") +
                " · Alumnos: " + Texto(_grid.CurrentRow, "Alumnos");
            CargarDocentesDisponibles();
            CargarEstudiantesDisponibles();
        }

        void CargarDocentesDisponibles()
        {
            _cmbDocente.Items.Clear();
            try
            {
                using var conn = Conexion.Abrir();
                conn.Open();
                using var cmd = new MySqlCommand(
                    "SELECT id_usuario, CONCAT(nombre, ' ', apellido) " +
                    "AS nombre FROM usuario WHERE rol = 'docente' " +
                    "ORDER BY apellido, nombre", conn);
                using var dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    _cmbDocente.Items.Add(new Item(
                        Convert.ToInt32(dr["id_usuario"]),
                        dr["nombre"].ToString()));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudieron cargar los docentes:\n" + Conexion.MensajeError(ex),
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            if (_cmbDocente.Items.Count > 0)
                _cmbDocente.SelectedIndex = 0;
        }

        void CargarEstudiantesDisponibles()
        {
            _cmbEstudiante.Items.Clear();
            try
            {
                using var conn = Conexion.Abrir();
                conn.Open();
                using var cmd = new MySqlCommand(
                    "SELECT id_estudiante, " +
                    "CONCAT(nombre, ' ', apellido, ' (', " +
                    "codigo_estudiante, ')') AS nombre " +
                    "FROM estudiante ORDER BY apellido, nombre", conn);
                using var dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    _cmbEstudiante.Items.Add(new Item(
                        Convert.ToInt32(dr["id_estudiante"]),
                        dr["nombre"].ToString()));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudieron cargar los estudiantes:\n" + Conexion.MensajeError(ex),
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            if (_cmbEstudiante.Items.Count > 0)
                _cmbEstudiante.SelectedIndex = 0;
        }

        void AsignarDocente()
        {
            if (_grid.CurrentRow == null || _cmbDocente.SelectedItem == null)
                return;

            int idCurso = Convert.ToInt32(Texto(_grid.CurrentRow, "Id"));
            var docente = (Item)_cmbDocente.SelectedItem;

            try
            {
                using var conn = Conexion.Abrir();
                conn.Open();
                using var cmd = new MySqlCommand(
                    "UPDATE curso SET id_docente = @docente " +
                    "WHERE id_curso = @curso", conn);
                cmd.Parameters.AddWithValue("@docente", docente.Id);
                cmd.Parameters.AddWithValue("@curso", idCurso);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Docente asignado correctamente.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarMaterias();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo asignar el docente:\n" + Conexion.MensajeError(ex),
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        void AsignarAlumno()
        {
            if (_grid.CurrentRow == null ||
                _cmbEstudiante.SelectedItem == null)
                return;

            int idCurso = Convert.ToInt32(Texto(_grid.CurrentRow, "Id"));
            var estudiante = (Item)_cmbEstudiante.SelectedItem;

            try
            {
                using var conn = Conexion.Abrir();
                conn.Open();
                using var cmd = new MySqlCommand(
                    "INSERT INTO inscripciones " +
                    "(fecha_inscripcion, id_estudiante, id_curso) " +
                    "VALUES (@fecha, @estudiante, @curso)", conn);
                cmd.Parameters.AddWithValue("@fecha", DateTime.Today);
                cmd.Parameters.AddWithValue("@estudiante", estudiante.Id);
                cmd.Parameters.AddWithValue("@curso", idCurso);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Alumno inscrito en la materia.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarMaterias();
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                MessageBox.Show(
                    "El alumno ya está inscrito en esta materia.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo inscribir al alumno:\n" + Conexion.MensajeError(ex),
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        void AbrirAgregarMateria()
        {
            using var dlg = new FrmAgregarMateria();
            if (dlg.ShowDialog(this) == DialogResult.OK)
                CargarMaterias();
        }

        void AbrirDocentes()
        {
            Hide();
            var frm = new FrmDocentes(_nombreDocente, _idDocente);
            frm.FormClosed += (s, e) => { Show(); Activate(); };
            frm.Show();
        }

        static string Texto(DataGridViewRow row, string columna)
        {
            object v = row.Cells[columna].Value;
            return v == null ? "" : v.ToString();
        }

        sealed class Item
        {
            public int Id { get; }
            public string Nombre { get; }
            public Item(int id, string nombre)
            {
                Id = id;
                Nombre = nombre;
            }
            public override string ToString() => Nombre;
        }
    }
}
