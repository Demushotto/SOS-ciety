using System;
using System.Windows.Forms;

namespace SeguimientoEducativo.Presentacion
{
    /// <summary>
    /// Base para formularios construidos por código. Aplica el tema cuando
    /// todos los controles ya fueron creados, sin depender del Designer.
    /// </summary>
    public class BentoForm : Form
    {
        public BentoForm()
        {
            DoubleBuffered = true;
            AutoScaleMode = AutoScaleMode.Dpi;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            ApplyBentoStyle();
        }

        protected void ApplyBentoStyle()
        {
            Theme.Apply(this);
        }
    }
}
