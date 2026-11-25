using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using MySqlConnector;

namespace SeguimientoEducativo.Presentacion
{
    /// <summary>
    /// Pasar lista del día para un curso. Muestra a todos los
    /// estudiantes y permite marcar presentes con una casilla.
    /// </summary>
    public class FrmAsistencia : Form
    {
        DataGridView _grid;
        ComboBox _cboCurso;
        Label _lblResumen;
        Label _lblSubtitulo;
        bool _cargando;

        public FrmAsistencia()
        {
            Text = "Asistencia - Seguimiento Educativo";
            Size = new Size(1080, 740);
            MinimumSize = new Size(860, 600);
            StartPosition = FormStartPosition.CenterScreen;
            Font = Styles.F("Segoe UI", 10F);
            BackColor = Styles.Fondo;
            AutoScaleMode = AutoScaleMode.Dpi;

            var header = CrearEncabezado();
            var contenido = CrearContenido();
            var barra = CrearBarraEstado();

            Controls.Add(contenido); // Fill
            Controls.Add(barra);     // Bottom
            Controls.Add(header);    // Top

            CargarEstudiantes();
            CargarCursos();
            CargarAsistenciaDelDia();
        }

        // ══════════════════════════════════════════════════════════════
        //  Interfaz
        // ══════════════════════════════════════════════════════════════
        Panel CrearEncabezado()
        {
            var p = new Panel
            {
                Dock = DockStyle.Top,
                Height = 96,
                BackColor = Styles.Navy
            };
            p.Controls.Add(Styles.EtiquetaFuerte("Asistencia",
                20F, Color.White, 28, 18));

            _lblSubtitulo = new Label
            {
                Text = "Registro del día " +
                    DateTime.Today.ToString("dd/MM/yyyy"),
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
            var barra = CrearBarraHerramientas();

            cuerpo.Controls.Add(_grid);  // Fill
            cuerpo.Controls.Add(pie);    // Bottom
            cuerpo.Controls.Add(barra);  // Top
            return contenedor;
        }

        Panel CrearBarraHerramientas()
        {
            var p = new Panel
            {
                Dock = DockStyle.Top,
                Height = 66,
                BackColor = Color.White,
                Padding = new Padding(18, 14, 18, 12)
            };

            p.Controls.Add(new Label
            {
                Text = "Curso:",
                AutoSize = true,
                Font = Styles.F("Segoe UI Semibold", 9.5F),
                ForeColor = Styles.Gris,
                BackColor = Color.Transparent,
                Location = new Point(18, 24)
            });

            _cboCurso = new ComboBox
            {
                Left = 76,
                Top = 18,
                Width = 430,
                Height = 32,
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                Font = Styles.F("Segoe UI", 10F),
                BackColor = Color.White
            };
            _cboCurso.SelectedIndexChanged += (s, e) =>
            {
                if (_cargando) return;
                CargarAsistenciaDelDia();
            };
            p.Controls.Add(_cboCurso);

            var acciones = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                AutoSize = true,
                BackColor = Color.White
            };

            var btnLimpiar = Styles.BotonContorno("Limpiar",
                Styles.Borde, Styles.Gris);
            btnLimpiar.Width = 100;
            btnLimpiar.Margin = new Padding(8, 0, 0, 0);
            btnLimpiar.Click += (s, e) => MarcarTodos(false);
            acciones.Controls.Add(btnLimpiar);

            var btnTodos = Styles.BotonContorno("Marcar todos",
                Styles.Borde, Styles.Azul);
            btnTodos.Width = 130;
            btnTodos.Margin = new Padding(8, 0, 0, 0);
            btnTodos.Click += (s, e) => MarcarTodos(true);
            acciones.Controls.Add(btnTodos);

            p.Controls.Add(acciones);
            return p;
        }

        DataGridView CrearGrid()
        {
            var g = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = false,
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
                ReadOnly = true,
                FillWeight = 18
            });
            g.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Nombre",
                HeaderText = "Nombre completo",
                ReadOnly = true,
                FillWeight = 62
            });
            g.Columns.Add(new DataGridViewCheckBoxColumn
            {
                Name = "Presente",
                HeaderText = "Presente",
                FillWeight = 20,
                TrueValue = true,
                FalseValue = false
            });
            g.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            g.Columns["Presente"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
            g.Columns["Presente"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            foreach (DataGridViewColumn col in g.Columns)
            {
                col.HeaderCell.Style.BackColor = Styles.Navy;
                col.HeaderCell.Style.ForeColor = Color.White;
                col.HeaderCell.Style.SelectionBackColor = Styles.Navy;
                col.HeaderCell.Style.SelectionForeColor = Color.White;
                col.HeaderCell.Style.Font = Styles.F("Segoe UI Semibold", 10F);
                col.HeaderCell.Style.Padding = new Padding(10, 0, 10, 0);
            }

            g.CurrentCellDirtyStateChanged += (s, e) =>
            {
                if (g.IsCurrentCellDirty)
                    g.CommitEdit(DataGridViewDataErrorContexts.Commit);
            };
            g.CellValueChanged += (s, e) =>
            {
                if (e.RowIndex >= 0 &&
                    g.Columns[e.ColumnIndex].Name == "Presente")
                    ActualizarResumen();
            };
            g.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                if (e.ColumnIndex >= 0 &&
                    g.Columns[e.ColumnIndex].Name == "Presente") return;
                AbrirEstudiante(g.Rows[e.RowIndex]);
            };
            return g;
        }

        Panel CrearPie()
        {
            var p = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 74,
                BackColor = Color.White,
                Padding = new Padding(18, 16, 18, 16)
            };

            _lblResumen = new Label
            {
                Text = "Presentes: 0   ·   Ausentes: 0",
                Dock = DockStyle.Fill,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Styles.Gris,
                Font = Styles.F("Segoe UI Semibold", 9.5F),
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

            var btnGuardar = Styles.Boton("Guardar asistencia",
                Styles.Navy, Color.White);
            btnGuardar.Width = 190;
            btnGuardar.Margin = new Padding(8, 0, 0, 0);
            btnGuardar.Click += (s, e) => Guardar();
            acciones.Controls.Add(btnGuardar);

            var btnCerrar = Styles.BotonContorno("Cerrar",
                Styles.Borde, Styles.Gris);
            btnCerrar.Width = 110;
            btnCerrar.Margin = new Padding(8, 0, 0, 0);
            btnCerrar.Click += (s, e) => Close();
            acciones.Controls.Add(btnCerrar);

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
                "Doble clic en un estudiante: abrir su información"));
            return barra;
        }

        // ══════════════════════════════════════════════════════════════
        //  Carga de datos
        // ══════════════════════════════════════════════════════════════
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
                        "FROM estudiante ORDER BY apellido, nombre", conn);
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
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudieron cargar los estudiantes:\n" + ex.Message,
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            ActualizarResumen();
        }

        void CargarCursos()
        {
            var cursos = new List<CursoItem>();
            try
            {
                using (var conn = Conexion.Abrir())
                {
                    conn.Open();
                    using var cmd = new MySqlCommand(
                        "SELECT id_curso, CONCAT(nombre, ' · ', " +
                        "COALESCE(DATE_FORMAT(fecha, '%d/%m/%Y'), 'sin fecha')) " +
                        "AS texto FROM curso ORDER BY fecha DESC", conn);
                    using var dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        cursos.Add(new CursoItem
                        {
                            Id = Convert.ToInt32(dr["id_curso"]),
                            Texto = dr["texto"].ToString()
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudieron cargar los cursos:\n" + ex.Message,
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            _cargando = true;
            _cboCurso.DataSource = cursos;
            _cboCurso.DisplayMember = nameof(CursoItem.Texto);
            _cboCurso.ValueMember = nameof(CursoItem.Id);
            _cargando = false;

            if (cursos.Count == 0)
            {
                MessageBox.Show(
                    "No hay cursos registrados en la base de datos.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        void CargarAsistenciaDelDia()
        {
            if (_grid == null || _cboCurso.SelectedValue == null) return;

            int idCurso;
            try { idCurso = Convert.ToInt32(_cboCurso.SelectedValue); }
            catch { return; }

            var estados = new Dictionary<int, string>();
            try
            {
                using (var conn = Conexion.Abrir())
                {
                    conn.Open();
                    using var cmd = new MySqlCommand(
                        "SELECT id_estudiante, estado FROM asistencia " +
                        "WHERE fecha = @fecha AND id_curso = @curso " +
                        "AND id_actividad IS NULL", conn);
                    cmd.Parameters.AddWithValue("@fecha", DateTime.Today);
                    cmd.Parameters.AddWithValue("@curso", idCurso);
                    using var dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        estados[Convert.ToInt32(dr["id_estudiante"])] =
                            dr["estado"].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo consultar la asistencia del día:\n" +
                    ex.Message, Text, MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

            _grid.EndEdit();
            foreach (DataGridViewRow row in _grid.Rows)
            {
                if (row.IsNewRow) continue;
                int id = Convert.ToInt32(row.Cells["IdEstudiante"].Value);
                bool presente = estados.TryGetValue(id, out string estado) &&
                                estado == "asistio";
                row.Cells["Presente"].Value = presente;
            }
            ActualizarResumen();
        }

        // ══════════════════════════════════════════════════════════════
        //  Acciones
        // ══════════════════════════════════════════════════════════════
        void MarcarTodos(bool presente)
        {
            _grid.EndEdit();
            foreach (DataGridViewRow row in _grid.Rows)
            {
                if (row.IsNewRow) continue;
                row.Cells["Presente"].Value = presente;
            }
            ActualizarResumen();
        }

        void ActualizarResumen()
        {
            int presentes = 0;
            int total = 0;
            if (_grid != null)
            {
                foreach (DataGridViewRow row in _grid.Rows)
                {
                    if (row.IsNewRow) continue;
                    total++;
                    object v = row.Cells["Presente"].Value;
                    if (v is bool b && b) presentes++;
                }
            }
            if (_lblResumen != null)
            {
                _lblResumen.Text = "Presentes: " + presentes +
                    "   ·   Ausentes: " + (total - presentes) +
                    "   ·   Total: " + total;
            }
        }

        void Guardar()
        {
            if (_cboCurso.SelectedValue == null)
            {
                MessageBox.Show("Seleccione un curso para guardar.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idCurso = Convert.ToInt32(_cboCurso.SelectedValue);
            int presentes = 0;
            int ausentes = 0;
            _grid.EndEdit();

            try
            {
                using (var conn = Conexion.Abrir())
                {
                    conn.Open();
                    using var tx = conn.BeginTransaction();

                    using (var del = new MySqlCommand(
                        "DELETE FROM asistencia WHERE fecha = @fecha " +
                        "AND id_curso = @curso AND id_actividad IS NULL",
                        conn, tx))
                    {
                        del.Parameters.AddWithValue("@fecha", DateTime.Today);
                        del.Parameters.AddWithValue("@curso", idCurso);
                        del.ExecuteNonQuery();
                    }

                    foreach (DataGridViewRow row in _grid.Rows)
                    {
                        if (row.IsNewRow) continue;
                        object valor = row.Cells["Presente"].Value;
                        bool presente = valor is bool b && b;
                        int idEstudiante = Convert.ToInt32(
                            row.Cells["IdEstudiante"].Value);

                        using var cmd = new MySqlCommand(
                            "INSERT INTO asistencia " +
                            "(fecha, estado, id_estudiante, id_curso) " +
                            "VALUES (@fecha, @estado, @estudiante, @curso)",
                            conn, tx);
                        cmd.Parameters.AddWithValue("@fecha", DateTime.Today);
                        cmd.Parameters.AddWithValue("@estado",
                            presente ? "asistio" : "no asistio");
                        cmd.Parameters.AddWithValue("@estudiante",
                            idEstudiante);
                        cmd.Parameters.AddWithValue("@curso", idCurso);
                        cmd.ExecuteNonQuery();

                        if (presente) presentes++;
                        else ausentes++;
                    }

                    tx.Commit();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo guardar la asistencia:\n" + ex.Message,
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ActualizarResumen();
            MessageBox.Show(
                "Asistencia guardada correctamente.\n\n" +
                "Presentes: " + presentes + "\n" +
                "Ausentes: " + ausentes,
                Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        void AbrirEstudiante(DataGridViewRow row)
        {
            if (row == null) return;
            string codigo = row.Cells["Codigo"].Value?.ToString() ?? "";
            string nombre = row.Cells["Nombre"].Value?.ToString() ?? "";

            Hide();
            var frm = new FrmPrincipal(nombre, codigo);
            frm.FormClosed += (s, e) => { Show(); Activate(); };
            frm.Show();
        }

        sealed class CursoItem
        {
            public int Id { get; set; }
            public string Texto { get; set; }
        }
    }
}
