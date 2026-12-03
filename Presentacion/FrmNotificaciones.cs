using System;
using System.Drawing;
using System.Windows.Forms;
using MySqlConnector;
using SeguimientoEducativo.Datos;

namespace SeguimientoEducativo.Presentacion
{
    public sealed class FrmNotificaciones : BentoForm
    {
        readonly int _idUsuario;
        readonly DataGridView _grid;
        readonly Label _estado;

        public FrmNotificaciones(int idUsuario)
        {
            _idUsuario = idUsuario;
            Text = "Notificaciones - Seguimiento Educativo";
            Size = new Size(900, 620);
            MinimumSize = new Size(720, 480);
            StartPosition = FormStartPosition.CenterParent;
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Styles.Fondo;

            var header = new BufferedPanel
            {
                Dock = DockStyle.Top,
                Height = 92,
                BackColor = Styles.Navy,
                Padding = new Padding(24, 14, 24, 8)
            };
            header.Controls.Add(Styles.EtiquetaFuerte(
                "Notificaciones", 19F, Color.White, 0, 8));
            header.Controls.Add(Styles.Etiqueta(
                "Alertas de asistencia, calificaciones y novedades del sistema",
                "Segoe UI", 9.5F, Styles.TextoSuave, 2, 48));

            var contenido = new BufferedPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Styles.Fondo,
                Padding = new Padding(20, 18, 20, 12)
            };
            var card = new BentoCard
            {
                Dock = DockStyle.Fill,
                FillColor = Color.White,
                BorderColor = Styles.Borde,
                BorderThickness = 1F,
                BorderRadius = 14F,
                Padding = new Padding(12),
                Margin = Padding.Empty
            };
            _grid = CrearGrid();
            _estado = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 32,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Styles.GrisSuave,
                Font = Styles.F("Segoe UI", 9F),
                Text = "Las alertas activas se actualizan al abrir esta ventana."
            };
            card.Controls.Add(_grid);
            card.Controls.Add(_estado);
            contenido.Controls.Add(card);

            var pie = new BufferedPanel
            {
                Dock = DockStyle.Bottom,
                Height = 64,
                BackColor = Color.White,
                Padding = new Padding(20, 10, 20, 10)
            };
            var actualizar = Styles.BotonContorno(
                "Actualizar", Styles.Borde, Styles.Navy);
            actualizar.Dock = DockStyle.Right;
            actualizar.Width = 130;
            actualizar.Margin = new Padding(8, 0, 0, 0);
            actualizar.Click += (s, e) => Cargar();
            var marcar = Styles.Boton("Marcar como leído", Styles.Azul, Color.White);
            marcar.Dock = DockStyle.Right;
            marcar.Width = 165;
            marcar.Margin = new Padding(8, 0, 0, 0);
            marcar.Click += (s, e) => MarcarLeida();
            pie.Controls.Add(actualizar);
            pie.Controls.Add(marcar);

            Controls.Add(contenido);
            Controls.Add(pie);
            Controls.Add(header);
            _grid.CellDoubleClick += (s, e) => MarcarLeida();
            Shown += (s, e) => Cargar();
        }

        static DataGridView CrearGrid()
        {
            var grid = new DataGridView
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
                ColumnHeadersHeight = 40,
                RowTemplate = { Height = 48 },
                GridColor = Styles.Hex("#EEF1F6"),
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                Font = Styles.F("Segoe UI", 9.5F)
            };
            grid.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.ForeColor = Styles.Texto;
            grid.DefaultCellStyle.SelectionBackColor = Styles.Hex("#EAF0FF");
            grid.DefaultCellStyle.SelectionForeColor = Styles.Navy;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Styles.Hex("#FAFBFD");
            grid.ColumnHeadersDefaultCellStyle.BackColor = Styles.Navy;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Styles.Navy;
            grid.ColumnHeadersDefaultCellStyle.Font = Styles.F("Segoe UI Semibold", 9.5F);
            grid.Columns.Add(new DataGridViewTextBoxColumn
                { Name = "Fecha", HeaderText = "Fecha", FillWeight = 15 });
            grid.Columns.Add(new DataGridViewTextBoxColumn
                { Name = "Tipo", HeaderText = "Tipo", FillWeight = 14 });
            grid.Columns.Add(new DataGridViewTextBoxColumn
                { Name = "Titulo", HeaderText = "Aviso", FillWeight = 22 });
            grid.Columns.Add(new DataGridViewTextBoxColumn
                { Name = "Mensaje", HeaderText = "Detalle", FillWeight = 40 });
            grid.Columns.Add(new DataGridViewTextBoxColumn
                { Name = "Estado", HeaderText = "Estado", FillWeight = 9 });
            return grid;
        }

        void Cargar()
        {
            _grid.Rows.Clear();
            try
            {
                var avisos = ServicioNotificaciones.Listar(_idUsuario);
                foreach (var aviso in avisos)
                {
                    int fila = _grid.Rows.Add(
                        aviso.Fecha.ToString("dd/MM/yyyy HH:mm"),
                        aviso.Tipo,
                        aviso.Titulo,
                        aviso.Mensaje,
                        aviso.EsAlertaActiva ? "Activa" : aviso.Leida ? "Leída" : "Nueva");
                    _grid.Rows[fila].Tag = aviso;
                    if (aviso.Tipo == "Asistencia" || aviso.Tipo == "Rendimiento")
                        _grid.Rows[fila].Cells["Estado"].Style.ForeColor = Styles.Rojo;
                    else if (!aviso.Leida)
                        _grid.Rows[fila].Cells["Estado"].Style.ForeColor = Styles.Azul;
                }
                _estado.Text = avisos.Count == 0
                    ? "No hay alertas activas ni novedades nuevas."
                    : avisos.Count + " aviso(s); las alertas activas siguen visibles mientras se cumpla el criterio.";
            }
            catch (MySqlException ex) when (ex.Number == 1146)
            {
                MessageBox.Show(
                    "Falta crear el buzón de notificaciones. Ejecuta " +
                    "Documentacion\\13_MIGRACION_NOTIFICACIONES.sql en Laragon/HeidiSQL.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _estado.Text = "La tabla de notificaciones aún no está instalada.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudieron cargar las notificaciones:\n" +
                    Conexion.MensajeError(ex), Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        void MarcarLeida()
        {
            if (_grid.CurrentRow?.Tag is not NotificacionItem aviso ||
                aviso.Id <= 0 || aviso.Leida || aviso.EsAlertaActiva)
                return;
            try
            {
                ServicioNotificaciones.MarcarLeida(aviso.Id, _idUsuario);
                Cargar();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo actualizar el aviso:\n" + ex.Message,
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
