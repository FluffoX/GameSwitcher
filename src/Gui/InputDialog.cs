using System.Drawing;
using System.Windows.Forms;
using static GameSwitcher.Strings;

namespace GameSwitcher.Gui
{
    // Asks for one line of text (the name of a scene); null when cancelled or left empty
    static class InputDialog
    {
        public static string Ask(MainForm owner, string title, string prompt, string value)
        {
            using (var dlg = new Form
            {
                Text = title, Font = owner.Font, StartPosition = FormStartPosition.CenterParent, Icon = owner.Icon,
                FormBorderStyle = FormBorderStyle.FixedDialog, MinimizeBox = false, MaximizeBox = false, ShowInTaskbar = false,
                AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Padding = new Padding(8)
            })
            {
                var layout = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, AutoSize = true, WrapContents = false, Dock = DockStyle.Fill };
                var label = new Label { Text = prompt, AutoSize = true, Margin = new Padding(3, 3, 3, 0) };
                var text = new TextBox { Text = value ?? "", Width = owner.LogicalToDeviceUnits(320), Margin = new Padding(3, 4, 3, 8) };
                var buttons = new FlowLayoutPanel { FlowDirection = FlowDirection.RightToLeft, AutoSize = true, Margin = Padding.Empty, Width = text.Width + 6 };
                var cancel = new Button { Text = T("btn.cancel"), AutoSize = true, DialogResult = DialogResult.Cancel, MinimumSize = new Size(owner.LogicalToDeviceUnits(80), 0) };
                var ok = new Button { Text = "OK", AutoSize = true, DialogResult = DialogResult.OK, MinimumSize = new Size(owner.LogicalToDeviceUnits(80), 0) };
                buttons.Controls.AddRange(new Control[] { cancel, ok });
                layout.Controls.AddRange(new Control[] { label, text, buttons });
                dlg.Controls.Add(layout);
                dlg.AcceptButton = ok; dlg.CancelButton = cancel;
                dlg.Shown += (s, e) => { Theme.Apply(dlg, Theme.IsDark(owner.ThemeSetting), new ContextMenuStrip[0]); text.SelectAll(); text.Focus(); };

                if (dlg.ShowDialog(owner) != DialogResult.OK) return null;
                string result = text.Text.Trim();
                return result.Length > 0 ? result : null;
            }
        }
    }
}
