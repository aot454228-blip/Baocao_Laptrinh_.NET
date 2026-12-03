using HighlandsWinForms.Data;
using HighlandsWinForms.Models;

namespace HighlandsWinForms.Forms
{
    // Hộp thoại Thêm / Sửa khuyến mãi. khuyenMai = null là thêm mới.
    public partial class FormThemSuaKhuyenMai : Form
    {
        private readonly KhuyenMai goc;

        public FormThemSuaKhuyenMai(KhuyenMai khuyenMai)
        {
            goc = khuyenMai;
            InitializeComponent();
            NutKieu.Ap(btnHuy, KieuNut.Thuong);
            NutKieu.Ap(btnLuu, KieuNut.Chinh);
        }

        private void FormThemSuaKhuyenMai_Load(object sender, EventArgs e)
        {
            txtTen.MaxLength = 100;     // khớp cột NVARCHAR(100)
            txtMa.MaxLength = 50;
            txtAnh.MaxLength = 500;
            cboLoai.Items.Add("Giảm theo phần trăm");
            cboLoai.Items.Add("Giảm số tiền cố định");
            cboLoai.SelectedIndex = 0;

            if (goc == null)
            {
                lblTieuDe.Text = "Thêm khuyến mãi";
                btnLuu.Text = "Thêm";
            }
            else
            {
                lblTieuDe.Text = "Sửa khuyến mãi (ID " + goc.Id + ")";
                btnLuu.Text = "Lưu thay đổi";
                txtTen.Text = goc.Ten;
                txtMa.Text = goc.Ma;
                cboLoai.SelectedIndex = goc.Loai == "GIAM_TIEN" ? 1 : 0;
                txtPhanTram.Text = goc.Loai == "GIAM_TIEN" ? "" : goc.PhanTramGiam.ToString("0.##", Theme.Vi);
                txtSoTien.Text = goc.SoTienGiam.HasValue ? goc.SoTienGiam.Value.ToString() : "";
                txtToiThieu.Text = goc.DonToiThieu.HasValue && goc.DonToiThieu.Value != 0 ? goc.DonToiThieu.Value.ToString() : "";
                UiHelper.GanNgay(dtpBatDau, goc.NgayBatDau.HasValue ? (object)goc.NgayBatDau.Value : null);
                UiHelper.GanNgay(dtpKetThuc, goc.NgayKetThuc.HasValue ? (object)goc.NgayKetThuc.Value : null);
                txtAnh.Text = goc.HinhAnh;
            }
            DoiLoai();
        }

        // Chọn loại giảm nào thì hiện ô nhập tương ứng (doiLoai() trong index.html)
        private void DoiLoai()
        {
            bool laTien = cboLoai.SelectedIndex == 1;
            lblPhanTram.Visible = txtPhanTram.Visible = !laTien;
            lblSoTien.Visible = txtSoTien.Visible = laTien;
        }

        private void cboLoai_SelectedIndexChanged(object sender, EventArgs e)
        {
            DoiLoai();
        }

        private void txtAnh_TextChanged(object sender, EventArgs e)
        {
            khungAnh.DuongDan = txtAnh.Text.Trim();
        }

        // Kiểm tra từng ô trước khi lưu: ô nào sai thì báo đúng ô đó và dừng lại
        private bool KiemTraDauVao()
        {
            if (txtTen.Text.Trim() == "")
            {
                return UiHelper.LoiO(txtTen, lblLoi, "Vui lòng nhập tên khuyến mãi");
            }

            string ma = txtMa.Text.Trim();
            if (ma != "" && !System.Text.RegularExpressions.Regex.IsMatch(ma, "^[A-Za-z0-9_-]+$"))
            {
                return UiHelper.LoiO(txtMa, lblLoi, "Mã chỉ gồm chữ không dấu, số, dấu - hoặc _ (không có khoảng trắng)");
            }

            if (cboLoai.SelectedIndex == 1)
            {
                if (txtSoTien.Text.Trim() == "")
                {
                    return UiHelper.LoiO(txtSoTien, lblLoi, "Vui lòng nhập số tiền giảm");
                }
                long? tien;
                try { tien = UiHelper.DocSoNguyen(txtSoTien.Text, "Số tiền giảm"); }
                catch (Exception ex) { return UiHelper.LoiO(txtSoTien, lblLoi, ex.Message); }
                if (tien <= 0)
                {
                    return UiHelper.LoiO(txtSoTien, lblLoi, "Số tiền giảm phải lớn hơn 0");
                }
            }
            else
            {
                if (txtPhanTram.Text.Trim() == "")
                {
                    return UiHelper.LoiO(txtPhanTram, lblLoi, "Vui lòng nhập phần trăm giảm");
                }
                double? pt;
                try { pt = UiHelper.DocSoThuc(txtPhanTram.Text, "Phần trăm giảm"); }
                catch (Exception ex) { return UiHelper.LoiO(txtPhanTram, lblLoi, ex.Message); }
                if (!(pt > 0 && pt <= 100))   // cũng chặn NaN / Infinity
                {
                    return UiHelper.LoiO(txtPhanTram, lblLoi, "Phần trăm giảm phải lớn hơn 0 và không quá 100");
                }
            }

            if (txtToiThieu.Text.Trim() != "")
            {
                long? toiThieu;
                try { toiThieu = UiHelper.DocSoNguyen(txtToiThieu.Text, "Đơn tối thiểu"); }
                catch (Exception ex) { return UiHelper.LoiO(txtToiThieu, lblLoi, ex.Message); }
                if (toiThieu < 0)
                {
                    return UiHelper.LoiO(txtToiThieu, lblLoi, "Đơn tối thiểu không được âm");
                }
            }

            if (dtpBatDau.Checked && dtpKetThuc.Checked && dtpKetThuc.Value.Date < dtpBatDau.Value.Date)
            {
                return UiHelper.LoiO(dtpKetThuc, lblLoi, "Ngày kết thúc phải sau ngày bắt đầu");
            }
            return true;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            lblLoi.Text = "";
            if (!KiemTraDauVao())
            {
                return;
            }
            try
            {
                KhuyenMai k = new KhuyenMai();
                k.Ten = txtTen.Text;
                k.Ma = txtMa.Text;
                bool laTien = cboLoai.SelectedIndex == 1;
                k.Loai = laTien ? "GIAM_TIEN" : "PHAN_TRAM";
                if (laTien)
                {
                    k.SoTienGiam = UiHelper.DocSoNguyen(txtSoTien.Text, "Số tiền giảm");
                    if (k.SoTienGiam == null) throw new Exception("Vui lòng nhập số tiền giảm");
                }
                else
                {
                    double? pt = UiHelper.DocSoThuc(txtPhanTram.Text, "Phần trăm giảm");
                    if (pt == null) throw new Exception("Vui lòng nhập phần trăm giảm");
                    k.PhanTramGiam = pt.Value;
                }
                k.DonToiThieu = UiHelper.DocSoNguyen(txtToiThieu.Text, "Đơn tối thiểu");
                k.NgayBatDau = dtpBatDau.Checked ? (DateTime?)dtpBatDau.Value.Date : null;
                k.NgayKetThuc = dtpKetThuc.Checked ? (DateTime?)dtpKetThuc.Value.Date : null;
                k.HinhAnh = txtAnh.Text;

                // Kiểm tra nghiệp vụ nằm trong KhuyenMaiDAL
                if (goc == null) KhuyenMaiDAL.Them(k);
                else KhuyenMaiDAL.Sua(goc.Id, k);

                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                lblLoi.Text = ex.Message;
            }
        }
    }
}
