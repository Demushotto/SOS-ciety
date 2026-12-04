using System;
using System.Windows.Forms;

namespace SeguimientoEducativo.Presentacion
{
                 
                                                                           
                                                                         
                  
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
