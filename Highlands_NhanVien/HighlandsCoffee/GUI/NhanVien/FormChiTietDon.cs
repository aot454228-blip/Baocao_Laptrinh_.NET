using Highlands.BUS;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using HighlandsBanHang.Data;
using HighlandsBanHang.Models;
using HighlandsBanHang.Services;

namespace HighlandsBanHang.Forms
{
    // Xem chi tiết một đơn (tại quầy hoặc online) và in / in lại hóa đơn nếu đơn đã thu tiền. Chỉ xem, không sửa.
    public partial class FormChiTietDon : Form
    {
        private readonly long maDon;
        private DonBan don;

        public FormChiTietDon()
        {
            InitializeComponent();
        }

        public FormChiTietDon(long maDon)
        {
            InitializeComponent();
            this.maDon = maDon;
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            UiHelper.KieuBang(dgvDong);
            dgvDong.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvDong.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvDong.RowTemplate.MinimumHeight = 40;
            Load += (s, e) => Nap();
        }

        private void Nap()
        {
            try
            {
                don = DonHangBUS.LayChiTiet(maDon);
            }
            catch (Exception ex)
            {
                UiHelper.Loi(this, "Không tải được đơn: " + ex.Message);
                Close();
                return;
            }
            if (don == null)
            {
                UiHelper.ThongTin(this, "Không tìm thấy đơn #" + maDon + ".");
                Close();
                return;
            }

            Text = "Đơn #" + don.Id;
            lblMa.Text = "Đơn #" + don.Id + (don.LaOnline ? "  ·  Online" : "  ·  Tại quầy");
            lblTrangThai.Text = TrangThai.Ten(don.TrangThai);
            lblTrangThai.BackColor = Theme.MauTrangThai(don.TrangThai);

            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.AppendLine("Tạo lúc: " + don.NgayTao.ToString("HH:mm dd/MM/yyyy") + "  ·  NV: " + (don.TenNhanVien ?? "—"));
            if (don.LaOnline)
            {
                sb.AppendLine("Khách: " + (don.TenKhach ?? "—") + "  ·  ĐT: " + (don.SoDienThoai ?? "—"));
                if (!string.IsNullOrWhiteSpace(don.DiaChi)) sb.AppendLine("Địa chỉ: " + don.DiaChi);
                if (!string.IsNullOrWhiteSpace(don.MaNgoai)) sb.AppendLine("Mã đơn khách hàng: " + don.MaNgoai);
            }
            if (don.NgayThanhToan != null)
            {
                sb.AppendLine("Thu tiền: " + don.NgayThanhToan.Value.ToString("HH:mm dd/MM/yyyy") + "  ·  " + DonHangBUS.TenPhuongThuc(don.PhuongThuc)
                    + "  ·  NV thu: " + (don.TenNhanVienThu ?? "—"));
            }
            if (!string.IsNullOrWhiteSpace(don.GhiChu)) sb.AppendLine("Ghi chú: " + don.GhiChu);
            if (don.TrangThai == TrangThai.DaHuy && !string.IsNullOrWhiteSpace(don.LyDoHuy)) sb.AppendLine("Lý do hủy: " + don.LyDoHuy);
            lblThongTin.Text = sb.ToString().TrimEnd();

            dgvDong.Rows.Clear();
            foreach (DongDon d in don.Dong)
            {
                string mo = d.MoTa();
                dgvDong.Rows.Add(d.TenSanPham + (mo.Length > 0 ? "  (" + mo + ")" : ""), d.SoLuong, Theme.Tien(d.DonGia), Theme.Tien(d.ThanhTien));
            }
            lblTamTinh.Text = Theme.Tien(don.TamTinh);
            lblGiam.Text = don.GiamGia > 0 ? "-" + Theme.Tien(don.GiamGia) : "0đ";
            lblTong.Text = Theme.Tien(don.TongTien);
            string km = !string.IsNullOrEmpty(don.TenKhuyenMai) ? "Khuyến mãi: " + don.TenKhuyenMai : "";
            if (don.TienKhachDua != null) km += (km.Length > 0 ? "\n" : "") + "Khách đưa " + Theme.Tien(don.TienKhachDua.Value) + "  ·  Tiền thừa " + Theme.Tien(don.TienThoi ?? 0);
            lblGhiChu.Text = km;

            btnInLai.Visible = don.DaThuTien && PhienLamViec.Co(Quyen.InHoaDon);
            btnInLai.Text = "In lại hóa đơn";
        }

        private void btnInLai_Click(object sender, EventArgs e)
        {
            try
            {
                FormBanHang.HienHoaDon(maDon, true);
            }
            catch (Exception ex)
            {
                UiHelper.Loi(this, "Không mở được hóa đơn: " + ex.Message);
            }
        }
    }
}
