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
 void Checkout()
 {
     if(cart.Rong)throw new InvalidOperationException("Giỏ hàng trống.");
     var r=KhachBUS.Profile(user);long discount=promo?.TinhGiam(cart.TamTinh)??0;
     var summary=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=4,BackColor=Color.White,Padding=new Padding(10)};
        
     summary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
     summary.RowStyles.Add(new RowStyle(SizeType.AutoSize));summary.RowStyles.Add(new RowStyle(SizeType.Percent,100));
        summary.RowStyles.Add(new RowStyle(SizeType.AutoSize));summary.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        
     var caption=Ui.Label("Đơn hàng của bạn  •  "+cart.TongSoLy+" món",14,true);summary.Controls.Add(caption,0,0);
        
     var items=CartGrid(true);summary.Controls.Add(items,0,1);
     var subtotal=Ui.Muted("Tạm tính: "+Theme.Tien(cart.TamTinh)+"\nGiảm giá: "+Theme.Tien(discount),10);
        summary.Controls.Add(subtotal,0,2);
     var total=Ui.Label("Tổng: "+Theme.Tien(cart.TamTinh-discount),15,true);total.ForeColor=Theme.Brand;
        summary.Controls.Add(total,0,3);
     using var f=new Fields("Thông tin nhận hàng",610,summary);
     var name=f.Field("Người nhận",r.HoTen);var phone=f.Field("Số điện thoại",r.SoDienThoai,20);
        var addr=f.Field("Địa chỉ giao hàng",r.DiaChi,300);var note=f.Field("Ghi chú","",500);
     f.Add(Ui.Label("Phương thức thanh toán"));var method=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Width=390,Font=new Font("Segoe UI",11),Margin=new Padding(4,4,4,12)};
        method.Items.AddRange(new object[]{"Tiền mặt khi nhận hàng","Chuyển khoản (nhân viên xác nhận)"});
        method.SelectedIndex=0;f.Add(method);
     long id=0;f.Finish("Xác nhận đặt hàng",()=>{orderKey??=Guid.NewGuid().ToString("N");id=KhachBUS.Order(user,cart,name.Text,phone.Text,addr.Text,note.Text,method.SelectedIndex==0?"TIEN_MAT":"CHUYEN_KHOAN",promo,orderKey);});
        
     if(f.ShowDialog(this)==DialogResult.OK){cart.XoaHet();promo=null;orderKey=null;Ui.Info("Đã gửi đơn #"+id+". Chờ nhân viên xác nhận; chưa ghi nhận thanh toán.");
            OrdersPage();}
 }
}
