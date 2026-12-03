using System.Data;
using HighlandsWinForms.Data;
using HighlandsWinForms.Models;

namespace HighlandsWinForms.Forms
{
    // Trang "Quản lý Khuyến mãi" (index.html bên Java)
    public partial class FormQuanLyKhuyenMai : Form
    {
        public FormQuanLyKhuyenMai()
        {
            InitializeComponent();
            NutKieu.Ap(btnThem, KieuNut.Chinh);
            TheBoGoc.Ap(cardDau, 12);
            TheBoGoc.Ap(cardTim, 12);
            TheBoGoc.Ap(cardBang, 10);
        }

        private void FormQuanLyKhuyenMai_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;
            Theme.GanTieuDe(dgv, pnlHd);
            Theme.CanCot(colTrangThai, DataGridViewContentAlignment.MiddleCenter);
            Theme.CanCot(colThaoTac, DataGridViewContentAlignment.MiddleCenter);
            LamMoi();
        }

        // Nạp lại bảng từ DB (có lọc theo ô tìm kiếm)
        private void LamMoi()
        {
            try
            {
                DataTable dt = KhuyenMaiDAL.LayDanhSach(txtTim.Text);
                dgv.DataSource = dt;
                dgv.ClearSelection();
                lblTrong.Visible = dt.Rows.Count == 0;
            }
            catch (Exception ex)
            {
                tbThongBao.Hien(ex.Message, false);
            }
        }

        // ----- Tìm kiếm (chờ 250ms sau khi gõ xong, như bản Java) -----
        private void txtTim_TextChanged(object sender, EventArgs e)
        {
            tmrTim.Stop();
            tmrTim.Start();
        }

        private void tmrTim_Tick(object sender, EventArgs e)
        {
            tmrTim.Stop();
            LamMoi();
        }

        // ----- Thêm / Sửa / Xóa -----
        private void btnThem_Click(object sender, EventArgs e)
        {
            using (FormThemSuaKhuyenMai f = new FormThemSuaKhuyenMai(null))
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                {
                    tbThongBao.Hien("Đã thêm khuyến mãi", true);
                    LamMoi();
                }
            }
        }

        private void Sua(DataRowView r)
        {
            using (FormThemSuaKhuyenMai f = new FormThemSuaKhuyenMai(TuDong(r)))
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                {
                    tbThongBao.Hien("Đã cập nhật khuyến mãi", true);
                    LamMoi();
                }
            }
        }

        private void Xoa(DataRowView r)
        {
            string ten = Convert.ToString(r["ten"]);
            if (MessageBox.Show("Xóa khuyến mãi \"" + ten + "\"?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                KhuyenMaiDAL.Xoa(Convert.ToInt64(r["id"]));
                tbThongBao.Hien("Đã xóa khuyến mãi", true);
                LamMoi();
            }
            catch (Exception ex)
            {
                tbThongBao.Hien(ex.Message, false);
            }
        }

        private static KhuyenMai TuDong(DataRowView r)
        {
            KhuyenMai k = new KhuyenMai();
            k.Id = Convert.ToInt64(r["id"]);
            k.Ten = Convert.ToString(r["ten"]);
            k.Ma = UiHelper.Chuoi(r["ma"]);
            k.Loai = UiHelper.Chuoi(r["loai"]);
            k.PhanTramGiam = r["phan_tram_giam"] == DBNull.Value ? 0 : Convert.ToDouble(r["phan_tram_giam"]);
            k.SoTienGiam = r["so_tien_giam"] == DBNull.Value ? (long?)null : Convert.ToInt64(r["so_tien_giam"]);
            k.DonToiThieu = r["don_toi_thieu"] == DBNull.Value ? (long?)null : Convert.ToInt64(r["don_toi_thieu"]);
            k.NgayBatDau = r["ngay_bat_dau"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["ngay_bat_dau"]);
            k.NgayKetThuc = r["ngay_ket_thuc"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["ngay_ket_thuc"]);
            k.HinhAnh = UiHelper.Chuoi(r["hinh_anh"]);
            return k;
        }

        // ----- Trạng thái theo ngày: Sắp diễn ra / Đã kết thúc / Đang áp dụng -----
        private static void TrangThai(DataRowView r, out string chu, out Color nen, out Color mau)
        {
            DateTime hom = DateTime.Today;
            if (r["ngay_bat_dau"] != DBNull.Value && hom < Convert.ToDateTime(r["ngay_bat_dau"]))
            {
                chu = "Sắp diễn ra"; nen = Color.FromArgb(254, 243, 199); mau = Color.FromArgb(180, 83, 9);
            }
            else if (r["ngay_ket_thuc"] != DBNull.Value && hom > Convert.ToDateTime(r["ngay_ket_thuc"]))
            {
                chu = "Đã kết thúc"; nen = Color.FromArgb(229, 231, 235); mau = Theme.Muted;
            }
            else
            {
                chu = "Đang áp dụng"; nen = Color.FromArgb(220, 252, 231); mau = Color.FromArgb(21, 128, 61);
            }
        }

        // ----- Điền chữ cho các cột tính toán -----
        private void dgv_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataRowView r = dgv.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (r == null) return;
            string cot = dgv.Columns[e.ColumnIndex].Name;

            if (cot == "colGiam")
            {
                if (UiHelper.Chuoi(r["loai"]) == "GIAM_TIEN") e.Value = Theme.Tien(r["so_tien_giam"]);
                else e.Value = Convert.ToDouble(r["phan_tram_giam"]).ToString("0.##", Theme.Vi) + "%";
                e.FormattingApplied = true;
            }
            else if (cot == "colToiThieu")
            {
                bool co = r["don_toi_thieu"] != DBNull.Value && Convert.ToInt64(r["don_toi_thieu"]) != 0;
                e.Value = co ? Theme.Tien(r["don_toi_thieu"]) : "-";
                e.FormattingApplied = true;
            }
            else if (cot == "colMa")
            {
                string ma = UiHelper.Chuoi(r["ma"]);
                e.Value = ma == "" ? "-" : ma;
                e.FormattingApplied = true;
            }
            else if (cot == "colBatDau" || cot == "colKetThuc")
            {
                object v = r[cot == "colBatDau" ? "ngay_bat_dau" : "ngay_ket_thuc"];
                e.Value = v == DBNull.Value ? "-" : Convert.ToDateTime(v).ToString("yyyy-MM-dd");
                e.FormattingApplied = true;
            }
        }

        // ----- Vẽ ảnh, badge trạng thái, 2 icon sửa/xóa -----
        private void dgv_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            DataRowView r = dgv.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (r == null) return;
            string cot = dgv.Columns[e.ColumnIndex].Name;
            if (cot != "colAnh" && cot != "colTrangThai" && cot != "colThaoTac") return;

            e.Paint(e.ClipBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border
                | DataGridViewPaintParts.SelectionBackground);

            if (cot == "colAnh")
            {
                Rectangle o = new Rectangle(e.CellBounds.X + 8, e.CellBounds.Y + (e.CellBounds.Height - 48) / 2, 48, 48);
                Theme.VeThumb(e.Graphics, o, UiHelper.Chuoi(r["hinh_anh"]), dgv);
            }
            else if (cot == "colTrangThai")
            {
                string chu; Color nen, mau;
                TrangThai(r, out chu, out nen, out mau);
                Theme.VeBadge(e.Graphics, e.CellBounds, chu, nen, mau, true);
            }
            else
            {
                Theme.VeIconSua(e.Graphics, Theme.RectIcon(e.CellBounds, 0));
                Theme.VeIconXoa(e.Graphics, Theme.RectIcon(e.CellBounds, 1));
            }
            e.Handled = true;
        }

        // Bấm vào icon trong cột "Thao tác"
        private void dgv_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || dgv.Columns[e.ColumnIndex].Name != "colThaoTac") return;
            DataRowView r = dgv.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (r == null) return;
            Rectangle o = new Rectangle(0, 0, dgv.Columns[e.ColumnIndex].Width, dgv.Rows[e.RowIndex].Height);
            Rectangle sua = Rectangle.Inflate(Theme.RectIcon(o, 0), 4, 4);
            Rectangle xoa = Rectangle.Inflate(Theme.RectIcon(o, 1), 4, 4);
            if (sua.Contains(e.Location)) Sua(r);
            else if (xoa.Contains(e.Location)) Xoa(r);
        }

        // Con trỏ hình bàn tay khi rê lên icon
        private void dgv_CellMouseMove(object sender, DataGridViewCellMouseEventArgs e)
        {
            bool tren = false;
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && dgv.Columns[e.ColumnIndex].Name == "colThaoTac")
            {
                Rectangle o = new Rectangle(0, 0, dgv.Columns[e.ColumnIndex].Width, dgv.Rows[e.RowIndex].Height);
                tren = Rectangle.Inflate(Theme.RectIcon(o, 0), 4, 4).Contains(e.Location)
                    || Rectangle.Inflate(Theme.RectIcon(o, 1), 4, 4).Contains(e.Location);
            }
            dgv.Cursor = tren ? Cursors.Hand : Cursors.Default;
        }
    }
}
