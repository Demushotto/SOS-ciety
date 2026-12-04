using System;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using MySqlConnector;

namespace SeguimientoEducativo.Presentacion
{
                 
                                                                     
                                                                    
                  
    public class FrmLoginEstudiante : Form
    {
        TextBox _txtNombre;
        TextBox _txtCodigo;
        Button _btnIngresar;

        public FrmLoginEstudiante()
        {
            Text = "Acceso del estudiante - Seguimiento Educativo";
            Size = new Size(560, 520);
            MinimumSize = new Size(480, 480);
            StartPosition = FormStartPosition.CenterScreen;
            Font = Styles.F("Segoe UI", 10F);
            BackColor = Styles.Fondo;
            MaximizeBox = false;
            AutoScaleMode = AutoScaleMode.Dpi;

            var header = CrearEncabezado();
            var contenido = CrearContenido();

            Controls.Add(contenido);        
            Controls.Add(header);          
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            _txtNombre.Focus();
        }

                                                                         
                    
                                                                         
        Panel CrearEncabezado()
        {
            var p = new Panel { Dock = DockStyle.Top, Height = 104,
                                BackColor = Styles.Navy };
            p.Controls.Add(Styles.EtiquetaFuerte("Acceso del estudiante",
                19F, Color.White, 28, 18));
            p.Controls.Add(Styles.Etiqueta(
                "Ingresa tu nombre y código para consultar tu información",
                "Segoe UI", 9.5F, Styles.TextoSuave, 30, 56));

            var icono = new Label
            {
                Text = "\uE72E",
                Font = Styles.F(Styles.Iconos, 26F),
                ForeColor = Styles.TextoSuave,
                Dock = DockStyle.Right,
                Width = 96,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };
            p.Controls.Add(icono);
            return p;
        }

        Panel CrearContenido()
        {
            var contenedor = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Styles.Fondo,
                Padding = new Padding(28, 24, 28, 24)
            };

            var borde = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Styles.Borde,
                Padding = new Padding(1)
            };
            var cuerpo = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(28, 22, 28, 22)
            };
            borde.Controls.Add(cuerpo);
            contenedor.Controls.Add(borde);

            var acciones = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 96,
                BackColor = Color.White
            };

            var btnVolver = new Button
            {
                Text = "← Volver al menú",
                Dock = DockStyle.Top,
                Height = 36,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = Styles.Gris,
                Font = Styles.F("Segoe UI", 9.5F),
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            btnVolver.FlatAppearance.BorderSize = 0;
            btnVolver.Click += (s, e) => Close();
            acciones.Controls.Add(btnVolver);

            acciones.Controls.Add(new Panel
            {
                Dock = DockStyle.Top,
                Height = 10,
                BackColor = Color.White
            });

            _btnIngresar = Styles.Boton("Ingresar", Styles.Azul, Color.White);
            _btnIngresar.Dock = DockStyle.Top;
            _btnIngresar.Height = 46;
            _btnIngresar.Click += (s, e) => Ingresar();
            acciones.Controls.Add(_btnIngresar);

            var campos = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 5,
                BackColor = Color.White,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            campos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            campos.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            campos.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            campos.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            campos.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            campos.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            campos.Controls.Add(new Label
            {
                Text = "Nombre completo",
                AutoSize = true,
                Font = Styles.F("Segoe UI Semibold", 9.5F),
                ForeColor = Styles.Gris,
                Margin = new Padding(0, 0, 0, 4),
                BackColor = Color.Transparent
            }, 0, 0);

            _txtNombre = new TextBox
            {
                Dock = DockStyle.Fill,
                Font = Styles.F("Segoe UI", 11F),
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(0, 0, 0, 8)
            };
            campos.Controls.Add(_txtNombre, 0, 1);

            campos.Controls.Add(new Label
            {
                Text = "ID / Código del estudiante",
                AutoSize = true,
                Font = Styles.F("Segoe UI Semibold", 9.5F),
                ForeColor = Styles.Gris,
                Margin = new Padding(0, 12, 0, 4),
                BackColor = Color.Transparent
            }, 0, 2);

            _txtCodigo = new TextBox
            {
                Dock = DockStyle.Fill,
                Font = Styles.F("Segoe UI", 11F),
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(0, 0, 0, 8),
                PlaceholderText = "Ej. SOS-00001"
            };
            campos.Controls.Add(_txtCodigo, 0, 3);

            campos.Controls.Add(new Label
            {
                Text = "Si no recuerdas tu código, consúltalo con tu educador.",
                Dock = DockStyle.Fill,
                AutoSize = false,
                Font = Styles.F("Segoe UI", 9F),
                ForeColor = Styles.GrisSuave,
                TextAlign = ContentAlignment.TopLeft,
                Margin = new Padding(0, 8, 0, 0),
                BackColor = Color.Transparent
            }, 0, 4);

            cuerpo.Controls.Add(campos);           
            cuerpo.Controls.Add(acciones);           

            AcceptButton = _btnIngresar;
            return contenedor;
        }

                                                                         
                      
                                                                         
        void Ingresar()
        {
            string nombre = Normalizar(_txtNombre.Text);
            string codigo = (_txtCodigo.Text ?? "").Trim();

            if (nombre.Length == 0)
            {
                MessageBox.Show("Ingrese el nombre completo del estudiante.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _txtNombre.Focus();
                return;
            }
            if (codigo.Length == 0)
            {
                MessageBox.Show("Ingrese el ID o código del estudiante.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _txtCodigo.Focus();
                return;
            }

            string nombreCompleto, codigoDb;
            try
            {
                using (var conn = Conexion.Abrir())
                {
                    conn.Open();
                    using var cmd = new MySqlCommand(
                        "SELECT codigo_estudiante, " +
                        "CONCAT(nombre, ' ', apellido) AS nombre_completo " +
                        "FROM estudiante " +
                        "WHERE codigo_estudiante = @codigo " +
                        "AND TRIM(CONCAT(nombre, ' ', apellido)) = @nombre " +
                        "LIMIT 1", conn);
                    cmd.Parameters.AddWithValue("@codigo", codigo);
                    cmd.Parameters.AddWithValue("@nombre", nombre);

                    using var dr = cmd.ExecuteReader();
                    if (!dr.Read())
                    {
                        MessageBox.Show(
                            "El nombre y el código no coinciden con ningún " +
                            "estudiante registrado.\n\n" +
                            "Verifica los datos e inténtalo nuevamente.",
                            Text, MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                        _txtNombre.Focus();
                        _txtNombre.SelectAll();
                        return;
                    }

                    nombreCompleto = dr["nombre_completo"].ToString();
                    codigoDb = dr["codigo_estudiante"].ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo conectar con la base de datos:\n" + ex.Message,
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            AbrirMenuEstudiante(nombreCompleto, codigoDb);
        }

        void AbrirMenuEstudiante(string nombre, string codigo)
        {
            Hide();
            var frm = new FrmPrincipal(nombre, codigo);
            frm.FormClosed += (s, e) => Close();
            frm.Show();
        }

        static string Normalizar(string texto)
        {
            return Regex.Replace((texto ?? "").Trim(), @"\s+", " ");
        }
    }
}
