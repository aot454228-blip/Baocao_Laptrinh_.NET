using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using HighlandsBanHang.Models;

namespace HighlandsBanHang.Forms
{
    // Hộp thoại chọn size / topping / số lượng cho một món. Dùng cho cả thêm mới lẫn sửa dòng trong giỏ.
    public partial class FormChonMon : Form
    {
        private readonly SanPham sanPham;
        private readonly List<KichCo> dsKichCo;
        private readonly List<Topping> dsTopping;
        private readonly List<RadioButton> nutSize = new List<RadioButton>();

        private Label lblSizeAnh;

        public DongGioHang Ket { get; private set; }

        public FormChonMon()
        {
            // Constructor rỗng chỉ để Visual Studio mở được khung kéo thả
            InitializeComponent();
        }

        // dsKichCo / dsTopping rỗng => món không có tùy chọn (ví dụ bánh): ẩn phần chọn size, topping
        public FormChonMon(SanPham sp, List<KichCo> dsKichCo, List<Topping> dsTopping, DongGioHang dangSua)
        {
            InitializeComponent();
            this.sanPham = sp;
            this.dsKichCo = dsKichCo ?? new List<KichCo>();
            this.dsTopping = dsTopping ?? new List<Topping>();

            lblTen.Text = sp.Ten;
            lblGiaGoc.Text = sp.DanhMuc + "  ·  Giá gốc " + Theme.Tien(sp.Gia);

            bool coSize = this.dsKichCo.Count > 0;
            bool coTopping = this.dsTopping.Count > 0;

            // Size: mỗi cỡ một RadioButton, mặc định chọn cỡ đầu tiên (hoặc cỡ của dòng đang sửa)
            foreach (KichCo k in this.dsKichCo)
            {
                RadioButton rb = new RadioButton();
                rb.Appearance = Appearance.Button;
                rb.FlatStyle = FlatStyle.Flat;
                rb.FlatAppearance.BorderColor = Theme.VienNut;
                rb.FlatAppearance.CheckedBackColor = Theme.Brand;
                rb.AutoSize = false;
                rb.Size = new Size(134, 38);
                rb.TextAlign = ContentAlignment.MiddleCenter;
                rb.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
                rb.Cursor = Cursors.Hand;
                rb.Margin = new Padding(3, 2, 3, 2);
                rb.Text = k.Ten + " (" + k.Ma + ")" + (k.PhuThu > 0 ? "  +" + Theme.Tien(k.PhuThu) : "");
                rb.BackColor = Color.White;
                rb.Tag = k;
                rb.CheckedChanged += (s, e) =>
                {
                    foreach (RadioButton x in nutSize)
                    {
                        x.BackColor = x.Checked ? Theme.Brand : Color.White;
                        x.ForeColor = x.Checked ? Color.White : Theme.Chu;
                    }
                    TinhLai();
                };
                flpSize.Controls.Add(rb);
                nutSize.Add(rb);
            }
            if (nutSize.Count > 0)
            {
                RadioButton chon = nutSize[0];
                if (dangSua != null && dangSua.KichCo != null)
                {
                    foreach (RadioButton rb in nutSize)
                    {
                        if (((KichCo)rb.Tag).Ma == dangSua.KichCo.Ma) chon = rb;
                    }
                }
                chon.Checked = true;
            }
            lblSizeTieuDe.Visible = flpSize.Visible = coSize;

            // Topping
            foreach (Topping t in this.dsTopping)
            {
                bool tick = false;
                if (dangSua != null)
                {
                    foreach (Topping x in dangSua.Toppings)
                    {
                        if (x.Id == t.Id) tick = true;
                    }
                }
                clbTopping.Items.Add(t.Ten, tick);
            }
            lblToppingTieuDe.Visible = clbTopping.Visible = coTopping;

            if (dangSua != null)
            {
                nudSoLuong.Value = Math.Max(1, Math.Min(99, dangSua.SoLuong));
                txtGhiChu.Text = dangSua.GhiChu ?? "";
                btnThem.Text = "Cập nhật";
                Text = "Sửa món";
            }

            // Không có tùy chọn thì thu gọn form
            if (!coSize && !coTopping)
            {
                int cao = pnlTuyChon.Height;
                pnlTuyChon.Visible = false;
                pnlDuoi.Top -= cao;
                ClientSize = new Size(ClientSize.Width, ClientSize.Height - cao);
            }
            TaoAnhMon();
            TinhLai();
        }

        // Ảnh bên cạnh tùy chọn: dùng chung nguồn ảnh và cache với thực đơn/giỏ hàng.
        // Không kéo dài form theo chiều dọc, để các nút xác nhận vẫn dễ thấy.
        private void TaoAnhMon()
        {
            int x = ClientSize.Width;
            ClientSize = new Size(x + 248, ClientSize.Height);
            var preview = new Panel
            {
                Location = new Point(x + 4, 18),
                Size = new Size(224, ClientSize.Height - 36),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = Color.FromArgb(250, 246, 241),
                Padding = new Padding(12)
            };
            var caption = new Label
            {
                Dock = DockStyle.Top, Height = 28, Text = "HÌNH ẢNH SẢN PHẨM",
                TextAlign = ContentAlignment.MiddleCenter, ForeColor = Theme.Brand,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold)
            };
            lblSizeAnh = new Label
            {
                Dock = DockStyle.Bottom, Height = 42, TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Theme.Chu, Font = new Font("Segoe UI", 10f, FontStyle.Bold), AutoEllipsis = true
            };
            var photo = new PictureBox
            {
                Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.White, Image = AnhLoader.TrongBoNho(sanPham.HinhAnh), TabStop = false
            };
            bool loading = photo.Image == null && !string.IsNullOrWhiteSpace(sanPham.HinhAnh);
            photo.Paint += (s, e) =>
            {
                if (photo.Image != null) return;
                TextRenderer.DrawText(e.Graphics, loading ? "Đang tải ảnh..." : "Chưa có ảnh sản phẩm", photo.Font,
                    photo.ClientRectangle, Theme.Muted,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
            };
            preview.Controls.Add(photo);
            preview.Controls.Add(lblSizeAnh);
            preview.Controls.Add(caption);
            Controls.Add(preview);
            Shown += async (s, e) =>
            {
                if (!loading) return;
                try
                {
                    var image = await AnhLoader.LayAsync(sanPham.HinhAnh);
                    if (!IsDisposed && !Disposing && !photo.IsDisposed && image != null) photo.Image = image;
                }
                catch { /* Lỗi ảnh không làm gián đoạn việc chọn món. */ }
                finally
                {
                    loading = false;
                    if (!IsDisposed && !Disposing && !photo.IsDisposed) photo.Invalidate();
                }
            };
        }

        // Mỗi topping một dòng: ô tick, tên, giá bên phải
        private void VeTopping(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= dsTopping.Count) return;
            bool tick = clbTopping.GetItemChecked(e.Index);
            bool hover = (e.State & DrawItemState.Selected) != 0;
            using (SolidBrush nen = new SolidBrush(tick ? Color.FromArgb(254, 242, 242) : (hover ? Color.FromArgb(249, 250, 251) : Color.White)))
            {
                e.Graphics.FillRectangle(nen, e.Bounds);
            }
            Rectangle o = new Rectangle(e.Bounds.X + 8, e.Bounds.Y + (e.Bounds.Height - 16) / 2, 16, 16);
            ControlPaint.DrawCheckBox(e.Graphics, o, tick ? ButtonState.Checked | ButtonState.Flat : ButtonState.Flat);
            Rectangle rt = new Rectangle(o.Right + 8, e.Bounds.Y, e.Bounds.Width - 130, e.Bounds.Height);
            TextRenderer.DrawText(e.Graphics, dsTopping[e.Index].Ten, e.Font, rt, Theme.Chu,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
            Rectangle rg = new Rectangle(e.Bounds.Right - 110, e.Bounds.Y, 100, e.Bounds.Height);
            TextRenderer.DrawText(e.Graphics, "+" + Theme.Tien(dsTopping[e.Index].Gia), e.Font, rg, Theme.Brand,
                TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (SolidBrush b = new SolidBrush(Theme.Brand))
            {
                e.Graphics.FillRectangle(b, 0, 0, Width, 6);
            }
        }

        private KichCo SizeDangChon()
        {
            foreach (RadioButton rb in nutSize)
            {
                if (rb.Checked) return (KichCo)rb.Tag;
            }
            return null;
        }

        private List<Topping> ToppingDangChon()
        {
            List<Topping> ds = new List<Topping>();
            foreach (int i in clbTopping.CheckedIndices) ds.Add(dsTopping[i]);
            return ds;
        }

        private DongGioHang DungDong(List<Topping> toppings)
        {
            DongGioHang d = new DongGioHang();
            d.SanPham = sanPham;
            d.KichCo = SizeDangChon();
            d.Toppings = toppings;
            d.SoLuong = (int)nudSoLuong.Value;
            d.GhiChu = string.IsNullOrWhiteSpace(txtGhiChu.Text) ? null : txtGhiChu.Text.Trim();
            return d;
        }

        private void TinhLai()
        {
            if (sanPham == null) return;
            lblThanhTien.Text = Theme.Tien(DungDong(ToppingDangChon()).ThanhTien);
            if (lblSizeAnh != null)
            {
                var size = SizeDangChon();
                lblSizeAnh.Text = size == null ? sanPham.Ten : "Size " + size.Ma + " · " + size.Ten;
            }
        }

        // ItemCheck chạy TRƯỚC khi trạng thái ô tick đổi, nên tính lại sau khi form xử lý xong
        private void clbTopping_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (IsHandleCreated) BeginInvoke(new Action(TinhLai));
        }

        private void nudSoLuong_ValueChanged(object sender, EventArgs e)
        {
            TinhLai();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            Ket = DungDong(ToppingDangChon());
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
