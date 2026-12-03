using Highlands.BUS;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using HighlandsBanHang.Data;
using HighlandsBanHang.Models;

namespace HighlandsBanHang.Forms
{
    // Tạo tài khoản. Lần chạy đầu tiên (chưa có tài khoản nào) bắt buộc tạo một tài khoản Quản lý ca;
    // sau đó chỉ Quản lý ca mới được tạo thêm nhân viên. Không có mật khẩu mặc định nào trong mã nguồn.
    public partial class FormTaiKhoan : Form
    {
        private readonly NhanVien nguoiTao;
        private readonly bool lanDau;

        public FormTaiKhoan()
        {
            InitializeComponent();
        }

        public FormTaiKhoan(NhanVien nguoiTao, bool lanDau)
        {
            InitializeComponent();
            this.nguoiTao = nguoiTao;
            this.lanDau = lanDau;
            cboVaiTro.Items.Add("Nhân viên");
            cboVaiTro.Items.Add("Quản lý ca");
            if (lanDau)
            {
                Text = "Thiết lập lần đầu";
                lblTieuDe.Text = "Thiết lập lần đầu";
                lblPhu.Text = "Chưa có tài khoản nào. Hãy tạo tài khoản Quản lý ca để bắt đầu sử dụng.";
                cboVaiTro.SelectedIndex = 1;
                cboVaiTro.Enabled = false;
                btnHuy.Text = "Thoát";
            }
            else
            {
                lblPhu.Text = "Tài khoản mới có thể đăng nhập ngay.";
                cboVaiTro.SelectedIndex = 0;
            }
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            UiHelper.GoiY(txtHoTen, "Nguyễn Văn A");
            UiHelper.GoiY(txtTaiKhoan, "nv01");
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

        private void btnTao_Click(object sender, EventArgs e)
        {
            lblLoi.Text = "";
            if (string.IsNullOrWhiteSpace(txtHoTen.Text)) { lblLoi.Text = "Hãy nhập họ tên."; txtHoTen.Focus(); return; }
            if (string.IsNullOrWhiteSpace(txtTaiKhoan.Text)) { lblLoi.Text = "Hãy nhập tên đăng nhập."; txtTaiKhoan.Focus(); return; }
            string loi = TaiKhoanBUS.KiemTraDoManh(txtMatKhau.Text);
            if (loi != null) { lblLoi.Text = loi; txtMatKhau.Focus(); return; }
            if (txtMatKhau.Text != txtMatKhau2.Text) { lblLoi.Text = "Hai lần nhập mật khẩu chưa giống nhau."; txtMatKhau2.Focus(); return; }

            try
            {
                string vaiTro = cboVaiTro.SelectedIndex == 1 ? VaiTro.QuanLy : VaiTro.NhanVien;
                NhanVienBUS.Tao(nguoiTao, txtTaiKhoan.Text.Trim(), txtHoTen.Text.Trim(), vaiTro, txtMatKhau.Text);
                txtMatKhau.Clear();
                txtMatKhau2.Clear();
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
