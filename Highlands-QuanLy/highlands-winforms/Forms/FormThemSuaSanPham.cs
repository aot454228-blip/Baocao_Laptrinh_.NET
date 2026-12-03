using System.Data;
using HighlandsWinForms.Data;

namespace HighlandsWinForms.Forms
{
    // Hộp thoại Thêm / Sửa SẢN PHẨM (mở từ trang Quản lý sản phẩm, tab Sản phẩm).
    // dong = null là thêm mới; dong có giá trị là sửa dòng đó.
    public partial class FormThemSuaSanPham : Form
    {
        private readonly DataRowView dong;

        public FormThemSuaSanPham(DataRowView dong)
        {
            this.dong = dong;
            InitializeComponent();
            NutKieu.Ap(btnHuy, KieuNut.Thuong);
            NutKieu.Ap(btnLuu, KieuNut.Chinh);
        }

        private void FormThemSuaSanPham_Load(object sender, EventArgs e)
        {
            DataTable dm;
            DataRow trong;

            cboDanhMuc.DisplayMember = "ten";
            cboDanhMuc.ValueMember = "id";
            try
            {
                dm = DanhMucDAL.LayTatCa();
                trong = dm.NewRow();
                trong["id"] = 0L;
                trong["ten"] = "-- Chọn danh mục --";
                dm.Rows.InsertAt(trong, 0);
                cboDanhMuc.DataSource = dm;
            }
            catch (Exception ex)
            {
                lblLoi.Text = ex.Message;
            }

            if (dong == null)
            {
                lblTieuDe.Text = "Thêm Sản phẩm mới";
                btnLuu.Text = "Thêm";
            }
            else
            {
                lblTieuDe.Text = "Sửa sản phẩm (ID " + dong["id"] + ")";
                btnLuu.Text = "Lưu thay đổi";
                txtTen.Text = UiHelper.Chuoi(dong["ten"]);
                txtGia.Text = UiHelper.Chuoi(dong["gia"]);
                txtAnh.Text = UiHelper.Chuoi(dong["hinh_anh"]);
                if (dong["danh_muc_id"] != DBNull.Value)
                {
                    cboDanhMuc.SelectedValue = Convert.ToInt64(dong["danh_muc_id"]);
                }
            }
        }

        private void txtAnh_TextChanged(object sender, EventArgs e)
        {
            khungAnh.DuongDan = txtAnh.Text.Trim();
        }

        // Kiểm tra từng ô trước khi lưu: ô nào sai thì báo đúng ô đó và dừng lại
        private bool KiemTraDauVao()
        {
            long? gia;
            if (txtTen.Text.Trim() == "")
            {
                return UiHelper.LoiO(txtTen, lblLoi, "Vui lòng nhập tên sản phẩm");
            }
            if (txtGia.Text.Trim() == "")
            {
                return UiHelper.LoiO(txtGia, lblLoi, "Vui lòng nhập giá");
            }
            try
            {
                gia = UiHelper.DocSoNguyen(txtGia.Text, "Giá");
            }
            catch (Exception ex)
            {
                return UiHelper.LoiO(txtGia, lblLoi, ex.Message + " (chỉ nhập chữ số, ví dụ 45000)");
            }
            if (gia <= 0)
            {
                return UiHelper.LoiO(txtGia, lblLoi, "Giá sản phẩm phải lớn hơn 0");
            }
            if (gia > 1000000000)
            {
                return UiHelper.LoiO(txtGia, lblLoi, "Giá quá lớn (tối đa 1.000.000.000)");
            }
            if (cboDanhMuc.SelectedValue == null || Convert.ToInt64(cboDanhMuc.SelectedValue) <= 0)
            {
                return UiHelper.LoiO(cboDanhMuc, lblLoi, "Vui lòng chọn danh mục");
            }
            return true;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            long gia;
            long dm;
            lblLoi.Text = "";
            if (!KiemTraDauVao())
            {
                return;
            }
            try
            {
                gia = UiHelper.DocSoNguyen(txtGia.Text, "Giá") ?? 0;
                dm = cboDanhMuc.SelectedValue == null ? 0 : Convert.ToInt64(cboDanhMuc.SelectedValue);
                if (dong == null) SanPhamDAL.Them(txtTen.Text, gia, dm, txtAnh.Text);
                else SanPhamDAL.Sua(Convert.ToInt64(dong["id"]), txtTen.Text, gia, dm, txtAnh.Text);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                lblLoi.Text = ex.Message;
            }
        }
    }
}
