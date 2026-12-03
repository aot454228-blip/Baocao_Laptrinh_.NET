using HighlandsBanHang;
using HighlandsBanHang.Forms;
using HighlandsBanHang.Services;
using HighlandsKhachHang;
using HighlandsWinForms.Forms;

namespace HighlandsApp;
internal static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (s,e) => MessageBox.Show(e.Exception.Message,"Highlands Coffee",MessageBoxButtons.OK,MessageBoxIcon.Error);
        LogoHelper.ChuanBi();
        try
        {
            if (!Startup.KetNoiVaCaiDat()) return;
            CustomerModule.Install();
            if (Array.Exists(args, a => string.Equals(a, "--setup-demo-accounts", StringComparison.OrdinalIgnoreCase)))
            {
                if (!DemoAccountSetup.Run()) return;
            }
            while (true)
            {
                using var login = new UnifiedLogin();
                if (login.ShowDialog() != DialogResult.OK) return;
                bool logout = false;
                try
                {
                    if (login.Role == LoginRole.Customer)
                        logout = CustomerModule.Run(login.CustomerId);
                    else if (login.Role == LoginRole.Manager)
                    {
                        using var main = FormChinh.TaoKhungKeThua();
                        Application.Run(main);
                        logout = main.YeuCauDangXuat;
                    }
                    else
                    {
                        using var main = new FormKhung();
                        Application.Run(main);
                        logout = main.YeuCauDangXuat;
                    }
                }
                finally { PhienLamViec.DangXuat(); }
                if (!logout) return;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message,"Highlands Coffee - Lỗi",MessageBoxButtons.OK,MessageBoxIcon.Error);
        }
    }
}
