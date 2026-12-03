using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using MySqlConnector;

namespace SeguimientoEducativo.Presentacion
{
    /// <summary>
    /// Lista de docentes con su ID, correo y materia asignada.
    /// Solo accesible para administradores. Permite añadir docentes
    /// y asignarles una materia.
    /// </summary>
    public class FrmDocentes : Form
    {
        readonly string _nombreDocente;
        readonly int _idDocente;

        DataGridView _grid;
        ComboBox _cmbMateria;
        Label _lblSeleccion;
        Button _btnAsignar;

        public FrmDocentes(string nombreDocente, int idDocente)
        {
            _nombreDocente = nombreDocente ?? "";
            _idDocente = idDocente;

            Text = "Docentes - Seguimiento Educativo";
            Size = new Size(1120, 760);
            MinimumSize = new Size(940, 620);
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

            CargarDocentes();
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
            ver.DropDownItems.Add("Actualizar docentes", null,
                (s, e) => CargarDocentes());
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

            var btnMaterias = BotonNav("\uE8F1", "Materias", false);
            btnMaterias.Dock = DockStyle.Top;
            btnMaterias.Click += (s, e) => AbrirMaterias();
            p.Controls.Add(btnMaterias);

            var btnDocentes = BotonNav("\uE716", "Docentes", true);
            btnDocentes.Dock = DockStyle.Top;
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
            p.Controls.Add(Styles.EtiquetaFuerte("Docentes",
                19F, Styles.Navy, 28, 16));
            p.Controls.Add(Styles.Etiqueta(
                "Profesores registrados, su ID, correo y materia asignada",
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

            cuerpo.Controls.Add(_grid);        // Fill
            cuerpo.Controls.Add(asignacion);   // Bottom
            cuerpo.Controls.Add(pie);          // Bottom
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
                HeaderText = "Docente",
                FillWeight = 28
            });
            g.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Correo",
                HeaderText = "Correo",
                FillWeight = 32
            });
            g.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Materia",
                HeaderText = "Materia asignada",
                FillWeight = 32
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
                Height = 72,
                BackColor = Styles.Hex("#F8FAFC"),
                Padding = new Padding(18, 14, 18, 14)
            };

            _lblSeleccion = new Label
            {
                Text = "Selecciona un docente para asignarle una materia.",
                Dock = DockStyle.Fill,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Styles.Gris,
                Font = Styles.F("Segoe UI", 9.5F),
                BackColor = Color.Transparent
            };
            p.Controls.Add(_lblSeleccion);

            var acciones = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                AutoSize = true,
                BackColor = Color.Transparent
            };

            _cmbMateria = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Width = 260,
                Font = Styles.F("Segoe UI", 10F),
                Enabled = false
            };
            acciones.Controls.Add(_cmbMateria);

            _btnAsignar = Styles.Boton("Asignar materia",
                Styles.Azul, Color.White);
            _btnAsignar.Width = 150;
            _btnAsignar.Margin = new Padding(8, 0, 0, 0);
            _btnAsignar.Enabled = false;
            _btnAsignar.Click += (s, e) => AsignarMateria();
            acciones.Controls.Add(_btnAsignar);

            p.Controls.Add(acciones);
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
                Text = "Solo el administrador puede gestionar docentes.",
                Dock = DockStyle.Fill,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Styles.Gris,
                Font = Styles.F("Segoe UI", 9.5F),
                BackColor = Color.Transparent
            });

            var btnAgregar = Styles.Boton("Añadir docente",
                Styles.Verde, Color.White);
            btnAgregar.Dock = DockStyle.Right;
            btnAgregar.Width = 160;
            btnAgregar.Click += (s, e) => AbrirAgregarDocente();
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

        // ══════════════════════════════════════════════════════════════
        //  Datos
        // ══════════════════════════════════════════════════════════════
        void CargarDocentes()
        {
            _grid.Rows.Clear();
            try
            {
                using var conn = Conexion.Abrir();
                conn.Open();
                using var cmd = new MySqlCommand(
                    "SELECT u.id_usuario, " +
                    "CONCAT(u.nombre, ' ', u.apellido) AS nombre, " +
                    "u.correo, " +
                    "GROUP_CONCAT(c.nombre SEPARATOR ', ') AS materias " +
                    "FROM usuario u " +
                    "LEFT JOIN curso c ON c.id_docente = u.id_usuario " +
                    "WHERE u.rol = 'docente' " +
                    "GROUP BY u.id_usuario, u.nombre, u.apellido, u.correo " +
                    "ORDER BY u.apellido, u.nombre", conn);
                using var dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    _grid.Rows.Add(
                        dr["id_usuario"].ToString(),
                        dr["nombre"].ToString(),
                        dr["correo"].ToString(),
                        dr.IsDBNull(dr.GetOrdinal("materias"))
                            ? "Sin materia" : dr["materias"].ToString());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo cargar la lista de docentes:\n" + Conexion.MensajeError(ex),
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            ActualizarAsignacion();
        }

        void ActualizarAsignacion()
        {
            bool haySeleccion = _grid.CurrentRow != null;
            _cmbMateria.Enabled = haySeleccion;
            _btnAsignar.Enabled = haySeleccion;

            if (!haySeleccion)
            {
                _lblSeleccion.Text =
                    "Selecciona un docente para asignarle una materia.";
                return;
            }

            _lblSeleccion.Text = "Docente seleccionado: " +
                Texto(_grid.CurrentRow, "Nombre") +
                " · Materia actual: " +
                Texto(_grid.CurrentRow, "Materia");
            CargarMateriasDisponibles();
        }

        void CargarMateriasDisponibles()
        {
            _cmbMateria.Items.Clear();
            try
            {
                using var conn = Conexion.Abrir();
                conn.Open();
                using var cmd = new MySqlCommand(
                    "SELECT id_curso, nombre FROM curso " +
                    "ORDER BY nombre", conn);
                using var dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    _cmbMateria.Items.Add(new ItemMateria(
                        Convert.ToInt32(dr["id_curso"]),
                        dr["nombre"].ToString()));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudieron cargar las materias:\n" + Conexion.MensajeError(ex),
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            if (_cmbMateria.Items.Count > 0)
                _cmbMateria.SelectedIndex = 0;
        }

        void AsignarMateria()
        {
            if (_grid.CurrentRow == null || _cmbMateria.SelectedItem == null)
                return;

            int idUsuario = Convert.ToInt32(
                Texto(_grid.CurrentRow, "Id"));
            var materia = (ItemMateria)_cmbMateria.SelectedItem;

            try
            {
                using var conn = Conexion.Abrir();
                conn.Open();
                using var cmd = new MySqlCommand(
                    "UPDATE curso SET id_docente = @docente " +
                    "WHERE id_curso = @curso", conn);
                cmd.Parameters.AddWithValue("@docente", idUsuario);
                cmd.Parameters.AddWithValue("@curso", materia.Id);
                cmd.ExecuteNonQuery();

                MessageBox.Show(
                    "Materia asignada correctamente.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarDocentes();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo asignar la materia:\n" + Conexion.MensajeError(ex),
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        void AbrirAgregarDocente()
        {
            using var dlg = new FrmAgregarDocente();
            if (dlg.ShowDialog(this) == DialogResult.OK)
                CargarDocentes();
        }

        void AbrirMaterias()
        {
            Hide();
            var frm = new FrmMaterias(_nombreDocente, _idDocente);
            frm.FormClosed += (s, e) => { Show(); Activate(); };
            frm.Show();
        }

        static string Texto(DataGridViewRow row, string columna)
        {
            object v = row.Cells[columna].Value;
            return v == null ? "" : v.ToString();
        }

        sealed class ItemMateria
        {
            public int Id { get; }
            public string Nombre { get; }
            public ItemMateria(int id, string nombre)
            {
                Id = id;
                Nombre = nombre;
            }
            public override string ToString() => Nombre;
        }
    }
}
