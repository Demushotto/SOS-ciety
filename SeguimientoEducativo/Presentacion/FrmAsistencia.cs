using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using MySqlConnector;
using SeguimientoEducativo;

namespace SeguimientoEducativo.Presentacion
{
    /// <summary>
    /// Pantalla "Asistencia": muestra todos los estudiantes del listado
    /// (estudiante de la base de datos) y permite marcar la asistencia
    /// del día actual.
    /// </summary>
    public class FrmAsistencia : Form
    {
        static Color Hex(string c) => ColorTranslator.FromHtml(c);
        static readonly Color Navy = Hex("#0F2A52");
        static readonly Color Fondo = Hex("#F4F6FA");
        static readonly Color Gris = Hex("#4B5563");

        DataGridView _grid;
        ComboBox _cboCurso;
        Button _btnGuardar;

        public FrmAsistencia()
        {
            Text = "Asistencia - Registro del día";
            Size = new Size(620, 460);
            MinimumSize = new Size(520, 400);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 10F);
            BackColor = Fondo;
            MaximizeBox = false;

            var panelTop = new Panel
            { Dock = DockStyle.Top, Height = 48, BackColor = Color.White };
            panelTop.Controls.Add(Etiqueta(
                "Anotar asistencia del día " +
                DateTime.Today.ToString("dd/MM/yyyy"),
                Navy, 11F, new Point(20, 14)));

            _cboCurso = new ComboBox
            {
                Dock = DockStyle.Right, Width = 150,
                FlatStyle = FlatStyle.Flat, BackColor = Fondo,
                Cursor = Cursors.Hand
            };
            panelTop.Controls.Add(_cboCurso);
            Controls.Add(panelTop);

            _grid = new DataGridView
            {
                Dock = DockStyle.Fill, ReadOnly = false,
                RowHeadersVisible = false, AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BorderStyle = BorderStyle.None,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None
            };
            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "IdEstudiante", Visible = false
            });
            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CodigoEstudiante", ReadOnly = true, Width = 95
            });
            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Nombre", ReadOnly = true, Width = 240,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });
            _grid.Columns.Add(new DataGridViewCheckBoxColumn
            {
                Name = "Presente", HeaderText = "Presente",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                Width = 70
            });
            Controls.Add(_grid);

            // Doble-clic en un estudiante: abre su men� de informaci�n.
            _grid.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                DataGridViewRow row = _grid.Rows[e.RowIndex];
                int idEst = Convert.ToInt32(row.Cells["IdEstudiante"].Value);
                string codigo = row.Cells["CodigoEstudiante"].Value?.ToString() ?? "";
                string nombre = row.Cells["Nombre"].Value?.ToString() ?? "";
                new FrmDatosPersonales(nombre, codigo).ShowDialog();
            };

            _btnGuardar = new Button
            {
                Text = "Guardar asistencia", Dock = DockStyle.Bottom,
                Height = 44, FlatStyle = FlatStyle.Flat,
                BackColor = Navy, ForeColor = Color.White,
                Font = new Font("Segoe UI Semibold", 10.5F),
                Cursor = Cursors.Hand
            };
            _btnGuardar.FlatAppearance.BorderSize = 0;
            _btnGuardar.Click += (s, e) => Guardar();
            Controls.Add(_btnGuardar);

            CargarCursos();
            CargarEstudiantes();
        }

        /// <summary>
        /// Carga la lista de estudiantes en la rejilla (todos del listado).
        /// </summary>
        void CargarEstudiantes()
        {
            try
            {
                using (var conn = Conexion.Abrir())
                {
                    conn.Open();
                    using var cmd = new MySqlCommand(
                        "SELECT id_estudiante, codigo_estudiante, " +
                        "CONCAT(nombre, ' ', apellido) AS nombre " +
                        "FROM estudiante ORDER BY nombre",
                        conn);
                    using var dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        _grid.Rows.Add(
                            Convert.ToInt32(dr["id_estudiante"]),
                            dr["codigo_estudiante"].ToString(),
                            dr["nombre"].ToString(),
                            false);
                    }
                }
            }
            catch { /* dejar sin estudiantes si falla la BD */ }
        }

        /// <summary>
        /// Carga los cursos disponibles en el combo (por fecha, el más
        /// reciente seleccionado por defecto).
        /// </summary>
        void CargarCursos()
        {
            try
            {
                using (var conn = Conexion.Abrir())
                {
                    conn.Open();
                    var cursos = new List<KeyValuePair<int, string>>();
                    using var cmd = new MySqlCommand(
                        "SELECT id_curso, CONCAT(nombre, ' - ', fecha) " +
                        "AS texto FROM curso ORDER BY fecha DESC",
                        conn);
                    using var dr = cmd.ExecuteReader();
                    while (dr.Read())
                        cursos.Add(new KeyValuePair<int, string>(
                            Convert.ToInt32(dr["id_curso"]),
                            dr["texto"].ToString()));
                    _cboCurso.DataSource = cursos;
                    _cboCurso.DisplayMember = "Value";
                    _cboCurso.ValueMember = "Key";
                }
            }
            catch { /* sin cursos */ }
        }

        void Guardar()
        {
            int total = 0;
            try
            {
                using (var conn = Conexion.Abrir())
                {
                    conn.Open();
                    foreach (DataGridViewRow row in _grid.Rows)
                    {
                        if (row.IsNewRow) continue;
                        object v = row.Cells["Presente"].Value;
                        if (!(v is bool presente && presente)) continue;
                        int idEst = Convert.ToInt32(
                            row.Cells["IdEstudiante"].Value);
                        using var cmd = new MySqlCommand(
                            "INSERT INTO asistencia (fecha, estado, " +
                            "id_estudiante, id_curso) " +
                            "VALUES (?fecha, 'asistio', ?estudiante, ?curso)",
                            conn);
                        cmd.Parameters.AddWithValue("?fecha", DateTime.Today);
                        cmd.Parameters.AddWithValue("?estudiante", idEst);
                        cmd.Parameters.AddWithValue("?curso",
                            _cboCurso.SelectedValue);
                        cmd.ExecuteNonQuery();
                        total++;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message, Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            MessageBox.Show("Asistencia registrada: " + total +
                " estudiante(s).", Text, MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            Close();
        }

        static Label Etiqueta(string texto, Color color, float tamano,
                              Point loc)
        {
            return new Label
            {
                Text = texto, Font = new Font("Segoe UI", tamano),
                ForeColor = color, AutoSize = true,
                BackColor = Color.Transparent, Location = loc
            };
        }
    }
}

