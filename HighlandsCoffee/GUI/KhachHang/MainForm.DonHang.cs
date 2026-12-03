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
 void OrdersPage(){Page("Đơn hàng của tôi","Đơn hàng của tôi","Theo dõi trạng thái và xem lại các đơn đã đặt.");
        var g=Ui.Grid();g.DataSource=KhachBUS.Orders(user);content.Controls.Add(g);var bar=Ui.Bar();
        content.Controls.Add(bar);long Id()=>Convert.ToInt64(Ui.Selected(g));bar.Controls.Add(Ui.Button("Làm mới",OrdersPage,false));
        bar.Controls.Add(Ui.Button("Chi tiết",()=>{using var f=new Form{Text="Chi tiết đơn #"+Id(),StartPosition=FormStartPosition.CenterParent,Size=new Size(850,480),BackColor=Theme.Nen,Padding=new Padding(16),Font=new Font("Segoe UI",10)};var d=Ui.Grid();d.DataSource=KhachBUS.Details(user,Id());f.Controls.Add(d);f.ShowDialog(this);}));
        bar.Controls.Add(Ui.Button("Hủy đơn",()=>{if(Ui.Ask("Hủy đơn đang chờ xác nhận?")){KhachBUS.Cancel(user,Id());OrdersPage();}},false));
        var timer=new System.Windows.Forms.Timer{Interval=5000};timer.Tick+=(s,e)=>{try{long id=g.CurrentRow==null?0:Id();
                g.DataSource=KhachBUS.Orders(user);foreach(DataGridViewRow row in g.Rows)if(Convert.ToInt64(row.Cells[0].Value)==id){g.CurrentCell=row.Cells[0];
                    break;}}catch{}};g.Disposed+=(s,e)=>timer.Dispose();timer.Start();}
}
