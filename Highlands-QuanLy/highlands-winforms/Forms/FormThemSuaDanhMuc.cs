using System.Data;
using HighlandsWinForms.Data;

namespace HighlandsWinForms.Forms
{
    // Hộp thoại Thêm / Sửa DANH MỤC (mở từ trang Quản lý sản phẩm, tab Danh mục).
    // dong = null là thêm mới; dong có giá trị là sửa dòng đó.
    public partial class FormThemSuaDanhMuc : Form
    {
        private readonly DataRowView dong;

        public FormThemSuaDanhMuc(DataRowView dong)
        {
            this.dong = dong;
            InitializeComponent();
            NutKieu.Ap(btnHuy, KieuNut.Thuong);
            NutKieu.Ap(btnLuu, KieuNut.Chinh);
        }

        private void FormThemSuaDanhMuc_Load(object sender, EventArgs e)
        {
            if (dong == null)
            {
                lblTieuDe.Text = "Thêm danh mục";
                btnLuu.Text = "Thêm";
            }
            else
            {
                lblTieuDe.Text = "Sửa danh mục (ID " + dong["id"] + ")";
                btnLuu.Text = "Lưu thay đổi";
                txtTen.Text = UiHelper.Chuoi(dong["ten"]);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            lblLoi.Text = "";
            if (txtTen.Text.Trim() == "")
            {
                UiHelper.LoiO(txtTen, lblLoi, "Vui lòng nhập tên danh mục");
                return;
            }
            try
            {
                if (dong == null) DanhMucDAL.Them(txtTen.Text);
                else DanhMucDAL.Sua(Convert.ToInt64(dong["id"]), txtTen.Text);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                lblLoi.Text = ex.Message;
            }
        }
    }
}
