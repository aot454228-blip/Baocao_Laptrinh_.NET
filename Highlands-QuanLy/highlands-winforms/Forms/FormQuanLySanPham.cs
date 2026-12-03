using System.Data;
using HighlandsWinForms.Data;

namespace HighlandsWinForms.Forms
{
    // Trang "Sản phẩm & Menu" (san-pham.html bên Java): 3 tab Sản phẩm / Danh mục / Topping
    public partial class FormQuanLySanPham : Form
    {
        private const int SoDongMoiTrang = 10;

        private KieuMuc tab = KieuMuc.SanPham;
        private DataTable dsHienTai = new DataTable();
        private readonly HashSet<long> hotIds = new HashSet<long>();
        private int trang = 1;
        private bool dangNap = false;

        public FormQuanLySanPham()
        {
            InitializeComponent();
            NutKieu.Ap(btnTabTp, KieuNut.Thuong);
            NutKieu.Ap(btnTabDm, KieuNut.Thuong);
            NutKieu.Ap(btnTabSp, KieuNut.PillChon);
            NutKieu.Ap(btnThem, KieuNut.Chinh);
            NutKieu.Ap(btnSau, KieuNut.Thuong);
            NutKieu.Ap(btnTruoc, KieuNut.Thuong);
            TheBoGoc.Ap(cardDau, 12);
            TheBoGoc.Ap(cardTim, 12);
            TheBoGoc.Ap(cardBang, 10);
        }

        private void FormQuanLySanPham_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;
            Theme.GanTieuDe(dgv, pnlHd);
            Theme.CanCot(colHot, DataGridViewContentAlignment.MiddleCenter);
            Theme.CanCot(colThaoTac, DataGridViewContentAlignment.MiddleCenter);
            Theme.CanCot(colGia, DataGridViewContentAlignment.MiddleLeft);
            TaiHot();
            ChonTab(KieuMuc.SanPham);
        }

        // Top 5 bán chạy 30 ngày gần nhất -> hiện nhãn "Hot"
        private void TaiHot()
        {
            hotIds.Clear();
            try
            {
                DataTable bc = ThongKeDAL.BanChay(DateTime.Today.AddDays(-30), DateTime.Today, 5);
                foreach (DataRow r in bc.Rows) hotIds.Add(Convert.ToInt64(r["id"]));
            }
            catch
            {
                // không có dữ liệu thống kê thì thôi, không hiện nhãn Hot
            }
        }

        // ----- Chuyển tab -----
        private void ChonTab(KieuMuc k)
        {
            tab = k;
            trang = 1;
            dangNap = true;
            txtTim.Clear();
            dangNap = false;

            NutKieu.Ap(btnTabSp, k == KieuMuc.SanPham ? KieuNut.PillChon : KieuNut.Pill);
            NutKieu.Ap(btnTabDm, k == KieuMuc.DanhMuc ? KieuNut.PillChon : KieuNut.Pill);
            NutKieu.Ap(btnTabTp, k == KieuMuc.Topping ? KieuNut.PillChon : KieuNut.Pill);

            lblTieuDe.Text = k == KieuMuc.SanPham ? "Quản lý sản phẩm" : k == KieuMuc.DanhMuc ? "Quản lý Danh mục" : "Quản lý Topping";
            btnThem.Text = k == KieuMuc.SanPham ? "+ Thêm Sản phẩm mới" : k == KieuMuc.DanhMuc ? "+ Thêm danh mục" : "+ Thêm topping";
            cardTim.Visible = spcB.Visible = k == KieuMuc.SanPham;

            // Cột nào hiện ở tab nào
            colAnh.Visible = k != KieuMuc.DanhMuc;
            colDanhMuc.Visible = k == KieuMuc.SanPham;
            colGia.Visible = k != KieuMuc.DanhMuc;
            colHot.Visible = k == KieuMuc.SanPham;
            lblHdTen.Text = k == KieuMuc.SanPham ? "TÊN MÓN" : k == KieuMuc.DanhMuc ? "TÊN DANH MỤC" : "TÊN TOPPING";

            TaiLoc();
            LamMoi();
        }

        private void btnTabSp_Click(object sender, EventArgs e) { ChonTab(KieuMuc.SanPham); }
        private void btnTabDm_Click(object sender, EventArgs e) { ChonTab(KieuMuc.DanhMuc); }
        private void btnTabTp_Click(object sender, EventArgs e) { ChonTab(KieuMuc.Topping); }

        // Ô lọc danh mục (có dòng "Tất cả danh mục")
        private void TaiLoc()
        {
            try
            {
                long dangChon = cboLoc.SelectedValue == null ? 0 : Convert.ToInt64(cboLoc.SelectedValue);
                DataTable dm = DanhMucDAL.LayTatCa();
                DataRow dong = dm.NewRow();
                dong["id"] = 0L;
                dong["ten"] = "Tất cả danh mục";
                dm.Rows.InsertAt(dong, 0);
                dangNap = true;
                cboLoc.DisplayMember = "ten";
                cboLoc.ValueMember = "id";
                cboLoc.DataSource = dm;
                cboLoc.SelectedValue = dangChon;
                if (cboLoc.SelectedIndex < 0 && cboLoc.Items.Count > 0) cboLoc.SelectedIndex = 0;
                dangNap = false;
            }
            catch (Exception ex)
            {
                dangNap = false;
                tbThongBao.Hien(ex.Message, false);
            }
        }

        // ----- Nạp dữ liệu từ DB -----
        private void LamMoi()
        {
            try
            {
                DataTable nguon;
                if (tab == KieuMuc.SanPham)
                {
                    long? dm = null;
                    if (cboLoc.SelectedValue != null && Convert.ToInt64(cboLoc.SelectedValue) > 0)
                    {
                        dm = Convert.ToInt64(cboLoc.SelectedValue);
                    }
                    nguon = SanPhamDAL.LayDanhSach(txtTim.Text, dm);
                }
                else if (tab == KieuMuc.DanhMuc)
                {
                    nguon = DanhMucDAL.LayTatCa();
                }
                else
                {
                    nguon = ToppingDAL.LayTatCa();
                }
                dsHienTai = ChuanHoa(nguon);
                HienTrang();
            }
            catch (Exception ex)
            {
                tbThongBao.Hien(ex.Message, false);
            }
        }

        // Đưa 3 loại dữ liệu về cùng một bộ cột để dùng chung một bảng
        private static DataTable ChuanHoa(DataTable nguon)
        {
            DataTable kq = new DataTable();
            kq.Columns.Add("id", typeof(long));
            kq.Columns.Add("ten", typeof(string));
            kq.Columns.Add("gia", typeof(long));
            kq.Columns.Add("danh_muc", typeof(string));
            kq.Columns.Add("danh_muc_id", typeof(long));
            kq.Columns.Add("hinh_anh", typeof(string));
            foreach (DataRow r in nguon.Rows)
            {
                DataRow n = kq.NewRow();
                foreach (DataColumn c in kq.Columns)
                {
                    n[c.ColumnName] = nguon.Columns.Contains(c.ColumnName) ? r[c.ColumnName] : DBNull.Value;
                }
                kq.Rows.Add(n);
            }
            return kq;
        }

        // Hiện 10 dòng của trang hiện tại
        private void HienTrang()
        {
            int tong = Math.Max(1, (int)Math.Ceiling(dsHienTai.Rows.Count / (double)SoDongMoiTrang));
            if (trang > tong) trang = tong;

            DataTable p = dsHienTai.Clone();
            int dau = (trang - 1) * SoDongMoiTrang;
            int cuoi = Math.Min(dsHienTai.Rows.Count, trang * SoDongMoiTrang);
            for (int i = dau; i < cuoi; i++) p.ImportRow(dsHienTai.Rows[i]);

            dgv.DataSource = p;
            dgv.ClearSelection();

            string ten = tab == KieuMuc.SanPham ? "sản phẩm" : tab == KieuMuc.DanhMuc ? "danh mục" : "topping";
            lblTrong.Text = "Chưa có " + ten + " nào";
            lblTrong.Visible = dsHienTai.Rows.Count == 0;
            pnlPager.Visible = tong > 1;
            lblTrang.Text = "Trang " + trang + " / " + tong;
            btnTruoc.Enabled = trang > 1;
            btnSau.Enabled = trang < tong;
        }

        private void btnTruoc_Click(object sender, EventArgs e) { trang--; HienTrang(); }
        private void btnSau_Click(object sender, EventArgs e) { trang++; HienTrang(); }

        // ----- Tìm kiếm / lọc -----
        private void txtTim_TextChanged(object sender, EventArgs e)
        {
            if (dangNap) return;
            tmrTim.Stop();
            tmrTim.Start();
        }

        private void tmrTim_Tick(object sender, EventArgs e)
        {
            tmrTim.Stop();
            trang = 1;
            LamMoi();
        }

        private void cboLoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangNap) return;
            trang = 1;
            LamMoi();
        }

        // ----- Thêm / Sửa / Xóa -----
        private string TenMuc()
        {
            return tab == KieuMuc.SanPham ? "sản phẩm" : tab == KieuMuc.DanhMuc ? "danh mục" : "topping";
        }

        private void SauKhiDoi(string thongBao)
        {
            tbThongBao.Hien(thongBao, true);
            if (tab == KieuMuc.DanhMuc) TaiLoc();
            LamMoi();
        }

        // Mỗi chức năng một form riêng: thêm/sửa sản phẩm, danh mục, topping
        private Form TaoFormThemSua(DataRowView dong)
        {
            if (tab == KieuMuc.SanPham) return new FormThemSuaSanPham(dong);
            if (tab == KieuMuc.DanhMuc) return new FormThemSuaDanhMuc(dong);
            return new FormThemSuaTopping(dong);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            using (Form f = TaoFormThemSua(null))
            {
                if (f.ShowDialog(this) == DialogResult.OK) SauKhiDoi("Đã thêm");
            }
        }

        private void Sua(DataRowView r)
        {
            using (Form f = TaoFormThemSua(r))
            {
                if (f.ShowDialog(this) == DialogResult.OK) SauKhiDoi("Đã cập nhật");
            }
        }

        private void Xoa(DataRowView r)
        {
            string ten = UiHelper.Chuoi(r["ten"]);
            if (MessageBox.Show("Xóa " + TenMuc() + " \"" + ten + "\"?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                long id = Convert.ToInt64(r["id"]);
                if (tab == KieuMuc.SanPham) SanPhamDAL.Xoa(id);
                else if (tab == KieuMuc.DanhMuc) DanhMucDAL.Xoa(id);
                else ToppingDAL.Xoa(id);
                SauKhiDoi("Đã xóa");
            }
            catch (Exception ex)
            {
                tbThongBao.Hien(ex.Message, false);
            }
        }

        // ----- Điền chữ cho cột Giá -----
        private void dgv_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || dgv.Columns[e.ColumnIndex].Name != "colGia") return;
            e.Value = Theme.Tien(e.Value);
            e.FormattingApplied = true;
        }

        // ----- Vẽ ảnh, badge danh mục, nhãn Hot, icon sửa/xóa -----
        private void dgv_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            DataRowView r = dgv.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (r == null) return;
            string cot = dgv.Columns[e.ColumnIndex].Name;
            if (cot != "colAnh" && cot != "colDanhMuc" && cot != "colHot" && cot != "colThaoTac") return;

            e.Paint(e.ClipBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border
                | DataGridViewPaintParts.SelectionBackground);

            if (cot == "colAnh")
            {
                Rectangle o = new Rectangle(e.CellBounds.X + 8, e.CellBounds.Y + (e.CellBounds.Height - 48) / 2, 48, 48);
                Theme.VeThumb(e.Graphics, o, UiHelper.Chuoi(r["hinh_anh"]), dgv);
            }
            else if (cot == "colDanhMuc")
            {
                string ten = UiHelper.Chuoi(r["danh_muc"]);
                long id = r["danh_muc_id"] == DBNull.Value ? 0 : Convert.ToInt64(r["danh_muc_id"]);
                Color[] m = Theme.MauDanhMuc[(int)(id % Theme.MauDanhMuc.Length)];
                Theme.VeBadge(e.Graphics, e.CellBounds, ten == "" ? "-" : ten, m[0], m[1], false);
            }
            else if (cot == "colHot")
            {
                if (hotIds.Contains(Convert.ToInt64(r["id"])))
                {
                    Theme.VeBadge(e.Graphics, e.CellBounds, "Hot", Color.FromArgb(220, 252, 231), Color.FromArgb(21, 128, 61), true);
                }
                else
                {
                    TextRenderer.DrawText(e.Graphics, "-", dgv.DefaultCellStyle.Font, e.CellBounds, Theme.Chu,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }
            }
            else
            {
                Theme.VeIconSua(e.Graphics, Theme.RectIcon(e.CellBounds, 0));
                Theme.VeIconXoa(e.Graphics, Theme.RectIcon(e.CellBounds, 1));
            }
            e.Handled = true;
        }

        private void dgv_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || dgv.Columns[e.ColumnIndex].Name != "colThaoTac") return;
            DataRowView r = dgv.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (r == null) return;
            Rectangle o = new Rectangle(0, 0, dgv.Columns[e.ColumnIndex].Width, dgv.Rows[e.RowIndex].Height);
            if (Rectangle.Inflate(Theme.RectIcon(o, 0), 4, 4).Contains(e.Location)) Sua(r);
            else if (Rectangle.Inflate(Theme.RectIcon(o, 1), 4, 4).Contains(e.Location)) Xoa(r);
        }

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

        // Giữ cụm nút phân trang ở giữa khi đổi cỡ cửa sổ
        private void pnlPager_Resize(object sender, EventArgs e)
        {
            pnlPagerTrong.Left = (pnlPager.Width - pnlPagerTrong.Width) / 2;
        }
    }
}
