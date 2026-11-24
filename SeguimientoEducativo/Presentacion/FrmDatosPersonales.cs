using System;
using System.Drawing;
using System.Windows.Forms;
using MySqlConnector;
using SeguimientoEducativo;

namespace SeguimientoEducativo.Presentacion
{
    /// <summary>
    /// Pantalla "Datos personales": muestra los datos del estudiante
    /// que ingresó en el login, consultados en la base de datos
    /// (ficha y datos de contacto).
    /// </summary>
    public class FrmDatosPersonales : Form
    {
        static Color Hex(string c) => ColorTranslator.FromHtml(c);
        static readonly Color Navy = Hex("#0F2A52");
        static readonly Color Fondo = Hex("#F4F6FA");
        static readonly Color Gris = Hex("#4B5563");

        public FrmDatosPersonales(string nombreEstudiante,
                                  string codigoEstudiante)
        {
            Text = "Datos personales - " + nombreEstudiante;
            Size = new Size(440, 470);
            MinimumSize = new Size(380, 420);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 10F);
            BackColor = Fondo;
            MaximizeBox = false;

            string codigo, nombre, apellido, numero, direccion;
            QueryDatos(codigoEstudiante, out codigo, out nombre,
                       out apellido, out numero, out direccion);

            Controls.Add(Etiqueta("Datos personales", Navy, 12F,
                                  true, new Point(20, 16)));

            AddFila(60, "Código estudiante", codigo);
            AddFila(100, "Nombre", nombre);
            AddFila(140, "Apellido", apellido);
            AddFila(180, "Número de contacto", numero);
            AddFila(220, "Dirección", direccion);

            var btnCerrar = new Button
            {
                Text = "Cerrar", Dock = DockStyle.Bottom,
                Height = 42, FlatStyle = FlatStyle.Flat,
                BackColor = Navy, ForeColor = Color.White,
                Font = new Font("Segoe UI Semibold", 10.5F),
                Cursor = Cursors.Hand
            };
            btnCerrar.FlatAppearance.BorderSize = 0;
            btnCerrar.Click += (s, e) => Close();
            Controls.Add(btnCerrar);
        }

        void AddFila(int y, string campo, string valor)
        {
            Controls.Add(Etiqueta(campo, Gris, 10F, new Point(20, y)));
            Controls.Add(Etiqueta(valor, Gris, 10F, new Point(240, y)));
        }

        /// <summary>
        /// Consulta los datos personales del estudiante en la BD.
        /// </summary>
        void QueryDatos(string codigoEstudiante, out string codigo,
                        out string nombre, out string apellido,
                        out string numero, out string direccion)
        {
            codigo = nombre = apellido = numero = direccion = "";
            try
            {
                using (var conn = Conexion.Abrir())
                {
                    conn.Open();
                    using var cmd = new MySqlCommand(
                        "SELECT codigo_estudiante, nombre, apellido, " +
                        "numero_contacto, direccion FROM estudiante " +
                        "WHERE codigo_estudiante = @cod", conn);
                    cmd.Parameters.AddWithValue("@cod", codigoEstudiante);
                    using var dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        codigo = Valor(dr, "codigo_estudiante");
                        nombre = Valor(dr, "nombre");
                        apellido = Valor(dr, "apellido");
                        numero = Valor(dr, "numero_contacto");
                        direccion = Valor(dr, "direccion");
                    }
                }
            }
            catch { /* dejar los campos en blanco si falla la BD */ }
        }

        static string Valor(MySqlDataReader dr, string col)
        {
            int i = dr.GetOrdinal(col);
            return dr.IsDBNull(i) ? "" : dr.GetString(i);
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

        static Label Etiqueta(string texto, Color color, float tamano,
                              bool negrita, Point loc)
        {
            return new Label
            {
                Text = texto,
                Font = new Font("Segoe UI", tamano,
                                negrita ? FontStyle.Bold : FontStyle.Regular),
                ForeColor = color, AutoSize = true,
                BackColor = Color.Transparent, Location = loc
            };
        }
    }
}
