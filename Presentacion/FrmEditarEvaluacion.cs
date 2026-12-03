using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using SeguimientoEducativo.Datos;

namespace SeguimientoEducativo.Presentacion
{
    /// <summary>
    /// Ventana para agregar o editar una evaluación (nota) de un
    /// estudiante. No guarda en la base: devuelve el resultado en
    /// <see cref="Resultado"/> y quien la abre decide qué hacer.
    /// </summary>
    public class FrmEditarEvaluacion : BentoForm
    {
        readonly EvaluacionItem _original;

        ComboBox _cmbCurso;
        TextBox _txtTipo, _txtObservacion;
        NumericUpDown _nudPuntaje, _nudMaximo;
        DateTimePicker _dtpFecha;

        /// <summary>Datos capturados. Solo es válido si DialogResult = OK.</summary>
        public EvaluacionItem Resultado { get; private set; }

        public FrmEditarEvaluacion(List<CursoResumen> cursos,
                                   EvaluacionItem existente)
        {
            _original = existente;

            Text = existente == null ? "Agregar evaluación" : "Editar evaluación";
            Size = new Size(520, 520);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Font = Styles.F("Segoe UI", 10F);
            BackColor = Styles.Fondo;
            AutoScaleMode = AutoScaleMode.Dpi;

            // Si la evaluación pertenece a un curso que ya no aparece en
            // la lista de inscripciones, se agrega para no perderla.
            var lista = new List<CursoResumen>(cursos ?? new List<CursoResumen>());
            if (existente != null &&
                !lista.Exists(c => c.Id == existente.IdCurso))
            {
                lista.Add(new CursoResumen
                {
                    Id = existente.IdCurso,
                    Nombre = existente.Curso
                });
            }

            var panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                Padding = new Padding(24, 20, 24, 8),
                BackColor = Styles.Fondo
            };
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            _cmbCurso = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Dock = DockStyle.Fill,
                DisplayMember = "Nombre",
                ValueMember = "Id",
                DataSource = lista
            };
            _txtTipo = new TextBox { Dock = DockStyle.Fill, MaxLength = 100 };
            _nudPuntaje = new NumericUpDown
            {
                Dock = DockStyle.Left,
                Width = 120,
                DecimalPlaces = 2,
                Minimum = 0,
                Maximum = 100000
            };
            _nudMaximo = new NumericUpDown
            {
                Dock = DockStyle.Left,
                Width = 120,
                DecimalPlaces = 2,
                Minimum = 0.01M,
                Maximum = 100000,
                Value = 100
            };
            _dtpFecha = new DateTimePicker
            {
                Dock = DockStyle.Left,
                Width = 160,
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today
            };
            _txtObservacion = new TextBox
            {
                Dock = DockStyle.Fill,
                Multiline = true,
                ScrollBars = ScrollBars.Vertical
            };

            AgregarFila(panel, "Curso", _cmbCurso, 40);
            AgregarFila(panel, "Evaluación", _txtTipo, 40);
            AgregarFila(panel, "Puntaje obtenido", _nudPuntaje, 40);
            AgregarFila(panel, "Puntaje máximo", _nudMaximo, 40);
            AgregarFila(panel, "Fecha", _dtpFecha, 40);
            AgregarFila(panel, "Observación", _txtObservacion, 110);

            var pie = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 64,
                BackColor = Color.White,
                Padding = new Padding(24, 12, 24, 12)
            };
            var guardar = Styles.Boton("Guardar", Styles.Azul, Color.White);
            guardar.Dock = DockStyle.Right;
            guardar.Width = 130;
            guardar.Click += Guardar;
            var cancelar = Styles.BotonContorno("Cancelar", Styles.Borde,
                Styles.Navy);
            cancelar.Dock = DockStyle.Right;
            cancelar.Width = 120;
            cancelar.Click += (s, e) => DialogResult = DialogResult.Cancel;
            pie.Controls.Add(cancelar);
            pie.Controls.Add(guardar);

            Controls.Add(panel);
            Controls.Add(pie);
            AcceptButton = guardar;
            CancelButton = cancelar;

            if (existente != null)
            {
                _cmbCurso.SelectedValue = existente.IdCurso;
                _txtTipo.Text = existente.Tipo;
                _nudMaximo.Value = Limitar(existente.Maximo, _nudMaximo);
                _nudPuntaje.Value = Limitar(existente.Puntaje, _nudPuntaje);
                _dtpFecha.Value = existente.Fecha;
                _txtObservacion.Text = existente.Observacion;
            }
        }

        static void AgregarFila(TableLayoutPanel panel, string titulo,
                                Control control, int alto)
        {
            int fila = panel.RowCount++;
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, alto));
            panel.Controls.Add(new Label
            {
                Text = titulo,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Styles.Gris
            }, 0, fila);
            control.Margin = new Padding(3, 5, 3, 5);
            panel.Controls.Add(control, 1, fila);
        }

        static decimal Limitar(decimal valor, NumericUpDown nud)
        {
            if (valor < nud.Minimum) return nud.Minimum;
            if (valor > nud.Maximum) return nud.Maximum;
            return valor;
        }

        void Guardar(object sender, EventArgs e)
        {
            if (_cmbCurso.SelectedValue == null)
            {
                Aviso("Elige un curso.");
                return;
            }
            if (string.IsNullOrWhiteSpace(_txtTipo.Text))
            {
                Aviso("Escribe el tipo de evaluación (por ejemplo: Examen).");
                _txtTipo.Focus();
                return;
            }
            if (_nudPuntaje.Value > _nudMaximo.Value)
            {
                Aviso("El puntaje obtenido no puede ser mayor que el máximo.");
                _nudPuntaje.Focus();
                return;
            }

            Resultado = new EvaluacionItem
            {
                Id = _original != null ? _original.Id : 0,
                IdUsuario = _original != null ? _original.IdUsuario : 0,
                IdCurso = Convert.ToInt32(_cmbCurso.SelectedValue),
                Curso = _cmbCurso.Text,
                Tipo = _txtTipo.Text.Trim(),
                Puntaje = _nudPuntaje.Value,
                Maximo = _nudMaximo.Value,
                Fecha = _dtpFecha.Value.Date,
                Observacion = _txtObservacion.Text.Trim()
            };
            DialogResult = DialogResult.OK;
        }

        void Aviso(string texto)
        {
            MessageBox.Show(texto, Text, MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}
