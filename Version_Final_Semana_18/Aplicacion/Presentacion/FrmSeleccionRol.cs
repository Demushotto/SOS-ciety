using System;
using System.Drawing;
using System.Windows.Forms;

namespace SeguimientoEducativo.Presentacion
{
                 
                                                                       
                                                                         
                                                                     
                  
    public class FrmSeleccionRol : BentoForm
    {
        public bool EsAdmin { get; private set; }

        public FrmSeleccionRol()
        {
            Text = "Seleccionar rol - Seguimiento Educativo";
            Size = new Size(820, 540);
            MinimumSize = new Size(720, 480);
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

        Panel CrearEncabezado()
        {
            var p = new BufferedPanel
            {
                Dock = DockStyle.Top,
                Height = 108,
                BackColor = Styles.Navy
            };
            p.Controls.Add(Styles.EtiquetaFuerte("Seguimiento Educativo",
                21F, Color.White, 32, 20));
            p.Controls.Add(Styles.Etiqueta(
                "Selecciona cómo quieres ingresar al sistema",
                "Segoe UI", 10F, Styles.TextoSuave, 34, 62));
            return p;
        }

        Panel CrearContenido()
        {
            var contenedor = new BufferedPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Styles.Fondo,
                Padding = new Padding(36, 24, 36, 24)
            };

            var rejilla = new BufferedTableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Styles.Fondo,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            rejilla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            rejilla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            rejilla.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            rejilla.Controls.Add(CrearTarjetaRol(
                "\uE77B", "Docente",
                "Acceso a la lista de estudiantes,\n" +
                "asistencia y módulos de cada\n" +
                "estudiante.",
                Styles.Azul, false), 0, 0);

            rejilla.Controls.Add(CrearTarjetaRol(
                "\uE7AD", "Administrador",
                "Acceso completo: docentes,\n" +
                "materias, estudiantes y todos\n" +
                "los módulos del docente.",
                Styles.Rojo, true), 1, 0);

            contenedor.Controls.Add(rejilla);
            return contenedor;
        }

        Panel CrearTarjetaRol(string icono, string titulo, string detalle,
                              Color acento, bool esAdmin)
        {
            var tarjeta = new BentoCard
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(12),
                Padding = new Padding(20),
                FillColor = Color.White,
                BorderColor = Styles.Borde,
                BorderThickness = 1F,
                BorderRadius = 14F,
                Cursor = Cursors.Hand
            };
            tarjeta.Controls.Add(Styles.Etiqueta(icono, Styles.Iconos,
                32F, Styles.Navy, 28, 34));
            tarjeta.Controls.Add(Styles.EtiquetaFuerte(titulo, 17F,
                Styles.Navy, 28, 100));
            tarjeta.Controls.Add(Styles.Etiqueta(detalle, "Segoe UI",
                10F, Styles.Gris, 28, 140));

            var btnAbrir = new RoundedButton
            {
                Text = esAdmin
                    ? "Ingresar como administrador"
                    : "Ingresar como docente",
                Dock = DockStyle.Bottom,
                Height = 46,
                FlatStyle = FlatStyle.Flat,
                BackColor = acento,
                ForeColor = Color.White,
                Font = Styles.F("Segoe UI Semibold", 10.5F),
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false,
                Margin = new Padding(28, 0, 28, 20)
            };
            btnAbrir.FlatAppearance.BorderSize = 0;
            tarjeta.Controls.Add(btnAbrir);

            void Elegir(object s, EventArgs e)
            {
                EsAdmin = esAdmin;
                DialogResult = DialogResult.OK;
                Close();
            }

            btnAbrir.Click += Elegir;
            tarjeta.Click += Elegir;
            foreach (Control c in tarjeta.Controls)
                if (c != btnAbrir) c.Click += Elegir;
            return tarjeta;
        }
    }
}
