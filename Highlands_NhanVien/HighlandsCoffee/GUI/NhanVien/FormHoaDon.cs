using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace HighlandsBanHang.Forms
{
    // Hiển thị hóa đơn dạng chữ và cho phép in
    public partial class FormHoaDon : Form
    {
        private readonly string noiDung;
        private string[] dongIn;
        private int dongDaIn;

        public FormHoaDon()
        {
            InitializeComponent();
        }

        public FormHoaDon(string noiDung)
        {
            InitializeComponent();
            this.noiDung = noiDung ?? "";
            rtbHoaDon.Text = this.noiDung;
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            try
            {
                dongIn = noiDung.Replace("\r\n", "\n").Split('\n');
                dongDaIn = 0;
                using (PrintDocument pd = new PrintDocument())
                using (PrintDialog dlg = new PrintDialog())
                {
                    pd.DocumentName = "Hoa don Highlands";
                    pd.PrintPage += InTrang;
                    dlg.Document = pd;
                    if (dlg.ShowDialog(this) == DialogResult.OK) pd.Print();
                }
            }
            catch (Exception ex)
            {
                UiHelper.Loi(this, "Không in được: " + ex.Message);
            }
        }

        private void InTrang(object sender, PrintPageEventArgs e)
        {
            using (Font f = new Font("Consolas", 9f))
            {
                float cao = f.GetHeight(e.Graphics);
                float y = e.MarginBounds.Top;
                while (dongDaIn < dongIn.Length && y + cao <= e.MarginBounds.Bottom)
                {
                    e.Graphics.DrawString(dongIn[dongDaIn], f, Brushes.Black, e.MarginBounds.Left, y);
                    y += cao;
                    dongDaIn++;
                }
                e.HasMorePages = dongDaIn < dongIn.Length;
            }
        }
    }
}
