using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using HighlandsBanHang.Data;
using HighlandsBanHang.Models;
using HighlandsBanHang.Services;

namespace HighlandsBanHang.Forms
{
    // Đăng nhập bằng tài khoản nhân viên. Mật khẩu chỉ nằm trong ô nhập, không lưu ở đâu cả.
    public partial class FormDangNhap : Form
    {
        public FormDangNhap()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            Icon = LogoHelper.BieuTuong;
            UiHelper.GoiY(txtTaiKhoan, "Ví dụ: nv01");
            UiHelper.GoiY(txtMatKhau, "Nhập mật khẩu");
            pnlTrai.Paint += (s, e) =>
            {
                LogoHelper.Ve(e.Graphics, new Rectangle(24, 45, Math.Max(1,pnlTrai.Width-48), 140), true);
            };
        }

        private void FormDangNhap_Shown(object sender, EventArgs e)
        {
            txtTaiKhoan.Focus();
        }

        private void chkHien_CheckedChanged(object sender, EventArgs e)
        {
            txtMatKhau.UseSystemPasswordChar = !chkHien.Checked;
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            lblLoi.Text = "";
            string tk = txtTaiKhoan.Text.Trim();
            if (tk.Length == 0) { lblLoi.Text = "Hãy nhập tên đăng nhập."; txtTaiKhoan.Focus(); return; }
            if (txtMatKhau.Text.Length == 0) { lblLoi.Text = "Hãy nhập mật khẩu."; txtMatKhau.Focus(); return; }

            btnDangNhap.Enabled = false;
            Cursor = Cursors.WaitCursor;
            try
            {
                NhanVien nv = NhanVienDAL.DangNhap(tk, txtMatKhau.Text);
                PhienLamViec.DangNhap(nv);
                txtMatKhau.Clear();
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (DangNhapException ex)
            {
                lblLoi.Text = ex.Message;
                txtMatKhau.Clear();
                txtMatKhau.Focus();
            }
            catch (Exception ex)
            {
                lblLoi.Text = "Không đăng nhập được: " + ex.Message;
            }
            finally
            {
                Cursor = Cursors.Default;
                btnDangNhap.Enabled = true;
            }
        }
    }
}
