using System;
using System.Drawing;
using System.Windows.Forms;
using MySqlConnector;
using SeguimientoEducativo;
using SeguimientoEducativo.Datos;

namespace SeguimientoEducativo.Presentacion
{
    public class FrmAdmin : FrmMenuDocente
    {
        readonly string _nombreDocente;
        readonly int _idDocente;

        DataGridView _gridDocentes;
        TextBox _txtNombreMateria;

        public FrmAdmin(string nombreDocente, int idDocente) : base(nombreDocente, idDocente)
        {
            _nombreDocente = nombreDocente;
            _idDocente = idDocente;

            Text = "Admin - Seguimiento Educativo";
            Size = new Size(1100, 780);
            MinimumSize = new Size(950, 680);
            StartPosition = FormStartPosition.CenterScreen;
            Font = Styles.F("Segoe UI", 10F);
            BackColor = Styles.Fondo;

            CargarDocentes();
            CargarEstudiantes();

            var header = CrearEncabezado();
            var contenido = CrearContenido();
            // CrearPie se llama en la cadena de Controls.Add, se define al final

            Controls.Add(contenido);
            Controls.Add(CrearPie());
            Controls.Add(header);
        }

        Panel CrearEncabezado()
        {
            var p = new BufferedPanel { Dock = DockStyle.Top, Height = 96, BackColor = Styles.Navy };
            p.Controls.Add(Styles.EtiquetaFuerte("Panel de Administración", 20F, Color.White, 28, 18));

            var lblDocente = new Label
            {
                Text = "Docente: " + _nombreDocente,
                Font = Styles.F("Segoe UI", 9.5F),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(30, 56)
            };
            p.Controls.Add(lblDocente);

            var btnCerrar = new RoundedButton
            {
                Text = "✕",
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

        Panel CrearContenido()
        {
            var contenedor = new BufferedPanel { Dock = DockStyle.Fill, BackColor = Styles.Fondo, Padding = new Padding(28, 24, 28, 24) };

            var panelMaterias = new BentoCard { Dock = DockStyle.Left, Width = 500,
                FillColor = Color.White, BorderColor = Theme.Border, BorderRadius = 14F,
                Margin = new Padding(0, 0, 12, 0), Padding = new Padding(20, 16, 20, 16) };
            panelMaterias.Controls.Add(Styles.EtiquetaFuerte("Gestión de Materias", 14F, Styles.Navy, 16, 12));
            panelMaterias.Controls.Add(new Label { Text = "Nombre de la materia:", Font = Styles.F("Segoe UI", 10F), ForeColor = Styles.Gris, Location = new Point(24, 52), AutoSize = true });
            _txtNombreMateria = new AnimatedTextBox { Font = Styles.F("Segoe UI", 10F), BorderStyle = BorderStyle.FixedSingle, Location = new Point(24, 74), Width = 400 };
            panelMaterias.Controls.Add(_txtNombreMateria);
            var btnCrearMateria = Styles.Boton("Crear materia", Styles.Azul, Color.White);
            btnCrearMateria.Location = new Point(24, 118);
            btnCrearMateria.Click += (s, e) => CrearMateria();
            panelMaterias.Controls.Add(btnCrearMateria);

            var panelEstudiantes = new BentoCard { Dock = DockStyle.Fill,
                FillColor = Color.White, BorderColor = Theme.Border, BorderRadius = 14F,
                Padding = new Padding(20, 16, 20, 16) };
            panelEstudiantes.Controls.Add(Styles.EtiquetaFuerte("Estudiantes Registrados", 14F, Styles.Navy, 16, 12));

            _gridDocentes = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BorderStyle = BorderStyle.None,
                BackgroundColor = Color.White,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                EnableHeadersVisualStyles = false,
                ColumnHeadersHeight = 42,
                GridColor = Styles.Hex("#EEF1F6"),
                Font = Styles.F("Segoe UI", 10F)
            };
            _gridDocentes.RowTemplate.Height = 38;
            _gridDocentes.DefaultCellStyle.Padding = new Padding(8);
            _gridDocentes.DefaultCellStyle.BackColor = Color.White;
            _gridDocentes.DefaultCellStyle.ForeColor = Styles.Texto;
            _gridDocentes.DefaultCellStyle.SelectionBackColor = Styles.Hex("#DBEAFE");
            _gridDocentes.DefaultCellStyle.SelectionForeColor = Styles.Navy;
            _gridDocentes.AlternatingRowsDefaultCellStyle.BackColor = Styles.Hex("#FAFBFD");
            CargarDocentesEnGrid();

            var btnAgregarEstudiante = Styles.Boton("Agregar estudiante", Styles.Azul, Color.White);
            btnAgregarEstudiante.Dock = DockStyle.Bottom;
            btnAgregarEstudiante.Height = 40;
            btnAgregarEstudiante.Click += (s, e) => AbrirAgregarEstudiante();
            panelEstudiantes.Controls.Add(btnAgregarEstudiante);

            var panelInfo = new BufferedPanel { Dock = DockStyle.Bottom, Height = 140, BackColor = Color.White, Padding = new Padding(20, 12, 20, 12) };
            panelInfo.Controls.Add(Styles.Etiqueta("Docente:", "Segoe UI", 10F, Styles.Gris, 24, 18));
            panelInfo.Controls.Add(new Label { Name = "lblDocenteInfo", Text = "Ningún docente seleccionado", Font = Styles.F("Segoe UI", 10F), ForeColor = Styles.Navy, Location = new Point(24, 40), AutoSize = true });
            panelInfo.Controls.Add(Styles.Etiqueta("Materia:", "Segoe UI", 10F, Styles.Gris, 24, 80));
            panelInfo.Controls.Add(new Label { Name = "lblMateriaInfo", Text = "Sin materia", Font = Styles.F("Segoe UI", 10F), ForeColor = Styles.Navy, Location = new Point(24, 100), AutoSize = true });
            panelInfo.Visible = false;
            panelEstudiantes.Controls.Add(panelInfo);

            var table = new BufferedTableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = Styles.Fondo, Padding = new Padding(0) };
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            table.Controls.Add(panelMaterias, 0, 0);
            table.Controls.Add(panelEstudiantes, 1, 0);

            contenedor.Controls.Add(table);
            return contenedor;
        }

        void CargarDocentes()
        {
            try
            {
                using var conn = Conexion.Abrir();
                conn.Open();
                using var cmd = new MySqlCommand(
                    "SELECT u.id_usuario, CONCAT(u.nombre, ' ', u.apellido) AS nombre, c.nombre AS materia " +
                    "FROM usuario u LEFT JOIN inscripciones i ON i.id_estudiante = u.id_usuario LEFT JOIN curso c ON c.id_curso = i.id_curso WHERE u.id_usuario > 0 ORDER BY u.nombre", conn);
                using var dr = cmd.ExecuteReader();
                var lista = new System.Collections.Generic.List<string>();
                while (dr.Read())
                {
                    lista.Add($"ID: {dr["id_usuario"]} | {dr["nombre"]} | Materia: {dr["materia"] ?? "Ninguna"}");
                }
                MessageBox.Show($"Total de registros: {lista.Count}", "Docentes", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        void CargarEstudiantes()
        {
            try
            {
                using var conn = Conexion.Abrir();
                conn.Open();
                using var cmd = new MySqlCommand("SELECT id_estudiante, codigo_estudiante, nombre, apellido FROM estudiante ORDER BY nombre", conn);
                using var dr = cmd.ExecuteReader();
                var filas = new System.Collections.Generic.List<string>();
                while (dr.Read())
                {
                    filas.Add($"ID: {dr["id_estudiante"]} | Código: {dr["codigo_estudiante"]} | {dr["nombre"]} {dr["apellido"]}");
                }
                MessageBox.Show($"Total de estudiantes: {filas.Count}", "Estudiantes", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        void CrearMateria()
        {
            string nombre = (_txtNombreMateria.Text ?? "").Trim();
            if (string.IsNullOrEmpty(nombre))
            {
                MessageBox.Show("Ingrese el nombre de la materia.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                using var conn = Conexion.Abrir();
                conn.Open();
                using var cmd = new MySqlCommand("INSERT INTO curso (nombre, fecha) VALUES (@nombre, @fecha)", conn);
                cmd.Parameters.AddWithValue("@nombre", nombre);
                cmd.Parameters.AddWithValue("@fecha", DateTime.Today);
                cmd.ExecuteNonQuery();
                ServicioNotificaciones.NotificarNuevaMateria(nombre);
                MessageBox.Show("Materia creada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _txtNombreMateria.Clear();
                CargarDocentesEnGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        void CargarDocentesEnGrid()
        {
            try
            {
                using var conn = Conexion.Abrir();
                conn.Open();
                using var cmd = new MySqlCommand(
                    "SELECT u.id_usuario, CONCAT(u.nombre, ' ', u.apellido) AS nombre_docente, c.nombre AS materia " +
                    "FROM usuario u LEFT JOIN inscripciones i ON i.id_estudiante = u.id_usuario LEFT JOIN curso c ON c.id_curso = i.id_curso ORDER BY u.nombre", conn);
                using var dr = cmd.ExecuteReader();
                var filas = new System.Collections.Generic.List<string>();
                while (dr.Read())
                {
                    string materia = dr["materia"] == DBNull.Value ? "Sin asignar" : dr["materia"].ToString();
                    filas.Add($"ID: {dr["id_usuario"]} | {dr["nombre_docente"]} | Materia: {materia}");
                }
                _gridDocentes.DataSource = null;
                if (_gridDocentes.Columns.Count > 0)
                {
                    foreach (DataGridViewColumn col in _gridDocentes.Columns)
                    {
                        col.HeaderCell.Style.BackColor = Styles.Navy;
                        col.HeaderCell.Style.ForeColor = Color.White;
                        col.HeaderCell.Style.Font = Styles.F("Segoe UI Semibold", 10F);
                    }
                }
                MessageBox.Show(string.Join("\n", filas.ToArray()), "Docentes y Materias", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        void AbrirAgregarEstudiante()
        {
            using var dlg = new FrmAgregarEstudiante();
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                MessageBox.Show("Estudiante agregado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarEstudiantes();
                CargarDocentesEnGrid();
            }
        }

        Panel CrearPie()
        {
            var p = new BufferedPanel { Dock = DockStyle.Bottom, Height = 56, BackColor = Color.White, Padding = new Padding(24, 8, 24, 8) };
            p.Controls.Add(new Label { Text = "Panel de Administración - Seguimiento Educativo", Dock = DockStyle.Fill, AutoSize = false, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Styles.Gris, Font = Styles.F("Segoe UI", 9F),  });
            var btnCerrarSesion = Styles.Boton("Cerrar sesión", Styles.Rojo, Color.White);
            btnCerrarSesion.Dock = DockStyle.Right;
            btnCerrarSesion.Width = 140;
            btnCerrarSesion.Click += (s, e) => { Sesion.IdDocente = 0; Sesion.NombreDocente = ""; Close(); };
            p.Controls.Add(btnCerrarSesion);
            return p;
        }

        static Font F(string fuente, float tamano)
        {
            return Styles.F(fuente, tamano);
        }
    }
}
