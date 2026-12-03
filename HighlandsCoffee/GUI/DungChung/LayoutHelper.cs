using System;
using System.Drawing;
using System.Windows.Forms;

namespace HighlandsBanHang.Forms
{
    public static class LayoutHelper
    {
        public static int Px(Control c, int value) => (int)Math.Round(value * c.DeviceDpi / 96.0);

        // Keep the form content centred horizontally; reserve room for a vertical scroll bar.
        public static void CenterStack(FlowLayoutPanel panel, int maxWidth, int verticalPadding)
        {
            bool busy = false;
            void Fit()
            {
                if (busy || panel.IsDisposed || panel.ClientSize.Width < 1) return;
                busy = true;
                try
                {
                    int gap = Px(panel, 16);
                    int width = Math.Max(1, Math.Min(Px(panel, maxWidth), panel.ClientSize.Width - 2 * gap - SystemInformation.VerticalScrollBarWidth));
                    int left = Math.Max(gap, (panel.ClientSize.Width - width - SystemInformation.VerticalScrollBarWidth) / 2);
                    var padding = new Padding(left, Px(panel, verticalPadding), Math.Max(gap, panel.ClientSize.Width - left - width - SystemInformation.VerticalScrollBarWidth), Px(panel, verticalPadding));
                    if (panel.Padding != padding) panel.Padding = padding;
                    foreach (Control c in panel.Controls)
                    {
                        int w = Math.Max(1, width - c.Margin.Horizontal);
                        if (c is Label label && label.AutoSize)
                        {
                            label.MaximumSize = new Size(w, 0);
                        }
                        else if (c is OBo || c is Button || c is ComboBox || c is Label || c is FlowLayoutPanel)
                        {
                            if (c.Width != w) c.Width = w;
                        }
                    }
                }
                finally { busy = false; }
            }
            panel.SizeChanged += (s, e) => Fit();
            panel.ControlAdded += (s, e) => Fit();
            panel.HandleCreated += (s, e) => Fit();
            Fit();
        }
    }
}
