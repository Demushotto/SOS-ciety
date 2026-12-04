using System.Drawing;
using System.Windows.Forms;

namespace SeguimientoEducativo.Presentacion
{
                                                                                   
    internal sealed class FrmHorarioMaterias : BentoForm
    {
        public FrmHorarioMaterias()
        {
            Text = "Horario semanal de materias";
            Size = new Size(1100, 650);
            MinimumSize = new Size(900, 540);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Styles.Fondo;
            Font = Styles.F("Segoe UI", 10F);

            var root = new BufferedTableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(22),
                ColumnCount = 1, RowCount = 2, BackColor = Styles.Fondo };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.Controls.Add(new Label { Text = "Horario semanal · distribución de materias",
                Dock = DockStyle.Fill, Font = Styles.F("Segoe UI Semibold", 18F), ForeColor = Styles.Navy,
                TextAlign = ContentAlignment.MiddleLeft }, 0, 0);

            var cardHorario = new BentoCard { Dock = DockStyle.Fill, FillColor = Color.White,
                BorderColor = Theme.Border, BorderRadius = 14F, Padding = new Padding(16) };
            var grid = new BufferedTableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 6,
                RowCount = 5, BackColor = Color.White,
                CellBorderStyle = TableLayoutPanelCellBorderStyle.None,
                Padding = new Padding(1) };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 125));
            for (int c = 0; c < 5; c++) grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            for (int r = 1; r < 5; r++) grid.RowStyles.Add(new RowStyle(SizeType.Percent, 25));
            string[] dias = { "Hora", "Lunes", "Martes", "Miércoles", "Jueves", "Viernes" };
            for (int c = 0; c < dias.Length; c++)
                grid.Controls.Add(Celda(dias[c], true), c, 0);
            string[] horas = { "08:00 – 10:00", "10:15 – 12:15", "13:00 – 15:00", "15:15 – 17:15" };
            for (int r = 0; r < horas.Length; r++)
                grid.Controls.Add(Celda(horas[r], true), 0, r + 1);

                                                                                           
            grid.Controls.Add(Celda("Repostería y\nproducción de alimentos", false), 1, 1);
            grid.Controls.Add(Celda("Música", false), 2, 1);
            grid.Controls.Add(Celda("Apoyo en\nhumanidades", false), 3, 1);
            grid.Controls.Add(Celda("Producción agrícola", false), 4, 1);
            grid.Controls.Add(Celda("Prevención y salud", false), 5, 1);

            grid.Controls.Add(Celda("Música", false), 1, 3);
            grid.Controls.Add(Celda("Apoyo en\nhumanidades", false), 2, 3);
            grid.Controls.Add(Celda("Producción agrícola", false), 3, 3);
            grid.Controls.Add(Celda("Prevención y salud", false), 4, 3);
            grid.Controls.Add(Celda("Repostería y\nproducción de alimentos", false), 5, 3);
            cardHorario.Controls.Add(grid);
            root.Controls.Add(cardHorario, 0, 1);
            Controls.Add(root);
        }

        static Label Celda(string texto, bool encabezado)
        {
            return new Label { Text = texto, Dock = DockStyle.Fill, AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter, Padding = new Padding(6),
                BackColor = encabezado ? ColorTranslator.FromHtml("#F3F4F6") : Color.White,
                ForeColor = encabezado ? Styles.Gris : Styles.Navy,
                Margin = new Padding(4),
                Font = Styles.F(encabezado ? "Segoe UI Semibold" : "Segoe UI", encabezado ? 10F : 11F) };
        }
    }
}
