using Highlands.BUS;
using System;
using System.Drawing;
using System.Windows.Forms;
using HighlandsBanHang.Data;
using HighlandsBanHang.Models;
using HighlandsBanHang.Services;

namespace HighlandsBanHang.Forms
{
    // Hộp thoại thu tiền: chọn tiền mặt / chuyển khoản, tính tiền khách đưa - tiền thừa, xác nhận đã thu tiền rồi mới ghi nhận.
    // Việc ghi nhận (đơn mới ở quầy hoặc hoàn thành đơn online) do hàm "luu" truyền vào thực hiện.
    public partial class FormThanhToan : Form
    {
        private readonly Func<string, long?, HighlandsBanHang.Models.KetQuaThanhToan> luu;
        private readonly long tong;
        private bool dangDinhDang;

        public HighlandsBanHang.Models.KetQuaThanhToan KetQua { get; private set; }
        public string PhuongThuc { get; private set; }
        public long? KhachDua { get; private set; }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (SolidBrush b = new SolidBrush(Theme.Brand))
            {
                e.Graphics.FillRectangle(b, 0, 0, Width, 6);
            }
        }

        public FormThanhToan()
        {
            InitializeComponent();
        }

        public FormThanhToan(long tamTinh, long giam, string tenKm, string tieuDe, Func<string, long?, HighlandsBanHang.Models.KetQuaThanhToan> luu, string phuongThucDeXuat = null)
        {
            InitializeComponent();
            this.luu = luu;
            tong = tamTinh - giam;
            lblTieuDe.Text = tieuDe;
            lblTamTinh.Text = Theme.Tien(tamTinh);
            lblGiam.Text = giam > 0 ? "-" + Theme.Tien(giam) + (!string.IsNullOrEmpty(tenKm) ? "  (" + tenKm + ")" : "") : "0đ";
            lblTong.Text = Theme.Tien(tong);
            if (phuongThucDeXuat == DonHangBUS.ChuyenKhoan) rdoChuyenKhoan.Checked = true;
            CapNhat();
        }

        private string PhuongThucChon()
        {
            return rdoChuyenKhoan.Checked ? DonHangBUS.ChuyenKhoan : DonHangBUS.TienMat;
        }

        private void rdoPhuongThuc_CheckedChanged(object sender, EventArgs e)
        {
            CapNhat();
        }

        private void CapNhat()
        {
            if (luu == null) return;
            bool tienMat = rdoTienMat.Checked;
            pnlTienMat.Visible = tienMat;
            lblGhiChuTt.Visible = !tienMat;
            lblLoi.Text = "";
            if (tienMat) TinhTienThoi();
        }

        private void txtKhachDua_TextChanged(object sender, EventArgs e)
        {
            if (dangDinhDang) return;
            dangDinhDang = true;
            try
            {
                long v = UiHelper.DocTien(txtKhachDua.Text);
                txtKhachDua.Text = v == 0 ? "" : v.ToString("N0", Theme.Vi);
                txtKhachDua.SelectionStart = txtKhachDua.Text.Length;
            }
            finally
            {
                dangDinhDang = false;
            }
            TinhTienThoi();
        }

        private void TinhTienThoi()
        {
            long khach = UiHelper.DocTien(txtKhachDua.Text);
            if (khach >= tong)
            {
                lblThoi.ForeColor = Theme.Ok;
                lblThoi.Text = Theme.Tien(khach - tong);
            }
            else
            {
                lblThoi.ForeColor = Theme.Err;
                lblThoi.Text = khach == 0 ? "0đ" : "Còn thiếu " + Theme.Tien(tong - khach);
            }
        }

        private void btnNhanh_Click(object sender, EventArgs e)
        {
            Control c = (Control)sender;
            long v = c.Tag == null ? tong : long.Parse((string)c.Tag);
            txtKhachDua.Text = v.ToString("N0", Theme.Vi);
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            string pt = PhuongThucChon();
            long? khach = null;
            if (pt == DonHangBUS.TienMat)
            {
                long k = UiHelper.DocTien(txtKhachDua.Text);
                if (k < tong)
                {
                    lblLoi.Text = "Tiền khách đưa chưa đủ " + Theme.Tien(tong) + ".";
                    txtKhachDua.Focus();
                    return;
                }
                khach = k;
            }

            // Xác nhận đã thu tiền trước khi ghi nhận (tránh bấm nhầm)
            string hoi = pt == DonHangBUS.TienMat
                ? "Đã nhận " + Theme.Tien(khach.Value) + " tiền mặt"
                    + (khach.Value > tong ? ", cần trả lại khách " + Theme.Tien(khach.Value - tong) : "") + "?"
                : "Đã nhận đủ " + Theme.Tien(tong) + " chuyển khoản vào tài khoản cửa hàng?";
            if (!UiHelper.Hoi(this, hoi)) return;

            btnXacNhan.Enabled = false;
            Cursor = Cursors.WaitCursor;
            try
            {
                KetQua = luu(pt, khach);
                PhuongThuc = pt;
                KhachDua = khach;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (GiaThayDoiException ex)
            {
                UiHelper.Loi(this, ex.Message + "\nHệ thống sẽ tải lại menu, hãy kiểm tra lại giỏ hàng rồi thanh toán lại.");
                DialogResult = DialogResult.Retry;
                Close();
            }
            catch (DonKhongHopLeException ex)
            {
                UiHelper.Loi(this, ex.Message);
                DialogResult = DialogResult.Abort;
                Close();
            }
            catch (Exception ex)
            {
                lblLoi.Text = "Không ghi nhận được: " + ex.Message;
            }
            finally
            {
                Cursor = Cursors.Default;
                btnXacNhan.Enabled = true;
            }
        }
    }
}
