using System.Data;
using System.Drawing.Drawing2D;
using HighlandsWinForms.Data;

namespace HighlandsWinForms.Forms
{
    // Trang "Thống kê" (thong-ke.html bên Java)
    public partial class FormThongKe : Form
    {
        private long soLuongLonNhat = 1;

        public FormThongKe()
        {
            InitializeComponent();
            NutKieu.Ap(btnXem, KieuNut.Chinh);
            TheBoGoc.Ap(cardRange, 12);
            TheBoGoc.Ap(cardKpiDoanhThu, 12);
            TheBoGoc.Ap(cardDt, 10);
            TheBoGoc.Ap(cardBc, 10);
        }

        private void FormThongKe_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;
            Theme.GanTieuDe(dgvDoanhThu, pnlHdDt);
            Theme.GanTieuDe(dgvBanChay, pnlHdBc);
            Theme.CanCot(colTien, DataGridViewContentAlignment.MiddleRight);
            Theme.CanCot(colSoLuong, DataGridViewContentAlignment.MiddleRight);
            Theme.CanCot(colDoanhThu, DataGridViewContentAlignment.MiddleRight);

            // Mặc định 30 ngày gần nhất, như bản Java
            dtpDen.Value = DateTime.Today;
            dtpTu.Value = DateTime.Today.AddDays(-30);
            Xem();
        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            Xem();
        }

        private static long Tong(DataTable dt)
        {
            long t = 0;
            foreach (DataRow r in dt.Rows) t += Convert.ToInt64(r["tien"]);
            return t;
        }

        private void Xem()
        {
            tbThongBao.An();
            DateTime tu = dtpTu.Value.Date, den = dtpDen.Value.Date;
            if (tu > den)
            {
                tbThongBao.Hien("Từ ngày phải trước hoặc bằng đến ngày", false);
                return;
            }
            try
            {
                DataTable dt = ThongKeDAL.DoanhThu(tu, den);
                DataTable bc = ThongKeDAL.BanChay(tu, den, 5);

                long tongDt = Tong(dt);
                lblDoanhThu.Text = Theme.So(tongDt);

                soLuongLonNhat = 1;
                foreach (DataRow r in bc.Rows) soLuongLonNhat = Math.Max(soLuongLonNhat, Convert.ToInt64(r["so_luong"]));

                dgvDoanhThu.DataSource = dt;
                dgvBanChay.DataSource = bc;
                dgvDoanhThu.ClearSelection();
                dgvBanChay.ClearSelection();

                lblTrongDt.Visible = dt.Rows.Count == 0;
                lblTrongBc.Visible = bc.Rows.Count == 0;
            }
            catch (Exception ex)
            {
                tbThongBao.Hien(ex.Message, false);
            }
        }

        // Bảng doanh thu: cột ngày + cột tiền
        private void dgvBang_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null || e.Value == DBNull.Value) return;
            DataGridView g = (DataGridView)sender;
            string p = g.Columns[e.ColumnIndex].DataPropertyName;
            if (p == "ngay")
            {
                e.Value = Convert.ToDateTime(e.Value).ToString("yyyy-MM-dd");
                e.FormattingApplied = true;
            }
            else if (p == "tien")
            {
                e.Value = Theme.So(e.Value);
                e.FormattingApplied = true;
            }
        }

        // Bảng bán chạy: số thứ tự, số lượng, doanh thu
        private void dgvBanChay_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            string cot = dgvBanChay.Columns[e.ColumnIndex].Name;
            if (cot == "colStt")
            {
                e.Value = (e.RowIndex + 1).ToString();
                e.FormattingApplied = true;
            }
            else if ((cot == "colSoLuong" || cot == "colDoanhThu") && e.Value != null && e.Value != DBNull.Value)
            {
                e.Value = Theme.So(e.Value);
                e.FormattingApplied = true;
            }
        }

        // Thanh đỏ thể hiện số lượng so với món bán nhiều nhất (div.bar)
        private void dgvBanChay_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || dgvBanChay.Columns[e.ColumnIndex].Name != "colThanh") return;
            DataRowView r = dgvBanChay.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (r == null) return;

            e.Paint(e.ClipBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border
                | DataGridViewPaintParts.SelectionBackground);

            long sl = Convert.ToInt64(r["so_luong"]);
            int rong = Math.Max(2, (int)((e.CellBounds.Width - 32) * sl / (double)soLuongLonNhat));
            Rectangle thanh = new Rectangle(e.CellBounds.X + 16, e.CellBounds.Y + (e.CellBounds.Height - 8) / 2, rong, 8);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath p = Theme.BoGoc(thanh, 4))
            using (SolidBrush b = new SolidBrush(Theme.Brand))
            {
                e.Graphics.FillPath(b, p);
            }
            e.Handled = true;
        }
    }
}
