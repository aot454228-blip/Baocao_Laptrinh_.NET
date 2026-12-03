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
    // Quản lý tài khoản nhân viên (chỉ Quản lý ca): thêm, khóa / mở khóa, đặt lại mật khẩu.
    public partial class FormNhanVien : Form
    {
        private List<NhanVien> ds = new List<NhanVien>();

        public FormNhanVien()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            UiHelper.KieuBang(dgvNv);
        }

        private void FormNhanVien_Load(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            Tai();
        }

        private void Tai()
        {
            long? giu = Chon() != null ? (long?)Chon().Id : null;
            try
            {
                ds = NhanVienBUS.LayDanhSach();
            }
            catch (Exception ex)
            {
                UiHelper.Loi(this, "Không tải được danh sách nhân viên:\n" + ex.Message);
                return;
            }
            dgvNv.Rows.Clear();
            int chon = 0;
            foreach (NhanVien n in ds)
            {
                int i = dgvNv.Rows.Add(n.HoTen, n.TenDangNhap, VaiTro.Ten(n.VaiTro), n.HoatDong ? "Đang hoạt động" : "Đã khóa",
                    n.LanDangNhapCuoi != null ? n.LanDangNhapCuoi.Value.ToString("HH:mm dd/MM/yyyy") : "—");
                dgvNv.Rows[i].Tag = n;
                if (giu != null && n.Id == giu.Value) chon = i;
            }
            if (dgvNv.Rows.Count > 0)
            {
                dgvNv.CurrentCell = dgvNv.Rows[chon].Cells[0];
                dgvNv.Rows[chon].Selected = true;
            }
            CapNhatNut();
        }

        private NhanVien Chon()
        {
            if (dgvNv.CurrentRow == null) return null;
            return dgvNv.CurrentRow.Tag as NhanVien;
        }

        private void CapNhatNut()
        {
            NhanVien n = Chon();
            btnDatLai.Enabled = n != null;
            btnKhoa.Enabled = n != null && n.Id != PhienLamViec.HienTai.Id;
            btnKhoa.Text = n != null && !n.HoatDong ? "Mở khóa" : "Khóa tài khoản";
        }

        private void dgvNv_SelectionChanged(object sender, EventArgs e)
        {
            CapNhatNut();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            using (FormTaiKhoan f = new FormTaiKhoan(PhienLamViec.HienTai, false))
            {
                if (f.ShowDialog(this) == DialogResult.OK) Tai();
            }
        }

        private void btnDatLai_Click(object sender, EventArgs e)
        {
            NhanVien n = Chon();
            if (n == null) return;
            using (FormDoiMatKhau f = new FormDoiMatKhau(PhienLamViec.HienTai, n))
            {
                if (f.ShowDialog(this) == DialogResult.OK) UiHelper.ThongTin(this, "Đã đặt lại mật khẩu cho " + n.HoTen + ".");
            }
        }

        private void btnKhoa_Click(object sender, EventArgs e)
        {
            NhanVien n = Chon();
            if (n == null) return;
            bool moi = !n.HoatDong;
            if (!moi && !UiHelper.Hoi(this, "Khóa tài khoản " + n.HoTen + "? Người này sẽ không đăng nhập được nữa.")) return;
            try
            {
                NhanVienBUS.DatHoatDong(PhienLamViec.HienTai, n.Id, moi);
            }
            catch (Exception ex)
            {
                UiHelper.Loi(this, ex.Message);
            }
            Tai();
        }
    }
}
