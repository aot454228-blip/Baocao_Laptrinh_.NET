using Highlands.BUS;
using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using HighlandsBanHang.Data;
using Microsoft.Data.SqlClient;

namespace HighlandsBanHang.Forms
{
    // Hộp thoại nhập thông tin kết nối. Mật khẩu chỉ nằm trong CauHinh (bộ nhớ), không ghi ra file.
    public partial class FormKetNoi : Form
    {
        public CauHinhKetNoi CauHinh { get; private set; }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (SolidBrush b = new SolidBrush(Theme.Brand))
            {
                e.Graphics.FillRectangle(b, 0, 0, Width, 6);
            }
        }

        public FormKetNoi() : this(new CauHinhKetNoi(), null)
        {
        }

        public FormKetNoi(CauHinhKetNoi cauHinh, string loiTruoc)
        {
            InitializeComponent();
            CauHinh = cauHinh.BanSao();
            txtMayChu.Text = CauHinh.MayChu;
            txtCsdl.Text = CauHinh.CoSoDuLieu;
            cboXacThuc.SelectedIndex = CauHinh.DungWindows ? 0 : 1;
            txtTaiKhoan.Text = CauHinh.TaiKhoan;
            txtMatKhau.Text = CauHinh.MatKhau;
            chkTinCay.Checked = CauHinh.TinCayChungChi;
            lblLoi.Text = loiTruoc ?? "";
            CapNhatO();
        }

        private void cboXacThuc_SelectedIndexChanged(object sender, EventArgs e)
        {
            CapNhatO();
        }

        private void CapNhatO()
        {
            bool sql = cboXacThuc.SelectedIndex == 1;
            txtTaiKhoan.Enabled = sql;
            txtMatKhau.Enabled = sql;
            lblTaiKhoan.Enabled = sql;
            lblMatKhau.Enabled = sql;
        }

        private async void btnKetNoi_Click(object sender, EventArgs e)
        {
            CauHinhKetNoi c = CauHinh.BanSao();
            c.ChuoiRieng = null; // giá trị nhập trong hộp thoại thay cho biến môi trường
            c.MayChu = txtMayChu.Text.Trim();
            c.CoSoDuLieu = txtCsdl.Text.Trim();
            c.DungWindows = cboXacThuc.SelectedIndex == 0;
            c.TaiKhoan = txtTaiKhoan.Text.Trim();
            c.MatKhau = txtMatKhau.Text;
            c.TinCayChungChi = chkTinCay.Checked;

            if (c.MayChu == "" || c.CoSoDuLieu == "")
            {
                lblLoi.Text = "Hãy nhập máy chủ và tên cơ sở dữ liệu.";
                return;
            }
            if (!c.DungWindows && c.TaiKhoan == "")
            {
                lblLoi.Text = "Hãy nhập tài khoản SQL Server.";
                return;
            }

            btnKetNoi.Enabled = false;
            Cursor = Cursors.WaitCursor;
            lblLoi.Text = "Đang kết nối...";
            try
            {
                try
                {
                    await Task.Run(() => KetNoiBUS.ThuKetNoi(c));
                }
                catch (SqlException ex)
                {
                    // 4060: đăng nhập được nhưng chưa có CSDL
                    if (ex.Number != 4060) throw;
                    if (!UiHelper.Hoi(this, "Chưa có cơ sở dữ liệu \"" + c.CoSoDuLieu + "\". Tạo mới ngay?")) throw;
                    await Task.Run(() => KetNoiBUS.TaoCoSoDuLieu(c));
                    await Task.Run(() => KetNoiBUS.ThuKetNoi(c));
                }

                if (chkLuu.Checked)
                {
                    try { c.Luu(); } catch { }  // không ghi được file thì bỏ qua, vẫn chạy bình thường
                }
                CauHinh = c;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                lblLoi.Text = ex.Message;
            }
            finally
            {
                Cursor = Cursors.Default;
                btnKetNoi.Enabled = true;
            }
        }
    }
}
