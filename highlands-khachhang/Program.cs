using System;
using System.Windows.Forms;
using HighlandsBanHang;
using HighlandsBanHang.Forms;
namespace HighlandsKhachHang;
internal static class Program
{
 [STAThread] static void Main()
 {
  ApplicationConfiguration.Initialize();
  LogoHelper.ChuanBi();
  try {
   if(!Startup.KetNoiVaCaiDat())return;
   CustomerModule.Install();
   while(true){using var login=new LoginForm();if(login.ShowDialog()!=DialogResult.OK)return;if(!CustomerModule.Run(login.UserId))return;}
  } catch(Exception ex){MessageBox.Show(ex.Message,"Highlands - Lỗi",MessageBoxButtons.OK,MessageBoxIcon.Error);}
 }
}
