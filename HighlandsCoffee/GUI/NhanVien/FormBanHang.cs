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
    // Màn hình chính của nhân viên bán hàng: menu bên trái, giỏ hàng + thanh toán bên phải.
    public partial class FormBanHang : Form, ITrangNoiDung
    {
        private const string KhongKhuyenMai = "— Không áp dụng —";

        private List<DanhMuc> dsDanhMuc = new List<DanhMuc>();
        private List<SanPham> dsSanPham = new List<SanPham>();
        private List<Topping> dsTopping = new List<Topping>();
        private List<KichCo> dsKichCo = new List<KichCo>();
        private List<KhuyenMai> dsKhuyenMai = new List<KhuyenMai>();

        private readonly GioHang gio = new GioHang();
        private long? danhMucChon;
        private KhuyenMai kmChon;
        private bool dangNapKm;
        private Label lblGioTrong;
        private long? donDangSua;          // đơn tạm đang được sửa (null = giỏ mới)
        private string dauVanMenu;         // dấu vân tay menu lần tải gần nhất
        private bool dangKiemTraMenu;
        private bool dangCanGioHang;

        public FormBanHang()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return; // Visual Studio đang mở khung kéo thả

            UiHelper.KieuBang(dgvGioHang);
            UiHelper.GoiY(txtTim, "Tìm món... (F3)");
            UiHelper.GoiY(txtMa, "Nhập mã giảm giá");
            flpSanPham.SizeChanged += (s, e) => CanDeuThe();
            pnlOTim.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using (System.Drawing.Drawing2D.GraphicsPath gp = Theme.BoGoc(new Rectangle(0, 0, pnlOTim.Width - 1, pnlOTim.Height - 1), 20))
                using (Pen p = new Pen(Theme.VienNut))
                {
                    e.Graphics.DrawPath(p, gp);
                }
            };
            lblGioTrong = new Label();
            lblGioTrong.Dock = DockStyle.Fill;
            lblGioTrong.TextAlign = ContentAlignment.MiddleCenter;
            lblGioTrong.ForeColor = Theme.Muted;
            lblGioTrong.Font = new Font("Segoe UI", 10.5f);
            lblGioTrong.BackColor = Color.White;
            lblGioTrong.Text = "Giỏ hàng đang trống" + Environment.NewLine + "Bấm vào món bên trái để thêm";
            dgvGioHang.Controls.Add(lblGioTrong);
            dgvGioHang.CellPainting += dgvGioHang_CellPainting;
            dgvGioHang.CellMouseClick += dgvGioHang_CellMouseClick;
            UiHelper.BoGocPanel(pnlCard, 16);
            UiHelper.BoGocPanel(pnlOTim, 20);
            // Căn lại toàn bộ giỏ theo kích thước thực, không phụ thuộc tọa độ cứng.
            pnlCard.SizeChanged += (s, e) => CanGioHang();
            pnlTong.SizeChanged += (s, e) => CanGioHang();
            lblKmGhiChu.TextChanged += (s, e) => CanGioHang();
            pnlTong.Paint += (s, e) =>
            {
                using (Pen p = new Pen(Theme.Vien))
                {
                    e.Graphics.DrawLine(p, 0, 0, pnlTong.ClientSize.Width - 1, 0);
                    int y = lblTamTinh.Top - PxGio(7);
                    e.Graphics.DrawLine(p, 0, y, pnlTong.ClientSize.Width - 1, y);
                }
            };
            CanGioHang();
            if (KetNoiBUS.CauHinh != null) AnhLoader.DiaChiAnh = KetNoiBUS.CauHinh.DiaChiAnh;
        }

        // Đổi kích thước theo DPI Windows; giữ cùng lề cho mọi nhóm trong giỏ.
        private int PxGio(int px) => (int)Math.Round(px * DeviceDpi / 96.0);

        private void CanGioHang()
        {
            if (dangCanGioHang || pnlTong.ClientSize.Width < PxGio(250)) return;
            dangCanGioHang = true;
            pnlCard.SuspendLayout();
            pnlTong.SuspendLayout();
            pnlNut.SuspendLayout();
            pnlGioTieuDe.SuspendLayout();
            try
            {
                int w = pnlTong.ClientSize.Width;
                int gap = PxGio(8);
                int actionWidth = (w - 2 * gap) / 3;
                btnSua.SetBounds(0, PxGio(8), actionWidth, PxGio(36));
                btnXoa.SetBounds(actionWidth + gap, PxGio(8), actionWidth, PxGio(36));
                btnXoaHet.SetBounds(2 * (actionWidth + gap), PxGio(8), w - 2 * (actionWidth + gap), PxGio(36));
                btnHuySua.SetBounds(w - PxGio(142), PxGio(5), PxGio(142), PxGio(34));

                lblKmNhan.Location = new Point(0, PxGio(12));
                cboKhuyenMai.SetBounds(0, lblKmNhan.Bottom + PxGio(5), w, cboKhuyenMai.PreferredHeight);
                lblMaNhan.Location = new Point(0, cboKhuyenMai.Bottom + PxGio(10));
                int maY = lblMaNhan.Bottom + PxGio(5);
                int applyWidth = PxGio(110);
                int maHeight = Math.Max(PxGio(36), txtMa.PreferredHeight + PxGio(16));
                pnlOMa.SetBounds(0, maY, w - applyWidth - gap, maHeight);
                txtMa.SetBounds(PxGio(12), (pnlOMa.Height - txtMa.PreferredHeight) / 2,
                    pnlOMa.ClientSize.Width - PxGio(24), txtMa.PreferredHeight);
                btnApMa.SetBounds(pnlOMa.Right + gap, maY, applyWidth, maHeight);

                // Không chừa một khoảng trắng lớn khi không có thông báo khuyến mãi.
                bool coGhiChu = !string.IsNullOrWhiteSpace(lblKmGhiChu.Text);
                int noteHeight = 0;
                if (coGhiChu)
                {
                    noteHeight = Math.Min(PxGio(64), Math.Max(PxGio(20), TextRenderer.MeasureText(
                        lblKmGhiChu.Text, lblKmGhiChu.Font, new Size(w, PxGio(1000)),
                        TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl).Height + PxGio(4)));
                }
                lblKmGhiChu.SetBounds(0, pnlOMa.Bottom + PxGio(6), w, noteHeight);
                lblKmGhiChu.Visible = coGhiChu;
                int y = pnlOMa.Bottom + PxGio(17) + (coGhiChu ? noteHeight + PxGio(6) : 0);
                int valueWidth = w / 2;
                int rowHeight = PxGio(24);
                lblTamTinh.SetBounds(w - valueWidth, y, valueWidth, rowHeight);
                lblTamTinhNhan.Location = new Point(0, y + (rowHeight - lblTamTinhNhan.Height) / 2);
                y += rowHeight;
                lblGiam.SetBounds(w - valueWidth, y, valueWidth, rowHeight);
                lblGiamNhan.Location = new Point(0, y + (rowHeight - lblGiamNhan.Height) / 2);
                y += rowHeight + PxGio(4);
                lblTong.SetBounds(w / 3, y, w - w / 3, PxGio(36));
                lblTongNhan.Location = new Point(0, y + (lblTong.Height - lblTongNhan.Height) / 2);
                y = lblTong.Bottom + PxGio(10);
                int saveWidth = Math.Max(PxGio(140), w / 3);
                btnThanhToan.SetBounds(0, y, w - saveWidth - gap, PxGio(46));
                btnLuuDon.SetBounds(btnThanhToan.Right + gap, y, saveWidth, PxGio(46));
                pnlTong.Height = btnThanhToan.Bottom;
                pnlTong.Invalidate();
            }
            finally
            {
                pnlGioTieuDe.ResumeLayout();
                pnlNut.ResumeLayout();
                pnlTong.ResumeLayout();
                pnlCard.ResumeLayout();
                dangCanGioHang = false;
            }
        }

        private void FormBanHang_Load(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            CanGioHang();
            TaiMenu();
            NapKhuyenMai();
            HienGioHang();
            try { dauVanMenu = MenuBUS.DauVanMenu(); } catch { dauVanMenu = null; }
            tmrMenu.Start();
        }

        // ================= MENU =================

        private bool TaiMenu()
        {
            try
            {
                dsDanhMuc = MenuBUS.LayDanhMuc();
                dsSanPham = MenuBUS.LaySanPham();
                dsTopping = MenuBUS.LayTopping();
                dsKichCo = MenuBUS.LayKichCo();
            }
            catch (Exception ex)
            {
                UiHelper.Loi(this, "Không tải được menu từ SQL Server:\n" + ex.Message);
                return false;
            }
            if (danhMucChon != null && dsDanhMuc.Find(d => d.Id == danhMucChon.Value) == null) danhMucChon = null;
            DungDanhMuc();
            HienSanPham();
            return true;
        }

        private void DungDanhMuc()
        {
            flpDanhMuc.SuspendLayout();
            XoaHetCon(flpDanhMuc);
            flpDanhMuc.Controls.Add(TaoPill("Tất cả", null));
            foreach (DanhMuc d in dsDanhMuc) flpDanhMuc.Controls.Add(TaoPill(d.Ten, d.Id));
            flpDanhMuc.ResumeLayout();
        }

        private NutBam TaoPill(string ten, long? id)
        {
            NutBam b = new NutBam();
            b.AutoSize = true;
            b.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            b.MinimumSize = new Size(72, 38);
            b.Padding = new Padding(14, 0, 14, 0);
            b.Margin = new Padding(0, 0, 10, 0);
            b.Text = ten;
            b.Tag = id;
            b.Kieu = (danhMucChon == id) ? KieuNut.PillChon : KieuNut.Pill;
            b.Click += (s, e) =>
            {
                danhMucChon = id;
                foreach (Control c in flpDanhMuc.Controls)
                {
                    NutBam n = c as NutBam;
                    if (n == null) continue;
                    long? nid = (long?)n.Tag;
                    n.Kieu = (nid == id) ? KieuNut.PillChon : KieuNut.Pill;
                }
                HienSanPham();
            };
            return b;
        }

        private static void XoaHetCon(Control cha)
        {
            while (cha.Controls.Count > 0)
            {
                Control c = cha.Controls[0];
                cha.Controls.RemoveAt(0);
                c.Dispose();
            }
        }

        private void HienSanPham()
        {
            string tu = UiHelper.BoDau(txtTim.Text.Trim());
            List<SanPham> loc = new List<SanPham>();
            foreach (SanPham s in dsSanPham)
            {
                if (danhMucChon != null && s.DanhMucId != danhMucChon.Value) continue;
                if (tu.Length > 0 && !UiHelper.BoDau(s.Ten).Contains(tu)) continue;
                loc.Add(s);
            }

            flpSanPham.SuspendLayout();
            XoaHetCon(flpSanPham);
            foreach (SanPham s in loc)
            {
                TheSanPham the = new TheSanPham();
                the.Margin = new Padding(6, 0, 6, 12);
                the.SanPham = s;
                SanPham sp = s;
                the.Click += (x, y) => ChonMon(sp);
                flpSanPham.Controls.Add(the);
            }
            if (loc.Count == 0)
            {
                Label l = new Label();
                l.AutoSize = true;
                l.ForeColor = Theme.Muted;
                l.Font = new Font("Segoe UI", 11f);
                l.Margin = new Padding(8, 20, 0, 0);
                l.Text = dsSanPham.Count == 0
                    ? "Chưa có sản phẩm nào. Hãy thêm món ở phần Quản lý rồi bấm \"Làm mới menu\"."
                    : "Không có món nào phù hợp.";
                flpSanPham.Controls.Add(l);
            }
            CanDeuThe();
            flpSanPham.ResumeLayout();
            lblDem.Text = loc.Count + " món";
        }

        // Chia đều bề rộng cho các thẻ món: luôn đủ cột, không để khoảng trống lệch về một bên
        private void CanDeuThe()
        {
            const int gap = 12, toiThieu = 180, caoGoc = 244;
            int rong = flpSanPham.ClientSize.Width - flpSanPham.Padding.Horizontal
                - (flpSanPham.VerticalScroll.Visible ? 0 : SystemInformation.VerticalScrollBarWidth) - 4;
            if (rong <= 0) return;
            int cot = Math.Max(1, rong / (toiThieu + gap));
            int w = (rong - cot * gap) / cot;
            if (w < 120) return;
            int h = caoGoc;
            foreach (Control c in flpSanPham.Controls)
            {
                TheSanPham t = c as TheSanPham;
                if (t != null && (t.Width != w || t.Height != h)) t.Size = new Size(w, h);
            }
        }

        private void txtTim_TextChanged(object sender, EventArgs e)
        {
            HienSanPham();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            if (TaiMenu())
            {
                try { dauVanMenu = MenuBUS.DauVanMenu(); } catch { }
                bool doi = DongBoGioVoiMenu();
                NapKhuyenMai();
                HienGioHang();
                if (doi) UiHelper.ThongTin(this, "Menu đã được làm mới. Giá/món trong giỏ đã được cập nhật theo menu mới, hãy kiểm tra lại.");
            }
        }

        // ================= CHỌN MÓN =================

        private void ChonMon(SanPham sp)
        {
            bool coTuyChon = MenuBUS.CoTuyChon(sp);
            using (FormChonMon f = new FormChonMon(sp,
                coTuyChon ? dsKichCo : new List<KichCo>(),
                coTuyChon ? dsTopping : new List<Topping>(), null))
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                {
                    gio.Them(f.Ket);
                    HienGioHang(gio.Dong.Count - 1);
                }
            }
        }

        // ================= GIỎ HÀNG =================

        private DongGioHang DongChon()
        {
            if (dgvGioHang.CurrentRow == null) return null;
            return dgvGioHang.CurrentRow.Tag as DongGioHang;
        }

        private void HienGioHang()
        {
            DongGioHang dangChon = DongChon();
            HienGioHang(dangChon == null ? -1 : gio.Dong.IndexOf(dangChon));
        }

        private void HienGioHang(int chonDong)
        {
            dgvGioHang.Rows.Clear();
            foreach (DongGioHang d in gio.Dong)
            {
                string mo = d.MoTa();
                string chu = d.SanPham.Ten + (mo.Length > 0 ? Environment.NewLine + mo : "");
                int i = dgvGioHang.Rows.Add("", d.SoLuong, Theme.Tien(d.ThanhTien));
                dgvGioHang.Rows[i].Tag = d;
                dgvGioHang.Rows[i].Height = mo.Length > 0 ? 68 : 52;
            }
            if (dgvGioHang.Rows.Count > 0)
            {
                int i = Math.Max(0, Math.Min(chonDong, dgvGioHang.Rows.Count - 1));
                dgvGioHang.CurrentCell = dgvGioHang.Rows[i].Cells[0];
                dgvGioHang.Rows[i].Selected = true;
            }
            lblGioTrong.Visible = gio.Rong;
            lblGioTieuDe.Text = gio.Rong ? "Giỏ hàng" : "Giỏ hàng (" + gio.TongSoLy + " ly)";
            bool co = !gio.Rong;
            btnSua.Enabled = btnXoa.Enabled = btnXoaHet.Enabled = co;
            btnThanhToan.Enabled = co;
            HienTong();
        }

        // Tên món in đậm, dòng mô tả (size, topping, ghi chú) chữ xám nhỏ bên dưới
        private void dgvGioHang_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DongGioHang d = dgvGioHang.Rows[e.RowIndex].Tag as DongGioHang;
            if (d == null) return;
            if (e.ColumnIndex == 1) { VeSoLuong(e, d); return; }
            if (e.ColumnIndex == 2) { VeTien(e, d); return; }
            if (e.ColumnIndex != 0) return;
            NenDong(e);
            Rectangle r = Rectangle.Inflate(e.CellBounds, -6, -4);
            r.X += 14; r.Width -= 14;
            string mo = d.MoTa();
            using (Font f1 = new Font("Segoe UI", 10f, FontStyle.Bold))
            using (Font f2 = new Font("Segoe UI", 8.5f))
            {
                TextRenderer.DrawText(e.Graphics, d.SanPham.Ten, f1, new Rectangle(r.X, r.Y, r.Width, 20), Theme.Chu,
                    TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
                if (mo.Length > 0)
                    TextRenderer.DrawText(e.Graphics, mo, f2, new Rectangle(r.X, r.Y + 21, r.Width, r.Height - 21), Theme.Muted,
                        TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.WordBreak | TextFormatFlags.NoPadding);
            }
            e.Handled = true;
        }

        private void NenDong(DataGridViewCellPaintingEventArgs e)
        {
            bool chon = (e.State & DataGridViewElementStates.Selected) != 0;
            using (SolidBrush nen = new SolidBrush(chon ? Color.FromArgb(253, 240, 236) : Color.White))
            {
                e.Graphics.FillRectangle(nen, e.CellBounds);
            }
            using (Pen vien = new Pen(Theme.Vien))
            {
                e.Graphics.DrawLine(vien, e.CellBounds.Left + 12, e.CellBounds.Bottom - 1, e.CellBounds.Right - 12, e.CellBounds.Bottom - 1);
            }
        }

        // Ô số lượng dạng  [ −  2  + ]
        private void VeSoLuong(DataGridViewCellPaintingEventArgs e, DongGioHang d)
        {
            NenDong(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(e.CellBounds.X + 8, e.CellBounds.Y + 12, e.CellBounds.Width - 16, 30);
            using (System.Drawing.Drawing2D.GraphicsPath gp = Theme.BoGoc(r, 15))
            using (Pen p = new Pen(Theme.VienNut))
            {
                g.DrawPath(p, gp);
            }
            using (Font f = new Font("Segoe UI", 11f, FontStyle.Bold))
            using (Font fs = new Font("Segoe UI", 10.5f, FontStyle.Bold))
            {
                int w3 = r.Width / 3;
                TextRenderer.DrawText(g, "−", f, new Rectangle(r.X, r.Y, w3, r.Height), Theme.Brand,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                TextRenderer.DrawText(g, d.SoLuong.ToString(), fs, new Rectangle(r.X + w3, r.Y, w3, r.Height), Theme.Chu,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                TextRenderer.DrawText(g, "+", f, new Rectangle(r.X + 2 * w3, r.Y, w3, r.Height), Theme.Brand,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }
            e.Handled = true;
        }

        private void VeTien(DataGridViewCellPaintingEventArgs e, DongGioHang d)
        {
            NenDong(e);
            using (Font f = new Font("Segoe UI", 10.5f, FontStyle.Bold))
            {
                TextRenderer.DrawText(e.Graphics, Theme.Tien(d.ThanhTien), f,
                    new Rectangle(e.CellBounds.X, e.CellBounds.Y + 15, e.CellBounds.Width - 18, 24), Theme.Chu,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }
            e.Handled = true;
        }

        private void HienTong()
        {
            long tam = gio.TamTinh;
            long giam = kmChon != null ? kmChon.TinhGiam(tam) : 0;
            lblTamTinh.Text = Theme.Tien(tam);
            lblGiam.Text = giam > 0 ? "-" + Theme.Tien(giam) : "0đ";
            lblTong.Text = Theme.Tien(tam - giam);

            if (kmChon == null)
            {
                lblKmGhiChu.Text = "";
            }
            else if (giam == 0)
            {
                lblKmGhiChu.ForeColor = Theme.Err;
                lblKmGhiChu.Text = (kmChon.DonToiThieu != null && tam < kmChon.DonToiThieu.Value)
                    ? "Chưa đủ điều kiện: cần đơn tối thiểu " + Theme.Tien(kmChon.DonToiThieu.Value) + "."
                    : "Khuyến mãi chưa áp dụng được cho đơn này.";
            }
            else
            {
                lblKmGhiChu.ForeColor = Theme.Ok;
                lblKmGhiChu.Text = "Đang áp dụng: " + kmChon.Ten + " (" + kmChon.MoTaGiam() + ")";
            }
        }

        private void DoiSoLuongDong(DongGioHang d, int delta)
        {
            if (d == null) return;
            int i = gio.Dong.IndexOf(d);
            gio.DoiSoLuong(d, delta);
            HienGioHang(i);
        }

        // Bấm vào ô số lượng: nửa trái = giảm, nửa phải = tăng
        private void dgvGioHang_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != 1) return;
            DongGioHang d = dgvGioHang.Rows[e.RowIndex].Tag as DongGioHang;
            int w = dgvGioHang.Columns[1].Width;
            if (e.X < w / 2 - 14) DoiSoLuongDong(d, -1);
            else if (e.X > w / 2 + 14) DoiSoLuongDong(d, +1);
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            SuaDong(DongChon());
        }

        private void dgvGioHang_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) SuaDong(DongChon());
        }

        private void SuaDong(DongGioHang d)
        {
            if (d == null) return;
            bool coTuyChon = MenuBUS.CoTuyChon(d.SanPham);
            int i = gio.Dong.IndexOf(d);
            using (FormChonMon f = new FormChonMon(d.SanPham,
                coTuyChon ? dsKichCo : new List<KichCo>(),
                coTuyChon ? dsTopping : new List<Topping>(), d))
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                {
                    gio.Thay(d, f.Ket);
                    HienGioHang(i);
                }
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            XoaDongChon();
        }

        private void XoaDongChon()
        {
            DongGioHang d = DongChon();
            if (d == null) return;
            int i = gio.Dong.IndexOf(d);
            gio.Xoa(d);
            HienGioHang(i);
        }

        private void btnXoaHet_Click(object sender, EventArgs e)
        {
            if (gio.Rong) return;
            if (!UiHelper.Hoi(this, "Xóa toàn bộ giỏ hàng?")) return;
            gio.XoaHet();
            HienGioHang();
        }

        // Sau khi tải lại menu: trỏ các dòng trong giỏ sang dữ liệu mới (giá có thể đã đổi, món có thể đã bị xóa).
        // Trả về true nếu có dòng bị đổi hoặc bị bỏ.
        private bool DongBoGioVoiMenu()
        {
            bool doi = false;
            foreach (DongGioHang d in new List<DongGioHang>(gio.Dong))
            {
                SanPham sp = dsSanPham.Find(x => x.Id == d.SanPham.Id);
                if (sp == null) { gio.Xoa(d); doi = true; continue; }
                if (sp.Gia != d.SanPham.Gia) doi = true;
                d.SanPham = sp;

                if (d.KichCo != null)
                {
                    string ma = d.KichCo.Ma;
                    KichCo kc = dsKichCo.Find(x => x.Ma == ma);
                    if (kc == null || kc.PhuThu != d.KichCo.PhuThu) doi = true;
                    d.KichCo = kc;
                }
                List<Topping> moi = new List<Topping>();
                foreach (Topping t in d.Toppings)
                {
                    long id = t.Id;
                    Topping tm = dsTopping.Find(x => x.Id == id);
                    if (tm == null || tm.Gia != t.Gia) doi = true;
                    if (tm != null) moi.Add(tm);
                }
                d.Toppings = moi;
            }
            return doi;
        }

        // ================= KHUYẾN MÃI =================

        private void NapKhuyenMai()
        {
            long? giuId = kmChon != null ? (long?)kmChon.Id : null;
            try
            {
                dsKhuyenMai = KhuyenMaiBUS.LayDangHieuLuc();
            }
            catch (Exception ex)
            {
                UiHelper.Loi(this, "Không tải được khuyến mãi:\n" + ex.Message);
                dsKhuyenMai = new List<KhuyenMai>();
            }

            dangNapKm = true;
            try
            {
                cboKhuyenMai.Items.Clear();
                cboKhuyenMai.Items.Add(KhongKhuyenMai);
                int chon = 0;
                foreach (KhuyenMai k in dsKhuyenMai)
                {
                    int i = cboKhuyenMai.Items.Add(k);
                    if (giuId != null && k.Id == giuId.Value) chon = i;
                }
                cboKhuyenMai.SelectedIndex = chon;
                kmChon = chon == 0 ? null : (KhuyenMai)cboKhuyenMai.SelectedItem;
            }
            finally
            {
                dangNapKm = false;
            }
            HienTong();
        }

        private void cboKhuyenMai_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangNapKm) return;
            kmChon = cboKhuyenMai.SelectedItem as KhuyenMai;
            if (kmChon != null) txtMa.Clear();
            HienTong();
        }

        private void btnApMa_Click(object sender, EventArgs e)
        {
            ApDungMa();
        }

        private void txtMa_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                ApDungMa();
            }
        }

        private void ApDungMa()
        {
            string ma = txtMa.Text.Trim();
            if (ma.Length == 0) return;
            NapKhuyenMai(); // lấy danh sách mới nhất (Quản lý có thể vừa thêm mã)
            KhuyenMai tim = dsKhuyenMai.Find(k => k.Ma != null && string.Equals(k.Ma, ma, StringComparison.OrdinalIgnoreCase));
            if (tim == null)
            {
                lblKmGhiChu.ForeColor = Theme.Err;
                lblKmGhiChu.Text = "Mã \"" + ma + "\" không tồn tại hoặc đã hết hạn.";
                return;
            }
            for (int i = 1; i < cboKhuyenMai.Items.Count; i++)
            {
                KhuyenMai k = (KhuyenMai)cboKhuyenMai.Items[i];
                if (k.Id == tim.Id) { cboKhuyenMai.SelectedIndex = i; break; }
            }
            txtMa.Clear();
        }

        // ================= THANH TOÁN =================

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (gio.Rong)
            {
                UiHelper.ThongTin(this, "Giỏ hàng đang trống.");
                return;
            }
            NhanVien nv = PhienLamViec.HienTai;
            if (nv == null || !nv.Co(Quyen.BanHang))
            {
                UiHelper.Loi(this, "Bạn không có quyền bán hàng.");
                return;
            }

            long tam = gio.TamTinh;
            long giam = kmChon != null ? kmChon.TinhGiam(tam) : 0;
            KhuyenMai km = kmChon;
            long? don = donDangSua;
            string tieuDe = don == null ? "Thanh toán" : "Thanh toán đơn #" + don.Value;

            using (FormThanhToan f = new FormThanhToan(tam, giam, km != null && giam > 0 ? km.Ten : null, tieuDe,
                (pt, khach) => DonHangBUS.ThanhToan(gio, km, nv, don, pt, khach)))
            {
                DialogResult kq = f.ShowDialog(this);
                if (kq == DialogResult.OK)
                {
                    long ma = f.KetQua.MaDon;
                    gio.XoaHet();
                    DatDonDangSua(null);
                    txtMa.Clear();
                    NapKhuyenMai();
                    HienGioHang();
                    HienHoaDon(ma, false);
                }
                else if (kq == DialogResult.Retry)
                {
                    // Giá/khuyến mãi đổi giữa chừng: tải lại menu để nhân viên kiểm tra giỏ
                    TaiMenu();
                    DongBoGioVoiMenu();
                    NapKhuyenMai();
                    HienGioHang();
                }
                else if (kq == DialogResult.Abort)
                {
                    // Đơn vừa được xử lý ở máy khác: bỏ trạng thái đang sửa
                    gio.XoaHet();
                    DatDonDangSua(null);
                    HienGioHang();
                }
            }
        }

        public static void HienHoaDon(long maDon, bool inLai)
        {
            DonBan d = DonHangBUS.LayChiTiet(maDon);
            if (d == null) return;
            using (FormHoaDon h = new FormHoaDon(HoaDonBuilder.Tao(d, inLai)))
            {
                h.ShowDialog();
            }
        }

        // ================= ĐƠN TẠM =================

        private void btnLuuDon_Click(object sender, EventArgs e)
        {
            if (gio.Rong)
            {
                UiHelper.ThongTin(this, "Giỏ hàng đang trống.");
                return;
            }
            try
            {
                long id = DonHangBUS.LuuTam(gio, kmChon, PhienLamViec.HienTai, donDangSua);
                gio.XoaHet();
                DatDonDangSua(null);
                txtMa.Clear();
                NapKhuyenMai();
                HienGioHang();
                UiHelper.ThongTin(this, "Đã lưu đơn #" + id + " (chưa thanh toán).\nMở lại ở mục Quản lý đơn hàng để sửa hoặc thanh toán.");
            }
            catch (DonKhongHopLeException ex)
            {
                UiHelper.Loi(this, ex.Message);
                gio.XoaHet();
                DatDonDangSua(null);
                HienGioHang();
            }
            catch (Exception ex)
            {
                UiHelper.Loi(this, "Không lưu được đơn: " + ex.Message);
            }
        }

        private void btnHuySua_Click(object sender, EventArgs e)
        {
            if (!gio.Rong && !UiHelper.Hoi(this, "Thoát chế độ sửa đơn? Các thay đổi chưa lưu sẽ bị bỏ.")) return;
            gio.XoaHet();
            DatDonDangSua(null);
            NapKhuyenMai();
            HienGioHang();
        }

        private void DatDonDangSua(long? id)
        {
            donDangSua = id;
            btnHuySua.Visible = id != null;
            btnLuuDon.Text = id == null ? "Lưu đơn tạm" : "Lưu thay đổi";
        }

        // Nạp một đơn tạm (chưa thanh toán) vào giỏ để sửa. Trả về false nếu không sửa được.
        public bool NapDonDeSua(long id)
        {
            DonBan d;
            try
            {
                d = DonHangBUS.LayChiTiet(id);
            }
            catch (Exception ex)
            {
                UiHelper.Loi(this, "Không tải được đơn: " + ex.Message);
                return false;
            }
            if (d == null || d.Nguon != Nguon.TaiQuay || d.TrangThai != TrangThai.ChuaThanhToan)
            {
                UiHelper.ThongTin(this, "Chỉ sửa được đơn tại quầy chưa thanh toán.");
                return false;
            }
            NhanVien nv = PhienLamViec.HienTai;
            if (nv == null || !nv.Co(Quyen.BanHang) || (d.NhanVienId != nv.Id && !nv.Co(Quyen.SuaHuyDonBatKy)))
            {
                UiHelper.Loi(this, "Bạn chỉ được sửa đơn do chính mình tạo.");
                return false;
            }
            if (!gio.Rong && !UiHelper.Hoi(this, "Giỏ hàng hiện tại sẽ bị thay bằng đơn #" + id + ". Tiếp tục?")) return false;

            TaiMenu();
            List<DongGioHang> moi = new List<DongGioHang>();
            bool giaDoi = false;
            foreach (DongDon x in d.Dong)
            {
                SanPham sp = dsSanPham.Find(q => q.Id == x.SanPhamId);
                if (sp == null)
                {
                    UiHelper.Loi(this, "Món \"" + x.TenSanPham + "\" không còn trong thực đơn nên chưa thể mở đơn này để sửa.\nHãy hủy đơn này và tạo đơn mới.");
                    return false;
                }
                DongGioHang g = new DongGioHang();
                g.SanPham = sp;
                g.SoLuong = x.SoLuong;
                g.GhiChu = x.GhiChu;
                if (!string.IsNullOrEmpty(x.KichCo))
                {
                    g.KichCo = dsKichCo.Find(q => q.Ma == x.KichCo);
                    if (g.KichCo == null) giaDoi = true;
                }
                foreach (ToppingDon t in x.Toppings)
                {
                    Topping tp = dsTopping.Find(q => q.Id == t.ToppingId);
                    if (tp == null) giaDoi = true; else g.Toppings.Add(tp);
                }
                if (g.DonGia != x.DonGia) giaDoi = true;
                moi.Add(g);
            }
            gio.XoaHet();
            foreach (DongGioHang g in moi) gio.Them(g);
            DatDonDangSua(id);
            NapKhuyenMai();
            if (!string.IsNullOrEmpty(d.MaKhuyenMai))
            {
                for (int i = 1; i < cboKhuyenMai.Items.Count; i++)
                {
                    KhuyenMai k = (KhuyenMai)cboKhuyenMai.Items[i];
                    if (k.Ma == d.MaKhuyenMai) { cboKhuyenMai.SelectedIndex = i; break; }
                }
            }
            HienGioHang();
            if (giaDoi) UiHelper.ThongTin(this, "Giá/tùy chọn trong thực đơn đã thay đổi từ lúc tạo đơn. Giỏ đã được tính lại theo giá hiện tại, hãy kiểm tra trước khi thanh toán.");
            return true;
        }

        // ================= TỰ CẬP NHẬT THỰC ĐƠN =================

        // Quản lý đổi sản phẩm/giá/topping/khuyến mãi -> dấu vân tay đổi -> tự tải lại menu (không làm mất giỏ hàng)
        private async void tmrMenu_Tick(object sender, EventArgs e)
        {
            if (dangKiemTraMenu || !Visible || IsDisposed) return;
            dangKiemTraMenu = true;
            try
            {
                string moi = await System.Threading.Tasks.Task.Run(() => MenuBUS.DauVanMenu());
                if (IsDisposed) return;
                if (dauVanMenu != null && moi != dauVanMenu)
                {
                    if (TaiMenu())
                    {
                        bool doi = DongBoGioVoiMenu();
                        NapKhuyenMai();
                        HienGioHang();
                        if (doi) UiHelper.ThongTin(this, "Thực đơn vừa được cập nhật. Giá hoặc món trong giỏ đã đổi theo, hãy kiểm tra lại trước khi thanh toán.");
                    }
                }
                dauVanMenu = moi;
            }
            catch
            {
                // mất kết nối tạm thời: lần sau thử lại
            }
            finally
            {
                dangKiemTraMenu = false;
            }
        }

        // ================= ITrangNoiDung =================

        public void LamMoi()
        {
            if (TaiMenu())
            {
                bool doi = DongBoGioVoiMenu();
                NapKhuyenMai();
                HienGioHang();
            }
        }

        public bool ChoPhepRoi(string lyDo)
        {
            if (gio.Rong) return true;
            return UiHelper.Hoi(this, "Giỏ hàng còn món chưa thanh toán. " + lyDo + " sẽ bỏ giỏ hàng này. Tiếp tục?");
        }

        public bool XuLyPhim(Keys phim)
        {
            if (phim == Keys.F9) { btnThanhToan.PerformClick(); return true; }
            if (phim == Keys.F3) { txtTim.Focus(); txtTim.SelectAll(); return true; }
            return false;
        }

        // ================= KHÁC =================

        private void FormBanHang_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F9)
            {
                e.Handled = true;
                btnThanhToan.PerformClick();
            }
            else if (e.KeyCode == Keys.F3)
            {
                e.Handled = true;
                txtTim.Focus();
                txtTim.SelectAll();
            }
            else if (e.KeyCode == Keys.Delete && ActiveControl == dgvGioHang)
            {
                e.Handled = true;
                XoaDongChon();
            }
        }
    }
}
