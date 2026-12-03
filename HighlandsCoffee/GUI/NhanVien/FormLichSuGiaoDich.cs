using Highlands.BUS;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using HighlandsBanHang.Data;
using HighlandsBanHang.Models;
using HighlandsBanHang.Services;

namespace HighlandsBanHang.Forms
{
    // Lịch sử giao dịch: chỉ các đơn ĐÃ THU TIỀN (Đã thanh toán / Hoàn thành), tra cứu theo ngày thu, phương thức, nguồn;
    // tổng hợp số giao dịch và số tiền; xem chi tiết, in lại hóa đơn.
    public partial class FormLichSuGiaoDich : Form, ITrangNoiDung
    {
        private static readonly string[] MaPt = { null, DonHangBUS.TienMat, DonHangBUS.ChuyenKhoan };
        private static readonly string[] MaNguon = { null, Nguon.TaiQuay, Nguon.Online };

        private List<DonBan> ds = new List<DonBan>();

        public FormLichSuGiaoDich()
        {
            InitializeComponent();
            // Bốn thẻ tổng hợp chia hết chiều ngang của bảng khi đổi kích thước.
            SizeChanged += (s, e) => CanDeuTheTongHop();
            CanDeuTheTongHop();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            UiHelper.KieuBang(dgvLs);
            UiHelper.GoiY(txtTim, "Mã đơn");
            UiHelper.BoGocPanel(pnlLoc, 14);
            foreach (Panel p in new[] { pnlS1, pnlS2, pnlS3, pnlS4 }) UiHelper.BoGocPanel(p, 14);
            foreach (string t in new[] { "Tất cả", "Tiền mặt", "Chuyển khoản" }) cboPhuongThuc.Items.Add(t);
            foreach (string t in new[] { "Tất cả", "Tại quầy", "Online" }) cboNguon.Items.Add(t);
            cboPhuongThuc.SelectedIndex = 0;
            cboNguon.SelectedIndex = 0;
            dtpTu.Value = DateTime.Today;
            dtpDen.Value = DateTime.Today;
            dtpTu.Checked = true;
            dtpDen.Checked = true;
            NhanVien nv = PhienLamViec.HienTai;
            chkCuaToi.Checked = nv != null && !nv.LaQuanLy;
        }

        private void CanDeuTheTongHop()
        {
            const int le = 24, gap = 12;
            int rong = ClientSize.Width - 2 * le - 3 * gap;
            if (rong < 400) return;
            Panel[] cards = { pnlS1, pnlS2, pnlS3, pnlS4 };
            Label[] captions = { pnlS1Cap, pnlS2Cap, pnlS3Cap, pnlS4Cap };
            Label[] values = { lblSoGd, lblTongThu, lblTienMat, lblChuyenKhoan };
            for (int i = 0; i < cards.Length; i++)
            {
                int left = le + i * gap + rong * i / 4;
                int width = rong * (i + 1) / 4 - rong * i / 4;
                cards[i].SetBounds(left, cards[i].Top, width, cards[i].Height);
                captions[i].Width = width - 32;
                values[i].Width = width - 32;
            }
        }

        private void FormLichSuGiaoDich_Load(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            Tai();
        }

        private void Tai()
        {
            DonLoc loc = new DonLoc();
            loc.ChiDonDaThuTien = true;
            loc.LocTheoNgayThanhToan = true;
            loc.ToiDa = 2000;
            string t = txtTim.Text.Trim().TrimStart('#');
            if (t.Length > 0)
            {
                long ma;
                if (t.Length <= 18 && long.TryParse(t, out ma)) loc.Ma = ma;
                else { UiHelper.ThongTin(this, "Mã đơn chỉ gồm chữ số."); return; }
            }
            if (dtpTu.Checked) loc.TuNgay = dtpTu.Value.Date;
            if (dtpDen.Checked) loc.DenNgay = dtpDen.Value.Date;
            if (loc.TuNgay != null && loc.DenNgay != null && loc.TuNgay > loc.DenNgay)
            {
                UiHelper.ThongTin(this, "\"Từ ngày\" phải trước hoặc bằng \"Đến ngày\".");
                return;
            }
            loc.PhuongThuc = MaPt[Math.Max(0, cboPhuongThuc.SelectedIndex)];
            loc.Nguon = MaNguon[Math.Max(0, cboNguon.SelectedIndex)];
            if (chkCuaToi.Checked && PhienLamViec.HienTai != null) loc.NhanVienId = PhienLamViec.HienTai.Id;

            long? giu = DonChon() != null ? (long?)DonChon().Id : null;
            try
            {
                ds = DonHangBUS.TimDon(loc);
            }
            catch (Exception ex)
            {
                UiHelper.Loi(this, "Không tải được lịch sử giao dịch:\n" + ex.Message);
                return;
            }

            long tong = 0, tienMat = 0, ck = 0;
            dgvLs.SuspendLayout();
            dgvLs.Rows.Clear();
            int chon = -1;
            foreach (DonBan d in ds)
            {
                tong += d.TongTien;
                if (d.PhuongThuc == DonHangBUS.ChuyenKhoan) ck += d.TongTien; else tienMat += d.TongTien;
                string kh = d.LaOnline ? (d.TenKhach ?? "") : "";
                int i = dgvLs.Rows.Add("#" + d.Id, d.NgayThanhToan != null ? d.NgayThanhToan.Value.ToString("HH:mm dd/MM/yyyy") : "—",
                    Nguon.Ten(d.Nguon), DonHangBUS.TenPhuongThuc(d.PhuongThuc), d.TenNhanVienThu ?? "—", Theme.Tien(d.TongTien),
                    d.TienKhachDua != null ? Theme.Tien(d.TienKhachDua.Value) : "—", d.TienThoi != null ? Theme.Tien(d.TienThoi.Value) : "—", kh);
                dgvLs.Rows[i].Tag = d;
                if (giu != null && d.Id == giu.Value) chon = i;
            }
            dgvLs.ResumeLayout();
            if (dgvLs.Rows.Count > 0)
            {
                int i = chon >= 0 ? chon : 0;
                dgvLs.CurrentCell = dgvLs.Rows[i].Cells[0];
                dgvLs.Rows[i].Selected = true;
            }
            lblSoGd.Text = ds.Count.ToString("N0", Theme.Vi);
            lblTongThu.Text = Theme.Tien(tong);
            lblTienMat.Text = Theme.Tien(tienMat);
            lblChuyenKhoan.Text = Theme.Tien(ck);
            lblGhiChu.Text = "Chỉ gồm đơn đã thu tiền (khớp với doanh thu Quản lý thống kê)." + (ds.Count >= loc.ToiDa ? " Đang hiển thị " + loc.ToiDa + " giao dịch mới nhất, hãy thu hẹp khoảng ngày." : "");
            CapNhatNut();
        }

        private DonBan DonChon()
        {
            if (dgvLs.CurrentRow == null) return null;
            return dgvLs.CurrentRow.Tag as DonBan;
        }

        private void CapNhatNut()
        {
            DonBan d = DonChon();
            btnXem.Enabled = d != null;
            btnInLai.Enabled = d != null && PhienLamViec.Co(Quyen.InHoaDon);
        }

        private void dgvLs_SelectionChanged(object sender, EventArgs e)
        {
            CapNhatNut();
        }

        private void dgvLs_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) btnXem.PerformClick();
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            Tai();
        }

        private void txtTim_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                Tai();
            }
        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            DonBan d = DonChon();
            if (d == null) return;
            using (FormChiTietDon f = new FormChiTietDon(d.Id))
            {
                f.ShowDialog(this);
            }
        }

        private void btnInLai_Click(object sender, EventArgs e)
        {
            DonBan d = DonChon();
            if (d == null) return;
            try { FormBanHang.HienHoaDon(d.Id, true); }
            catch (Exception ex) { UiHelper.Loi(this, "Không mở được hóa đơn: " + ex.Message); }
        }

        // ---- ITrangNoiDung ----
        public void LamMoi() { Tai(); }
        public bool ChoPhepRoi(string lyDo) { return true; }
        public bool XuLyPhim(Keys phim)
        {
            if (phim == Keys.F3) { txtTim.Focus(); txtTim.SelectAll(); return true; }
            return false;
        }
    }
}
