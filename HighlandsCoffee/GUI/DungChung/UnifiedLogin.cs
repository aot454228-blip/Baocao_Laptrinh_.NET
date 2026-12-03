using Highlands.BUS;
using HighlandsBanHang;
using HighlandsBanHang.Data;
using HighlandsBanHang.Forms;
using HighlandsBanHang.Models;
using HighlandsBanHang.Services;
using HighlandsKhachHang;

namespace HighlandsApp;
internal enum LoginRole { Customer, Employee, Manager }

internal sealed class UnifiedLogin : Form
{
    private readonly TextBox username = new() { MaxLength = 50, Font = new Font("Segoe UI", 12), BorderStyle = BorderStyle.FixedSingle };
    private readonly TextBox password = new() { MaxLength = 128, Font = new Font("Segoe UI", 12), BorderStyle = BorderStyle.FixedSingle, UseSystemPasswordChar = true };
    private readonly Label message = new() { AutoSize = true, ForeColor = Theme.Err, Font = new Font("Segoe UI", 10), UseMnemonic = false };
    private readonly Button submit;
    public LoginRole Role { get; private set; }
    public long CustomerId { get; private set; }

    public UnifiedLogin()
    {
        Text = "Highlands Coffee | Đăng nhập";
        ShowIcon = false;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Font = new Font("Segoe UI", 11);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.Sizable;
        ClientSize = new Size(760, 680);
        MinimumSize = new Size(420, 420);
        MaximizeBox = true;
        BackColor = Color.White;

        // Một cột, chiều cao theo nội dung chữ, không dùng logo bitmap hay vị trí tuyệt đối cho từng nhãn.
        var scroll = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Color.White };
        Controls.Add(scroll);
        var stack = new FlowLayoutPanel
        {
            AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.TopDown, WrapContents = false,
            BackColor = Color.White, Margin = Padding.Empty, Padding = Padding.Empty
        };
        scroll.Controls.Add(stack);
        var brand = LabelFor("HIGHLANDS COFFEE", 20, true);
        brand.ForeColor = Theme.Brand;
        var heading = LabelFor("Đăng nhập", 27, true);
        var subtitle = LabelFor("Nhập tài khoản và mật khẩu. Hệ thống tự mở phân hệ phù hợp.", 11, false);
        subtitle.ForeColor = Theme.Muted;
        stack.Controls.Add(brand);
        stack.Controls.Add(heading);
        stack.Controls.Add(subtitle);
        stack.Controls.Add(LabelFor("Tên đăng nhập", 11, true));
        stack.Controls.Add(username);
        stack.Controls.Add(LabelFor("Mật khẩu", 11, true));
        stack.Controls.Add(password);
        var show = new CheckBox { Text = "Hiện mật khẩu", AutoSize = true, ForeColor = Theme.Muted, UseMnemonic = false };
        show.CheckedChanged += (s, e) => password.UseSystemPasswordChar = !show.Checked;
        stack.Controls.Add(show);
        stack.Controls.Add(message);
        submit = MakeButton("ĐĂNG NHẬP", true);
        submit.Click += (s, e) => SignIn();
        stack.Controls.Add(submit);
        AcceptButton = submit;
        var register = MakeButton("Đăng ký tài khoản", false);
        register.Click += (s, e) =>
        {
            try { var name = CustomerModule.Register(this); if (name != null) { username.Text = name; password.Clear(); password.Focus(); message.Text = ""; } }
            catch (Exception ex) { message.Text = ex.Message; }
        };
        stack.Controls.Add(register);
        if (NhanVienBUS.Dem() == 0)
        {
            var setup = MakeButton("Thiết lập quản lý lần đầu", false);
            setup.Click += (s, e) => { if (Startup.ThietLapLanDau()) { setup.Visible = false; message.Text = "Đã tạo tài khoản quản lý. Hãy đăng nhập."; } };
            stack.Controls.Add(setup);
        }
        bool fitting = false;
        void Fit()
        {
            if (fitting || scroll.ClientSize.Width <= 0) return;
            fitting = true;
            try
            {
                int pad = LayoutHelper.Px(this, 20);
                int available = Math.Max(1, scroll.ClientSize.Width - SystemInformation.VerticalScrollBarWidth);
                int width = Math.Max(1, Math.Min(LayoutHelper.Px(this, 480), available - 2 * pad));
                stack.SuspendLayout();
                stack.MaximumSize = new Size(width, 0);
                stack.MinimumSize = new Size(width, 0);
                foreach (Control c in stack.Controls)
                {
                    int v = LayoutHelper.Px(this, c is TextBox || c is Button ? 6 : 4);
                    c.Margin = new Padding(0, v, 0, v);
                    if (c is Label || c is CheckBox)
                        c.MaximumSize = new Size(width, 0); // tự xuống dòng, không cắt chữ
                    else
                    {
                        c.Width = width;
                        if (c is Button b)
                        {
                            var measured = TextRenderer.MeasureText(b.Text, b.Font, new Size(Math.Max(1, width - 20), 10000), TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
                            b.Height = Math.Max(LayoutHelper.Px(this, 44), measured.Height + LayoutHelper.Px(this, 16));
                        }
                    }
                }
                stack.ResumeLayout(true);
                int y = Math.Max(pad, (scroll.ClientSize.Height - stack.Height) / 2);
                // Giữ vị trí cuộn của người dùng khi nội dung thông báo thay đổi.
                var offset = scroll.AutoScrollPosition;
                stack.Location = new Point(Math.Max(pad, (available - width) / 2) + offset.X, y + offset.Y);
                scroll.AutoScrollMinSize = new Size(0, stack.Height + 2 * pad);
            }
            finally { fitting = false; }
        }
        scroll.SizeChanged += (s, e) => Fit();
        stack.SizeChanged += (s, e) => Fit();
        message.TextChanged += (s, e) => Fit();
        Shown += (s, e) =>
        {
            var area = Screen.FromControl(this).WorkingArea;
            MinimumSize = new Size(Math.Min(MinimumSize.Width, area.Width), Math.Min(MinimumSize.Height, area.Height));
            Size = new Size(Math.Min(Width, area.Width), Math.Min(Height, area.Height));
            CenterToScreen(); Fit(); username.Focus();
        };
        Fit();
    }

    private static Label LabelFor(string text, int size, bool bold) => new()
    {
        Text = text, AutoSize = true, ForeColor = Theme.Chu, UseMnemonic = false,
        Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular)
    };

    private static Button MakeButton(string text, bool primary)
    {
        var b = new Button { Text = text, FlatStyle = FlatStyle.Flat, UseVisualStyleBackColor = false,
            BackColor = primary ? Theme.Brand : Color.White, ForeColor = primary ? Color.White : Theme.Brand,
            Font = new Font("Segoe UI", 11, FontStyle.Bold), Cursor = Cursors.Hand, UseMnemonic = false };
        b.FlatAppearance.BorderColor = Theme.Brand;
        return b;
    }

    private void SignIn()
    {
        message.Text=""; PhienLamViec.DangXuat();
        submit.Enabled=false; Cursor=Cursors.WaitCursor;
        try
        {
            string ten = username.Text.Trim();
            if(string.IsNullOrWhiteSpace(ten)||string.IsNullOrEmpty(password.Text)) { message.Text="Vui lòng nhập tên đăng nhập và mật khẩu."; return; }
            var result = TaiKhoanBUS.DangNhap(ten, password.Text);
            if (result.LaKhachHang)
            {
                CustomerId = result.MaKhachHang;
                Role = LoginRole.Customer;
            }
            else
            {
                Role = result.NhanVien.VaiTro == VaiTro.QuanLy ? LoginRole.Manager : LoginRole.Employee;
                PhienLamViec.DangNhap(result.NhanVien);
            }
            password.Clear();DialogResult=DialogResult.OK;Close();
        }
        catch(Exception ex) { message.Text=ex.Message;password.Clear();password.Focus(); }
        finally { Cursor=Cursors.Default;submit.Enabled=true; }
    }
}
