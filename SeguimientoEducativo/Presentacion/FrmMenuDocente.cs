using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using MySqlConnector;
using SeguimientoEducativo;

namespace SeguimientoEducativo.Presentacion
{
    /// <summary>
    /// Menú principal del docente después de iniciar sesión.
    /// Ofrece opciones: "Lista" (ver listado de estudiantes),
    /// "Admin" (acceso completo para administrar el sistema) e
    /// "Info de estudiante" (ingresar con nombre y código).
    /// El menú Admin hereda todas las capacidades del docente.
    /// </summary>
    public class FrmMenuDocente : Form
    {
        static Color Hex(string c) => ColorTranslator.FromHtml(c);
        static readonly Color Navy   = Hex("#0F2A52");
        static readonly Color Fondo  = Hex("#F4F6FA");
        static readonly Color Gris   = Hex("#4B5563");
        static readonly Color Azul   = Hex("#1D4ED8");
        static readonly Color Rojo   = Hex("#D62F2F");
        static readonly Color Amarillo = Hex("#F5B800");
        const string Iconos = "Segoe MDL2 Assets";

        readonly string _nombreDocente;
        readonly int    _idDocente;

        public FrmMenuDocente(string nombreDocente, int idDocente)
        {
            _nombreDocente = nombreDocente;
            _idDocente     = idDocente;

            Text = "Menú Docente - Seguimiento Educativo";
            Size = new Size(820, 520);
            MinimumSize = new Size(720, 460);
            StartPosition = FormStartPosition.CenterScreen;
            Font = F("Segoe UI", 10F);
            BackColor = Fondo;

            // ── Encabezado ──
            var header = new Panel
            {
                Dock = DockStyle.Top, Height = 100, BackColor = Navy
            };
            header.Controls.Add(Etiqueta("Seguimiento Educativo",
                "Segoe UI Semibold", 20F, Color.White, 32, 16));

            string hoy = DateTime.Now.ToString(
                "dddd, d 'de' MMMM 'de' yyyy",
                new CultureInfo("es-BO"));
            header.Controls.Add(Etiqueta("Bienvenido/a, " + _nombreDocente +
                "  ·  " + hoy,
                "Segoe UI", 10F, Hex("#B8C4DA"), 32, 56));

            // Una cuadrícula raíz evita que el encabezado se superponga
            // sobre las tarjetas cuando WinForms aplica Dock.
            var raiz = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = Fondo,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            raiz.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
            raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));

            // ── Área central con las dos tarjetas ──
            var contenedor = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1,
                Padding = new Padding(40, 24, 40, 24), BackColor = Fondo,
                Margin = new Padding(0)
            };
            contenedor.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F));
            contenedor.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F));
            contenedor.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            // Tarjeta 1 – Lista de estudiantes
            contenedor.Controls.Add(
                CrearTarjeta("\uE716",             // icono lista
                    "Lista",
                    "Pasar lista y ver el registro de\n" +
                    "todos los estudiantes. Haz doble\n" +
                    "clic en uno para ver su información.",
                    Azul,
                    (s, e) => AbrirLista()),
                0, 0);

// Tarjeta 2 – Admin (hereda todo de docente)
            contenedor.Controls.Add(
                CrearTarjeta("\uE7AD",             // icono admin / llave
                    "Admin",
                    "Acceso completo al sistema:\n" +
                    "- Ver docentes y sus materias.\n" +
                    "- Crear nuevas materias.\n" +
                    "- Añadir nuevos estudiantes.\n" +
                    "- Ver y gestionar todo el sistema.",
                    Rojo,
                    (s, e) => AbrirAdmin()),
                1, 0);

// Tarjeta 3 – Info de estudiante
            contenedor.Controls.Add(
                CrearTarjeta("\uE72E",             // icono candado / acceso
                    "Info de estudiante",
                    "Ingresar con el nombre y el ID\n" +
                    "del estudiante para abrir su\n" +
                    "menú de información personal.",
                    Rojo,
                    (s, e) => AbrirLoginEstudiante()),
                2, 0);

            // ── Barra inferior ──
            var barra = new StatusStrip { BackColor = Hex("#EEF1F6") };
            barra.Items.Add(new ToolStripStatusLabel("●")
                { ForeColor = Hex("#15803D") });
            barra.Items.Add(new ToolStripStatusLabel("Conectado a MySQL"));
            barra.Items.Add(new ToolStripStatusLabel { Spring = true });
            barra.Items.Add(new ToolStripStatusLabel(
                "Docente: " + _nombreDocente));

            raiz.Controls.Add(header, 0, 0);
            raiz.Controls.Add(contenedor, 0, 1);
            raiz.Controls.Add(barra, 0, 2);
            Controls.Add(raiz);
        }

        // ══════════════════════════════════════════════════════════════
        //  Tarjeta genérica
        // ══════════════════════════════════════════════════════════════
        Panel CrearTarjeta(string icono, string titulo, string detalle,
                           Color acento, EventHandler onClick)
        {
            var tarjeta = new Panel
            {
                Dock = DockStyle.Fill, Margin = new Padding(12),
                Padding = new Padding(1), BackColor = Hex("#E1E6EE"),
                Cursor = Cursors.Hand
            };
            var cuerpo = new Panel
            {
                Dock = DockStyle.Fill, BackColor = Color.White
            };
            tarjeta.Controls.Add(cuerpo);

            cuerpo.Controls.Add(new Panel
            {
                Dock = DockStyle.Top, Height = 5, BackColor = acento
            });
            cuerpo.Controls.Add(Etiqueta(icono, Iconos, 36F, Navy, 28, 36));
            cuerpo.Controls.Add(Etiqueta(titulo, "Segoe UI Semibold",
                16F, Hex("#111827"), 28, 100));
            cuerpo.Controls.Add(Etiqueta(detalle, "Segoe UI",
                10F, Gris, 28, 138));

            var lblAbrir = new Label
            {
                Text = "Abrir  →", Dock = DockStyle.Bottom, Height = 50,
                Font = F("Segoe UI Semibold", 11F),
                ForeColor = acento, Padding = new Padding(28, 0, 0, 16),
                TextAlign = ContentAlignment.MiddleLeft,
                Cursor = Cursors.Hand
            };
            cuerpo.Controls.Add(lblAbrir);

            // Clic en cualquier parte abre la acción
            tarjeta.Click += onClick;
            cuerpo.Click  += onClick;
            foreach (Control c in cuerpo.Controls) c.Click += onClick;
            return tarjeta;
        }

        // ══════════════════════════════════════════════════════════════
        //  Acción: Lista de estudiantes (ventana nueva)
        // ══════════════════════════════════════════════════════════════
        void AbrirLista()
        {
            AbrirVentana(new FrmListaEstudiantes(_nombreDocente, _idDocente));
        }

        // ══════════════════════════════════════════════════════════════
        //  Acción: Login del estudiante (ventana nueva)
        // ══════════════════════════════════════════════════════════════
        void AbrirLoginEstudiante()
        {
            AbrirVentana(new FrmLoginEstudiante());
        }

        // ═══════════════════════════════════════════════════════════════
        //  Acción: Menú Admin (hereda todo de docente + más permisos)
        // ═══════════════════════════════════════════════════════════════
        void AbrirAdmin()
        {
            AbrirVentana(new FrmAdmin(_nombreDocente, _idDocente));
        }

        /// <summary>
        /// Abre una ventana independiente y vuelve a mostrar el menú
        /// del docente cuando esa ventana se cierra.
        /// </summary>
        void AbrirVentana(Form ventana)
        {
            Hide();
            ventana.FormClosed += (s, e) =>
            {
                Show();
                Activate();
            };
            ventana.Show();
        }

        // ── Utilidades ──
        static Font F(string fuente, float tamano)
        {
            try { return new Font(fuente, tamano); }
            catch { return new Font("Segoe UI", tamano); }
        }

        static Label Etiqueta(string texto, string fuente, float tamano,
                               Color color, int x, int y)
        {
            return new Label
            {
                Text = texto, Font = F(fuente, tamano),
                ForeColor = color, AutoSize = true,
                BackColor = Color.Transparent,
                Location = new Point(x, y)
            };
        }
    }
}
