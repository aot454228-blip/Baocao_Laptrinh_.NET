using Highlands.BUS;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using HighlandsBanHang.Data;
using HighlandsBanHang.Models;

namespace HighlandsBanHang.Forms
{
    // Tự đổi mật khẩu (nhập mật khẩu cũ), hoặc Quản lý ca đặt lại mật khẩu cho nhân viên (không cần mật khẩu cũ).
    public partial class FormDoiMatKhau : Form
    {
        private readonly NhanVien nguoiLam;
        private readonly NhanVien dich; // null = tự đổi

        public FormDoiMatKhau()
        {
            InitializeComponent();
        }

        public FormDoiMatKhau(NhanVien nguoiLam, NhanVien dich)
        {
            InitializeComponent();
            this.nguoiLam = nguoiLam;
            this.dich = dich;
            if (dich != null)
            {
                Text = "Đặt lại mật khẩu";
                lblTieuDe.Text = "Đặt lại mật khẩu";
                lblPhu.Text = "Tài khoản: " + dich.HoTen + " (" + dich.TenDangNhap + ")";
                lblCu.Visible = false;
                oCu.Visible = false;
            }
            else
            {
                lblPhu.Text = "Tài khoản: " + nguoiLam.HoTen + " (" + nguoiLam.TenDangNhap + ")";
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (SolidBrush b = new SolidBrush(Theme.Brand))
            {
                e.Graphics.FillRectangle(b, 0, 0, Width, 6);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            lblLoi.Text = "";
            if (dich == null && txtCu.Text.Length == 0) { lblLoi.Text = "Hãy nhập mật khẩu hiện tại."; txtCu.Focus(); return; }
            string loi = TaiKhoanBUS.KiemTraDoManh(txtMoi.Text);
            if (loi != null) { lblLoi.Text = loi; txtMoi.Focus(); return; }
            if (txtMoi.Text != txtMoi2.Text) { lblLoi.Text = "Hai lần nhập mật khẩu mới chưa giống nhau."; txtMoi2.Focus(); return; }
            try
            {
                if (dich == null) NhanVienBUS.DoiMatKhau(nguoiLam, txtCu.Text, txtMoi.Text);
                else NhanVienBUS.DatLaiMatKhau(nguoiLam, dich.Id, txtMoi.Text);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                lblLoi.Text = ex.Message;
            }
        }
    }
}
