using Highlands.BUS;
using System;
using System.Windows.Forms;
namespace HighlandsKhachHang;
public static class CustomerModule
{
    public static void Install()=>KhachBUS.Install();
    public static long Authenticate(string username,string password)=>KhachBUS.Login(username,password);
    
    public static bool Run(long id){using var main=new MainForm(id);Application.Run(main);return main.Logout;
        }
    public static string Register(IWin32Window owner)
    {
            using var f=new Fields("Đăng ký tài khoản",580);var name=f.Field("Họ và tên");var phone=f.Field("Số điện thoại","",20);
        var addr=f.Field("Địa chỉ","",300);var login=f.Field("Tên đăng nhập","",50);var pass=f.Field("Mật khẩu","",128,true);
        var again=f.Field("Nhập lại mật khẩu","",128,true);
            f.Finish("Đăng ký",()=>{if(pass.Text!=again.Text)throw new InvalidOperationException("Mật khẩu không khớp.");KhachBUS.Register(login.Text,pass.Text,name.Text,phone.Text,addr.Text);});
        if(f.ShowDialog(owner)==DialogResult.OK){Ui.Info("Đăng ký thành công. Hãy đăng nhập.");return login.Text;
            }return null;
    }
}
