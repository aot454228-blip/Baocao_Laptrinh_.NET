using Highlands.BUS;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using HighlandsBanHang.Data;
using HighlandsBanHang.Forms;
using HighlandsBanHang.Models;
using HighlandsBanHang.Services;
namespace HighlandsKhachHang;
internal sealed partial class MainForm
{
 void ProfilePage(){Page("Thông tin cá nhân","Thông tin cá nhân","Quản lý hồ sơ và bảo mật tài khoản của bạn.");
        var r=KhachBUS.Profile(user);var p=new FlowLayoutPanel{Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,WrapContents=false,Padding=new Padding(30,22,20,20),AutoScroll=true,BackColor=Color.White};
        content.Controls.Add(p);LayoutHelper.CenterStack(p,520,22);p.Controls.Add(Ui.Label("Hồ sơ của bạn",20,true));
        p.Controls.Add(Ui.Muted("Tên đăng nhập: "+r.TenDangNhap,11));TextBox Field(string label,string value,int max){p.Controls.Add(Ui.Label(label,10,true));
            var t=Ui.Text(value,max);p.Controls.Add(Ui.Input(t,440));return t;}var name=Field("Họ tên",r.HoTen,100);
        var phone=Field("Số điện thoại",r.SoDienThoai,20);var addr=Field("Địa chỉ",r.DiaChi,300);
        p.Controls.Add(Ui.Button("Lưu thay đổi",()=>{KhachBUS.Update(user,name.Text,phone.Text,addr.Text);RefreshName();Ui.Info("Đã cập nhật.");}));
        p.Controls.Add(Ui.Button("Đổi mật khẩu",()=>{using var f=new Fields("Đổi mật khẩu",380);var old=f.Field("Mật khẩu hiện tại","",128,true);var pw=f.Field("Mật khẩu mới","",128,true);var again=f.Field("Nhập lại mật khẩu","",128,true);f.Finish("Lưu mật khẩu",()=>{if(pw.Text!=again.Text)throw new InvalidOperationException("Mật khẩu không khớp.");KhachBUS.ChangePassword(user,old.Text,pw.Text);});if(f.ShowDialog(this)==DialogResult.OK)Ui.Info("Đã đổi mật khẩu.");},false));
        }
}
