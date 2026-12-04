using System;
using System.Drawing;
using System.Windows.Forms;

namespace SeguimientoEducativo.Presentacion
{
                                                                                      
    internal static class SettingsMenu
    {
        public static ContextMenuStrip CreateContextMenu(Action closeAction, string closeText)
        {
            var menu = new ContextMenuStrip
            {
                BackColor = Theme.Card,
                ForeColor = Theme.Text,
                Font = Theme.Font(10F, FontWeight.Bold),
                Renderer = new ModernMenuRenderer(),
                ShowImageMargin = false,
                ShowCheckMargin = false,
                Padding = new Padding(4)
            };
            menu.Opened += (sender, args) =>
            {
                menu.BackColor = Theme.Card;
                menu.ForeColor = Theme.Text;
                foreach (ToolStripItem item in menu.Items)
                {
                    item.BackColor = Theme.Card;
                    item.ForeColor = Theme.Text;
                    item.Font = Theme.Font(10F, FontWeight.Bold);
                }
            };
            menu.Items.Add("Modo claro", null,
                (sender, args) => Theme.SetDarkMode(false));
            menu.Items.Add("Modo oscuro", null,
                (sender, args) => Theme.SetDarkMode(true));
            if (closeAction != null)
            {
                menu.Items.Add(new ToolStripSeparator());
                menu.Items.Add(closeText ?? "Cerrar", null,
                    (sender, args) => closeAction());
            }
            return menu;
        }

        public static MenuStrip Create(
            Action closeAction,
            string closeText,
            Action refreshAction = null,
            string refreshText = null,
            Action extraAction = null,
            string extraText = null,
            Action secondAction = null,
            string secondText = null)
        {
            var menu = new MenuStrip
            {
                BackColor = Theme.Card,
                GripStyle = ToolStripGripStyle.Hidden,
                Padding = new Padding(6, 2, 6, 2),
                ImageScalingSize = new Size(20, 20)
            };
            var gear = new ToolStripMenuItem("\uE713")
            {
                Tag = "settings-icon",
                Alignment = ToolStripItemAlignment.Right,
                Font = Theme.Font(14F, FontWeight.Regular, "Segoe MDL2 Assets"),
                ToolTipText = "Configuración",
                Padding = new Padding(8, 3, 8, 3),
                Margin = new Padding(0)
            };
<<<<<<< HEAD:Aplicacion/Presentacion/SettingsMenu.cs
=======
            var avisos = new ToolStripMenuItem(string.Empty)
            {
                Tag = "notifications-icon",
                AccessibleName = "Notificaciones",
                AccessibleDescription = "Abrir alertas y novedades",
                Alignment = ToolStripItemAlignment.Right,
                Image = BrandingAssets.Campana,
                DisplayStyle = ToolStripItemDisplayStyle.Image,
                ImageScaling = ToolStripItemImageScaling.SizeToFit,
                ToolTipText = "Notificaciones: alertas y novedades",
                Padding = new Padding(8, 3, 8, 3),
                Margin = new Padding(0)
            };
            avisos.Click += (sender, args) =>
            {
                if (Sesion.IdDocente <= 0)
                {
                    MessageBox.Show("Inicia sesión para consultar las notificaciones.",
                        "Notificaciones", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                using var ventana = new FrmNotificaciones(Sesion.IdDocente);
                ventana.ShowDialog(menu.FindForm());
            };
>>>>>>> 88e360e (version final semana 18):Presentacion/SettingsMenu.cs

            if (refreshAction != null)
                gear.DropDownItems.Add(refreshText ?? "Actualizar", null,
                    (sender, args) => refreshAction());
            if (extraAction != null)
                gear.DropDownItems.Add(extraText ?? "Opción", null,
                    (sender, args) => extraAction());
            if (secondAction != null)
                gear.DropDownItems.Add(secondText ?? "Opción", null,
                    (sender, args) => secondAction());

            if (refreshAction != null || extraAction != null || secondAction != null)
                gear.DropDownItems.Add(new ToolStripSeparator());
            gear.DropDownItems.Add("Modo claro", null,
                (sender, args) => Theme.SetDarkMode(false));
            gear.DropDownItems.Add("Modo oscuro", null,
                (sender, args) => Theme.SetDarkMode(true));
            if (closeAction != null)
            {
                gear.DropDownItems.Add(new ToolStripSeparator());
                gear.DropDownItems.Add(closeText ?? "Cerrar", null,
                    (sender, args) => closeAction());
            }

            menu.Items.Add(gear);
            return menu;
        }
    }
}
