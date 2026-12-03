using Highlands.BUS;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using HighlandsBanHang.Data;
using HighlandsBanHang.Models;
using HighlandsBanHang.Services;

namespace HighlandsBanHang.Forms
{
    // Đơn online do phân hệ Khách hàng tạo (bảng don_ban, nguon = ONLINE). Nhân viên: xác nhận -> thu tiền & hoàn thành, hoặc hủy.
    // Trạng thái: Chờ xác nhận -> Đã xác nhận -> Hoàn thành | Đã hủy (không có "Đang pha chế").
    // Phân hệ Khách hàng đọc cùng cột trang_thai nên trạng thái luôn đồng bộ; doanh thu chỉ ghi một lần lúc Hoàn thành.
    public partial class FormDonOnline : Form, ITrangNoiDung
    {
        private string locTrangThai;       // null = tất cả
        private List<DonBan> ds = new List<DonBan>();
        private string dauVan;
        private bool dangKiemTra;
        private DonBan dangXem;

        public FormDonOnline()
        {
            InitializeComponent();
            pnlChiTiet.SizeChanged += (s, e) => CanNutChiTiet();
            CanNutChiTiet();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            UiHelper.KieuBang(dgvDon);
            UiHelper.KieuBang(dgvDong);
            dgvDong.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvDong.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvDong.RowTemplate.MinimumHeight = 40;
            UiHelper.BoGocPanel(pnlDanhSach, 16);
            UiHelper.BoGocPanel(pnlChiTiet, 16);
            dgvDon.CellFormatting += dgvDon_CellFormatting;
            DatPill(btnLocTatCa);
        }

        private void CanNutChiTiet()
        {
            int width = pnlChiTiet.ClientSize.Width - 170;
            if (width < 80) return;
            btnXacNhan.SetBounds(150, btnXacNhan.Top, width, btnXacNhan.Height);
            btnHoanThanh.SetBounds(150, btnHoanThanh.Top, width, btnHoanThanh.Height);
        }

        private void FormDonOnline_Load(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            Tai();
        }

        private void FormDonOnline_VisibleChanged(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            tmrLam.Enabled = Visible;
        }

        // ================= DANH SÁCH =================

        private void DatPill(NutBam chon)
        {
            foreach (NutBam b in new[] { btnLocTatCa, btnLocCho, btnLocDaXn, btnLocHoanThanh, btnLocHuy })
                b.Kieu = b == chon ? KieuNut.PillChon : KieuNut.Pill;
        }

        private void btnLoc_Click(object sender, EventArgs e)
        {
            NutBam b = (NutBam)sender;
            if (b == btnLocCho) locTrangThai = TrangThai.ChoXacNhan;
            else if (b == btnLocDaXn) locTrangThai = TrangThai.DaXacNhan;
            else if (b == btnLocHoanThanh) locTrangThai = TrangThai.HoanThanh;
            else if (b == btnLocHuy) locTrangThai = TrangThai.DaHuy;
            else locTrangThai = null;
            DatPill(b);
            Tai();
        }

        private static int UuTien(string tt)
        {
            if (tt == TrangThai.ChoXacNhan) return 0;
            if (tt == TrangThai.DaXacNhan) return 1;
            return 2;
        }

        private void Tai()
        {
            long? giu = dangXem != null ? (long?)dangXem.Id : null;
            try
            {
                DonLoc loc = new DonLoc();
                loc.Nguon = Nguon.Online;
                loc.TrangThai = locTrangThai;
                loc.ToiDa = 300;
                ds = DonHangBUS.TimDon(loc);
                dauVan = DonHangBUS.DauVanDonOnline();
            }
            catch (Exception ex)
            {
                UiHelper.Loi(this, "Không tải được đơn online:\n" + ex.Message);
                return;
            }
            // đơn cần xử lý lên đầu, trong cùng nhóm thì cũ trước (đặt trước phục vụ trước)
            if (locTrangThai == null)
            {
                ds.Sort((a, b) =>
                {
                    int c = UuTien(a.TrangThai).CompareTo(UuTien(b.TrangThai));
                    if (c != 0) return c;
                    return UuTien(a.TrangThai) < 2 ? a.NgayTao.CompareTo(b.NgayTao) : b.NgayTao.CompareTo(a.NgayTao);
                });
            }

            dgvDon.SuspendLayout();
            dgvDon.Rows.Clear();
            int chon = -1, soCho = 0;
            foreach (DonBan d in ds)
            {
                if (d.TrangThai == TrangThai.ChoXacNhan) soCho++;
                int i = dgvDon.Rows.Add("#" + d.Id, d.NgayTao.ToString("HH:mm dd/MM"), d.TenKhach ?? "—", Theme.Tien(d.TongTien), TrangThai.Ten(d.TrangThai));
                dgvDon.Rows[i].Tag = d;
                if (giu != null && d.Id == giu.Value) chon = i;
            }
            dgvDon.ResumeLayout();
            lblDem.Text = ds.Count + " đơn" + (soCho > 0 && locTrangThai == null ? "  ·  " + soCho + " chờ xác nhận" : "");
            if (dgvDon.Rows.Count > 0)
            {
                int i = chon >= 0 ? chon : -1;
                if (i >= 0)
                {
                    dgvDon.CurrentCell = dgvDon.Rows[i].Cells[0];
                    dgvDon.Rows[i].Selected = true;
                }
                else
                {
                    dgvDon.ClearSelection();
                    dgvDon.CurrentCell = null;
                }
            }
            HienChiTiet();
        }

        private void dgvDon_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colTrangThai.Index) return;
            DonBan d = dgvDon.Rows[e.RowIndex].Tag as DonBan;
            if (d == null) return;
            e.CellStyle.ForeColor = Theme.MauTrangThai(d.TrangThai);
            e.CellStyle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        }

        private void dgvDon_SelectionChanged(object sender, EventArgs e)
        {
            HienChiTiet();
        }

        // ================= CHI TIẾT =================

        private void HienChiTiet()
        {
            DonBan chon = dgvDon.CurrentRow != null && dgvDon.CurrentRow.Selected ? dgvDon.CurrentRow.Tag as DonBan : null;
            if (chon == null)
            {
                dangXem = null;
                lblTrong.Visible = true;
                return;
            }
            DonBan d;
            try
            {
                d = DonHangBUS.LayChiTiet(chon.Id);
            }
            catch (Exception ex)
            {
                UiHelper.Loi(this, "Không tải được chi tiết đơn:\n" + ex.Message);
                return;
            }
            if (d == null) { lblTrong.Visible = true; return; }
            dangXem = d;
            lblTrong.Visible = false;

            lblMa.Text = "Đơn online #" + d.Id;
            lblTrangThai.Text = TrangThai.Ten(d.TrangThai);
            lblTrangThai.BackColor = Theme.MauTrangThai(d.TrangThai);

            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.AppendLine("Khách hàng: " + (d.TenKhach ?? "—"));
            sb.AppendLine("Điện thoại: " + (d.SoDienThoai ?? "—"));
            sb.AppendLine("Địa chỉ: " + (string.IsNullOrWhiteSpace(d.DiaChi) ? "—" : d.DiaChi));
            sb.AppendLine("Đặt lúc: " + d.NgayTao.ToString("HH:mm dd/MM/yyyy") + (string.IsNullOrEmpty(d.MaNgoai) ? "" : "  ·  Mã KH: " + (d.MaNgoai.Length > 12 ? d.MaNgoai.Substring(0, 12) + "…" : d.MaNgoai)));
            if (!string.IsNullOrWhiteSpace(d.GhiChu)) sb.Append("Ghi chú: " + d.GhiChu);
            lblKhach.Text = sb.ToString().TrimEnd();

            dgvDong.Rows.Clear();
            foreach (DongDon x in d.Dong)
            {
                string mo = x.MoTa();
                dgvDong.Rows.Add(x.TenSanPham + (mo.Length > 0 ? "\n" + mo : ""), x.SoLuong, Theme.Tien(x.ThanhTien));
            }
            lblTamTinh.Text = Theme.Tien(d.TamTinh);
            lblGiam.Text = d.GiamGia > 0 ? "-" + Theme.Tien(d.GiamGia) : "0đ";
            lblTong.Text = Theme.Tien(d.TongTien);

            string gc = "";
            if (d.TrangThai == TrangThai.HoanThanh)
                gc = "Đã thu " + DonHangBUS.TenPhuongThuc(d.PhuongThuc) + " lúc " + (d.NgayThanhToan != null ? d.NgayThanhToan.Value.ToString("HH:mm dd/MM") : "—")
                    + (d.TienThoi != null ? "  ·  tiền thừa " + Theme.Tien(d.TienThoi.Value) : "");
            else if (d.TrangThai == TrangThai.DaHuy)
                gc = "Đã hủy" + (string.IsNullOrWhiteSpace(d.LyDoHuy) ? "" : ": " + d.LyDoHuy);
            else if (d.TrangThai == TrangThai.DaXacNhan)
                gc = "Giao xong và nhận tiền rồi bấm \"Thu tiền & hoàn thành\". Chưa thu tiền thì chưa tính doanh thu.";
            if ((d.TrangThai == TrangThai.ChoXacNhan || d.TrangThai == TrangThai.DaXacNhan) && !string.IsNullOrEmpty(d.PhuongThuc))
                gc = "Khách chọn: " + DonHangBUS.TenPhuongThuc(d.PhuongThuc) + ". Chưa thu tiền. " + gc;
            lblGhiChu.Text = gc;

            bool cho = d.TrangThai == TrangThai.ChoXacNhan, daXn = d.TrangThai == TrangThai.DaXacNhan;
            btnXacNhan.Visible = cho;
            btnHoanThanh.Visible = daXn;
            btnHuyDon.Visible = cho || daXn;
            btnInLai.Visible = d.TrangThai == TrangThai.HoanThanh && PhienLamViec.Co(Quyen.InHoaDon);
        }

        // ================= THAO TÁC =================

        private void XuLy(Action viec)
        {
            try
            {
                viec();
            }
            catch (DonKhongHopLeException ex)
            {
                UiHelper.Loi(this, ex.Message);
            }
            catch (Exception ex)
            {
                UiHelper.Loi(this, "Không thực hiện được: " + ex.Message);
            }
            Tai();
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            DonBan d = dangXem;
            if (d == null) return;
            XuLy(() => DonHangBUS.XacNhanOnline(d.Id, PhienLamViec.HienTai));
        }

        private void btnHuyDon_Click(object sender, EventArgs e)
        {
            DonBan d = dangXem;
            if (d == null) return;
            using (FormNhapLyDo f = new FormNhapLyDo("Hủy đơn online #" + d.Id, "Khách hàng sẽ thấy đơn chuyển sang \"Đã hủy\"."))
            {
                if (f.ShowDialog(this) != DialogResult.OK) return;
                string ly = f.LyDo;
                XuLy(() => DonHangBUS.HuyOnline(d.Id, PhienLamViec.HienTai, ly));
            }
        }

        private void btnHoanThanh_Click(object sender, EventArgs e)
        {
            DonBan d = dangXem;
            if (d == null) return;
            NhanVien nv = PhienLamViec.HienTai;
            long id = d.Id;
            bool xong = false;
            using (FormThanhToan f = new FormThanhToan(d.TamTinh, d.GiamGia, d.TenKhuyenMai, "Thu tiền đơn online #" + id,
                (pt, khach) => DonHangBUS.HoanThanhOnline(id, nv, pt, khach), d.PhuongThuc))
            {
                DialogResult kq = f.ShowDialog(this);
                xong = kq == DialogResult.OK;
            }
            Tai();
            if (xong)
            {
                try { FormBanHang.HienHoaDon(id, false); }
                catch (Exception ex) { UiHelper.Loi(this, "Đã thu tiền nhưng không mở được hóa đơn: " + ex.Message); }
            }
        }

        private void btnInLai_Click(object sender, EventArgs e)
        {
            if (dangXem == null) return;
            try { FormBanHang.HienHoaDon(dangXem.Id, true); }
            catch (Exception ex) { UiHelper.Loi(this, "Không mở được hóa đơn: " + ex.Message); }
        }

        // ================= TỰ LÀM MỚI =================

        private async void tmrLam_Tick(object sender, EventArgs e)
        {
            if (dangKiemTra || !Visible || IsDisposed) return;
            dangKiemTra = true;
            try
            {
                string moi = await Task.Run(() => DonHangBUS.DauVanDonOnline());
                if (!IsDisposed && moi != dauVan) Tai();
            }
            catch
            {
                // mất kết nối tạm thời
            }
            finally
            {
                dangKiemTra = false;
            }
        }

        // ---- ITrangNoiDung ----
        public void LamMoi() { Tai(); }
        public bool ChoPhepRoi(string lyDo) { return true; }
        public bool XuLyPhim(Keys phim) { return false; }
    }
}
