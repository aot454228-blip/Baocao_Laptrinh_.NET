using HighlandsBanHang;
using HighlandsBanHang.Forms;
using HighlandsWinForms.Forms;
namespace HighlandsWinForms;
internal static class Program
{
    [STAThread] static void Main()
    {
        ApplicationConfiguration.Initialize();
        LogoHelper.ChuanBi();
        if(!Startup.KetNoiVaCaiDat()) return;
        Application.Run(new FormChinh());
    }
}
