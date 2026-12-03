using System;
using System.Drawing;
using System.Windows.Forms;

namespace HighlandsBanHang.Forms
{
    // Hộp thoại xác nhận hủy đơn, có ô nhập lý do (không bắt buộc)
    public partial class FormNhapLyDo : Form
    {
        public string LyDo
        {
            get { return txtLyDo.Text.Trim(); }
        }

        public FormNhapLyDo()
        {
            InitializeComponent();
        }

        public FormNhapLyDo(string tieuDe, string moTa)
        {
            InitializeComponent();
            Text = tieuDe;
            lblTieuDe.Text = tieuDe;
            lblPhu.Text = moTa;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (SolidBrush b = new SolidBrush(Theme.Brand))
            {
                e.Graphics.FillRectangle(b, 0, 0, Width, 6);
            }
        }
    }
}
