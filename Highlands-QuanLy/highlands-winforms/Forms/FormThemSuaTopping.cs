using System.Data;
using HighlandsWinForms.Data;

namespace HighlandsWinForms.Forms
{
    // Hộp thoại Thêm / Sửa TOPPING (mở từ trang Quản lý sản phẩm, tab Topping).
    // dong = null là thêm mới; dong có giá trị là sửa dòng đó.
    public partial class FormThemSuaTopping : Form
    {
        private readonly DataRowView dong;

        public FormThemSuaTopping(DataRowView dong)
        {
            this.dong = dong;
            InitializeComponent();
            NutKieu.Ap(btnHuy, KieuNut.Thuong);
            NutKieu.Ap(btnLuu, KieuNut.Chinh);
        }

        private void FormThemSuaTopping_Load(object sender, EventArgs e)
        {
            if (dong == null)
            {
                lblTieuDe.Text = "Thêm topping";
                btnLuu.Text = "Thêm";
            }
            else
            {
                lblTieuDe.Text = "Sửa topping (ID " + dong["id"] + ")";
                btnLuu.Text = "Lưu thay đổi";
                txtTen.Text = UiHelper.Chuoi(dong["ten"]);
                txtGia.Text = UiHelper.Chuoi(dong["gia"]);
                txtAnh.Text = UiHelper.Chuoi(dong["hinh_anh"]);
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
                return UiHelper.LoiO(txtTen, lblLoi, "Vui lòng nhập tên topping");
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
                return UiHelper.LoiO(txtGia, lblLoi, ex.Message + " (chỉ nhập chữ số, ví dụ 10000)");
            }
            if (gia < 0)
            {
                return UiHelper.LoiO(txtGia, lblLoi, "Giá topping không được âm");
            }
            if (gia > 1000000000)
            {
                return UiHelper.LoiO(txtGia, lblLoi, "Giá quá lớn (tối đa 1.000.000.000)");
            }
            return true;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            long gia;
            lblLoi.Text = "";
            if (!KiemTraDauVao())
            {
                return;
            }
            try
            {
                gia = UiHelper.DocSoNguyen(txtGia.Text, "Giá") ?? 0;
                if (dong == null) ToppingDAL.Them(txtTen.Text, gia, txtAnh.Text);
                else ToppingDAL.Sua(Convert.ToInt64(dong["id"]), txtTen.Text, gia, txtAnh.Text);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                lblLoi.Text = ex.Message;
            }
        }
    }
}
