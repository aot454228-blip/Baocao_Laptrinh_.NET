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
    // Quản lý đơn hàng: danh sách tất cả đơn (tại quầy + online), tìm theo mã, lọc theo ngày / trạng thái / nguồn,
    // xem chi tiết, sửa và hủy đơn CHƯA thanh toán. Đơn đã thanh toán chỉ xem / in lại, không sửa được.
    public partial class FormQuanLyDon : Form, ITrangNoiDung
    {
        private static readonly string[] MaTrangThai = { null, TrangThai.ChuaThanhToan, TrangThai.DaThanhToan, TrangThai.ChoXacNhan, TrangThai.DaXacNhan, TrangThai.HoanThanh, TrangThai.DaHuy };
        private static readonly string[] MaNguon = { null, Nguon.TaiQuay, Nguon.Online };

        private List<DonBan> ds = new List<DonBan>();

        // Yêu cầu khung mở đơn chưa thanh toán vào màn Bán hàng để sửa / thanh toán
        public event Action<long> YeuCauMoDon;

        public FormQuanLyDon()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            UiHelper.KieuBang(dgvDon);
            UiHelper.GoiY(txtTim, "Mã đơn / tên khách / SĐT");
            UiHelper.BoGocPanel(pnlLoc, 14);

            foreach (string t in new[] { "Tất cả trạng thái", "Chưa thanh toán", "Đã thanh toán", "Chờ xác nhận", "Đã xác nhận", "Hoàn thành", "Đã hủy" })
                cboTrangThai.Items.Add(t);
            foreach (string t in new[] { "Tất cả", "Tại quầy", "Online" })
                cboNguon.Items.Add(t);
            cboTrangThai.SelectedIndex = 0;
            cboNguon.SelectedIndex = 0;
            dtpTu.Checked = false;
            dtpDen.Checked = false;
            dgvDon.CellFormatting += dgvDon_CellFormatting;
        }

        private void FormQuanLyDon_Load(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            Tai();
        }

        private DonLoc TaoLoc()
        {
            DonLoc loc = new DonLoc();
            string t = txtTim.Text.Trim().TrimStart('#');
            if (t.Length > 0)
            {
                long ma;
                if (t.Length <= 18 && long.TryParse(t, out ma)) loc.Ma = ma;
                else loc.TuKhoa = t;
            }
            loc.TrangThai = MaTrangThai[Math.Max(0, cboTrangThai.SelectedIndex)];
            loc.Nguon = MaNguon[Math.Max(0, cboNguon.SelectedIndex)];
            if (dtpTu.Checked) loc.TuNgay = dtpTu.Value.Date;
            if (dtpDen.Checked) loc.DenNgay = dtpDen.Value.Date;
            return loc;
        }

        private void Tai()
        {
            DonLoc loc = TaoLoc();
            if (loc.TuNgay != null && loc.DenNgay != null && loc.TuNgay > loc.DenNgay)
            {
                UiHelper.ThongTin(this, "\"Từ ngày\" phải trước hoặc bằng \"Đến ngày\".");
                return;
            }
            long? giu = DonChon() != null ? (long?)DonChon().Id : null;
            try
            {
                ds = DonHangBUS.TimDon(loc);
            }
            catch (Exception ex)
            {
                UiHelper.Loi(this, "Không tải được danh sách đơn:\n" + ex.Message);
                return;
            }

            dgvDon.SuspendLayout();
            dgvDon.Rows.Clear();
            int chon = -1;
            foreach (DonBan d in ds)
            {
                string kh = d.LaOnline
                    ? (d.TenKhach ?? "") + (string.IsNullOrEmpty(d.SoDienThoai) ? "" : " · " + d.SoDienThoai)
                    : (d.TrangThai == TrangThai.DaHuy && !string.IsNullOrEmpty(d.LyDoHuy) ? "Hủy: " + d.LyDoHuy : "");
                int i = dgvDon.Rows.Add("#" + d.Id, d.NgayTao.ToString("HH:mm dd/MM/yyyy"), Nguon.Ten(d.Nguon),
                    d.TenNhanVien ?? "—", d.TongSoLy, Theme.Tien(d.TongTien), TrangThai.Ten(d.TrangThai), kh);
                dgvDon.Rows[i].Tag = d;
                if (giu != null && d.Id == giu.Value) chon = i;
            }
            dgvDon.ResumeLayout();
            if (dgvDon.Rows.Count > 0)
            {
                int i = chon >= 0 ? chon : 0;
                dgvDon.CurrentCell = dgvDon.Rows[i].Cells[0];
                dgvDon.Rows[i].Selected = true;
            }
            lblDem.Text = ds.Count + " đơn" + (ds.Count >= loc.ToiDa ? " (hiển thị " + loc.ToiDa + " đơn mới nhất, hãy thu hẹp bộ lọc)" : "");
            CapNhatNut();
        }

        private DonBan DonChon()
        {
            if (dgvDon.CurrentRow == null) return null;
            return dgvDon.CurrentRow.Tag as DonBan;
        }

        // Có sửa/hủy được không: chỉ đơn tại quầy chưa thanh toán, và là đơn của mình (quản lý ca: bất kỳ)
        private static bool SuaDuoc(DonBan d)
        {
            NhanVien nv = PhienLamViec.HienTai;
            if (d == null || nv == null) return false;
            if (d.Nguon != Nguon.TaiQuay || d.TrangThai != TrangThai.ChuaThanhToan) return false;
            if (!nv.Co(Quyen.BanHang)) return false;
            return d.NhanVienId == nv.Id ? nv.Co(Quyen.SuaHuyDonCuaMinh) : nv.Co(Quyen.SuaHuyDonBatKy);
        }

        private void CapNhatNut()
        {
            DonBan d = DonChon();
            btnXem.Enabled = d != null;
            bool sua = SuaDuoc(d);
            btnMoDon.Enabled = sua;
            btnHuyDon.Enabled = sua;
            if (d == null) lblGoiY.Text = "";
            else if (d.DaThuTien) lblGoiY.Text = "Đơn đã thanh toán: chỉ xem / in lại hóa đơn, không sửa hoặc hủy được.";
            else if (d.LaOnline) lblGoiY.Text = "Đơn online được xử lý ở mục \"Đơn online\".";
            else if (d.TrangThai == TrangThai.DaHuy) lblGoiY.Text = "Đơn đã hủy.";
            else if (!sua) lblGoiY.Text = "Đơn này do nhân viên khác tạo: bạn không có quyền sửa / hủy.";
            else lblGoiY.Text = "Đơn chưa thanh toán: có thể sửa món, thanh toán hoặc hủy.";
        }

        private void dgvDon_SelectionChanged(object sender, EventArgs e)
        {
            CapNhatNut();
        }

        private void dgvDon_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colTrangThai.Index) return;
            DonBan d = dgvDon.Rows[e.RowIndex].Tag as DonBan;
            if (d == null) return;
            e.CellStyle.ForeColor = Theme.MauTrangThai(d.TrangThai);
            e.CellStyle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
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

        private void btnDatLai_Click(object sender, EventArgs e)
        {
            txtTim.Clear();
            cboTrangThai.SelectedIndex = 0;
            cboNguon.SelectedIndex = 0;
            dtpTu.Checked = false;
            dtpDen.Checked = false;
            Tai();
        }

        private void dgvDon_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) btnXem.PerformClick();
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

        private void btnMoDon_Click(object sender, EventArgs e)
        {
            DonBan d = DonChon();
            if (!SuaDuoc(d)) return;
            Action<long> h = YeuCauMoDon;
            if (h != null) h(d.Id);
        }

        private void btnHuyDon_Click(object sender, EventArgs e)
        {
            DonBan d = DonChon();
            if (!SuaDuoc(d)) return;
            using (FormNhapLyDo f = new FormNhapLyDo("Hủy đơn #" + d.Id, "Chỉ hủy được đơn chưa thanh toán. Đơn đã hủy không thể mở lại."))
            {
                if (f.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    DonHangBUS.Huy(d.Id, PhienLamViec.HienTai, f.LyDo);
                }
                catch (Exception ex)
                {
                    UiHelper.Loi(this, ex.Message);
                }
            }
            Tai();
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
