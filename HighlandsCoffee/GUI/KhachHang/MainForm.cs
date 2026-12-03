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
internal sealed partial class MainForm:Form
{
 readonly long user; readonly GioHang cart=new(); KhuyenMai promo; string orderKey;
 readonly Panel content=new(){Dock=DockStyle.Fill,Padding=new Padding(20),BackColor=Theme.Nen};
 readonly Label heading=Ui.Label("Thực đơn",20,true), customer=Ui.Label("",11,true), subtitle=Ui.Muted("");
    
 readonly FlowLayoutPanel nav=new(){Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,WrapContents=false,Padding=new Padding(14,18,14,8),BackColor=Theme.Brand,AutoScroll=true};
    
 readonly Dictionary<string,NutMenu> navButtons=new();
 readonly Label sidebarName=new(){AutoSize=false,Font=new Font("Segoe UI",10.5f,FontStyle.Bold),ForeColor=Color.White,BackColor=Color.Transparent,TextAlign=ContentAlignment.MiddleLeft,AutoEllipsis=true,UseMnemonic=false};
    
 List<SanPham> products=new(); List<DanhMuc> categories=new(); public bool Logout{get;private set;
        }
 public MainForm(long id)
 {
     Icon=LogoHelper.BieuTuong;user=id;Text="Highlands Coffee | Khách hàng";StartPosition=FormStartPosition.CenterScreen;
        WindowState=FormWindowState.Maximized;MinimumSize=new Size(880,560);Font=new Font("Segoe UI",10);
        BackColor=Theme.Nen;AutoScaleMode=AutoScaleMode.Dpi;
     // Reuse the same sidebar controls and spacing as the employee module.
     var shell=new Panel{Dock=DockStyle.Left,Width=248,BackColor=Theme.Brand};
     var logo=new Panel{Dock=DockStyle.Top,Height=100,BackColor=Theme.Brand};
     logo.Paint+=(s,e)=>LogoHelper.Ve(e.Graphics,new Rectangle(LayoutHelper.Px(logo,14),LayoutHelper.Px(logo,7),Math.Max(1,logo.Width-LayoutHelper.Px(logo,28)),Math.Max(1,logo.Height-LayoutHelper.Px(logo,14))),true);
        
     var foot=new Panel{Dock=DockStyle.Bottom,Height=152,BackColor=Theme.Brand};
     var role=new Label{Text="Khách hàng",AutoSize=false,Font=new Font("Segoe UI",9),ForeColor=Color.FromArgb(254,202,202),BackColor=Color.Transparent,TextAlign=ContentAlignment.MiddleLeft,AutoEllipsis=true};
        
     var outButton=SidebarButton("Đăng xuất",BieuTuong.DangXuat,()=>{if(!cart.Rong&&!Ui.Ask("Giỏ hàng chưa đặt sẽ bị xóa. Đăng xuất?"))return;Logout=true;Close();});
        
     outButton.TabIndex=6;
     foot.Controls.Add(sidebarName);foot.Controls.Add(role);foot.Controls.Add(outButton);
     void FitFooter(){int P(int n)=>LayoutHelper.Px(foot,n);int w=Math.Max(1,foot.ClientSize.Width-P(80));
            sidebarName.SetBounds(P(68),P(16),w,P(22));role.SetBounds(P(68),P(40),w,P(20));outButton.SetBounds(P(14),Math.Max(P(68),foot.ClientSize.Height-P(64)),Math.Max(1,foot.ClientSize.Width-P(28)),P(46));
            }
     foot.SizeChanged+=(s,e)=>FitFooter();foot.HandleCreated+=(s,e)=>FitFooter();
     foot.Paint+=(s,e)=>{
         int P(int n)=>LayoutHelper.Px(foot,n);var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;
            
         using(var pen=new Pen(Color.FromArgb(70,255,255,255)))g.DrawLine(pen,P(16),0,foot.Width-P(16),0);
            
         var av=new Rectangle(P(16),P(14),P(44),P(44));using(var brush=new SolidBrush(Color.White))g.FillEllipse(brush,av);
            
         var name=sidebarName.Text.Trim();string initial=name.Length==0?"?":name.Substring(name.LastIndexOf(' ')+1,1).ToUpperInvariant();
            
         using var f=new Font("Segoe UI",15,FontStyle.Bold);TextRenderer.DrawText(g,initial,f,av,Theme.Brand,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.NoPadding);
            
     };
     sidebarName.Cursor=role.Cursor=Cursors.Hand;sidebarName.Click+=(s,e)=>Ui.Run(ProfilePage);role.Click+=(s,e)=>Ui.Run(ProfilePage);
        
     shell.Controls.Add(nav);shell.Controls.Add(foot);shell.Controls.Add(logo);
     FitFooter();
     var top=new Panel{Dock=DockStyle.Top,Height=84,BackColor=Color.White,Padding=new Padding(22,12,22,12)};
        
     heading.AutoSize=false;heading.AutoEllipsis=true;heading.TextAlign=ContentAlignment.MiddleLeft;
        
     subtitle.AutoSize=false;subtitle.AutoEllipsis=true;subtitle.TextAlign=ContentAlignment.MiddleLeft;
        
     customer.AutoSize=false;customer.TextAlign=ContentAlignment.MiddleRight;customer.AutoEllipsis=true;
        customer.ForeColor=Theme.Brand;
     void FitTop(){int pad=LayoutHelper.Px(top,20), gap=LayoutHelper.Px(top,12);int w=Math.Max(1,top.ClientSize.Width-2*pad);
            int name=Math.Min(LayoutHelper.Px(top,250),w/3);int text=Math.Max(1,w-name-gap);heading.SetBounds(pad,LayoutHelper.Px(top,8),text,LayoutHelper.Px(top,38));
            subtitle.SetBounds(pad,LayoutHelper.Px(top,47),text,LayoutHelper.Px(top,27));customer.SetBounds(pad+text+gap,0,name,top.ClientSize.Height);
            }
     top.SizeChanged+=(s,e)=>FitTop();
     top.Controls.Add(heading);top.Controls.Add(subtitle);top.Controls.Add(customer);
     Controls.Add(content);Controls.Add(top);Controls.Add(shell);FitTop();
     Nav("Thực đơn",BieuTuong.BanHang,MenuPage);Nav("Giỏ hàng",BieuTuong.GioHang,CartPage);Nav("Đơn hàng của tôi",BieuTuong.DonHang,OrdersPage);
        Nav("Thông tin cá nhân",BieuTuong.CaNhan,ProfilePage);Nav("Đánh giá & phản hồi",BieuTuong.DanhGia,ReviewPage);
        
     void FitNav(){int required=nav.Padding.Vertical+nav.Controls.Cast<Control>().Sum(c=>c.Height+c.Margin.Vertical);
            int reserve=required>nav.ClientSize.Height?SystemInformation.VerticalScrollBarWidth:0;
            int width=Math.Max(1,shell.ClientSize.Width-nav.Padding.Horizontal-reserve);foreach(Control c in nav.Controls)if(c.Width!=width)c.Width=width;
            }
     nav.SizeChanged+=(s,e)=>FitNav();nav.HandleCreated+=(s,e)=>FitNav();Shown+=(s,e)=>{FitFooter();
            FitNav();};FitNav();
     RefreshName();MenuPage();
 }
 void RefreshName(){string name=KhachBUS.Profile(user).HoTen;customer.Text="Xin chào, "+name;sidebarName.Text=name;
        sidebarName.Parent?.Invalidate();}
 NutMenu SidebarButton(string title,BieuTuong icon,Action action)
 {
     var b=new NutMenu{Text=title,AccessibleName=title,BieuTuong=icon,Size=new Size(220,46),BackColor=Theme.Brand,Margin=new Padding(0,0,0,6)};
        
     b.Click+=(s,e)=>Ui.Run(action);return b;
 }
 void Nav(string title,BieuTuong icon,Action a){var b=SidebarButton(title,icon,a);b.TabIndex=navButtons.Count;
        navButtons.Add(title,b);nav.Controls.Add(b);}
 void Page(string title,string active="",string desc="")
 {
     heading.Text=title;subtitle.Text=desc;while(content.Controls.Count>0)content.Controls[0].Dispose();
        
     foreach(var pair in navButtons)pair.Value.Chon=pair.Key==(active==""?title:active);
     navButtons["Giỏ hàng"].SoDem=cart.TongSoLy;
     navButtons["Giỏ hàng"].AccessibleName="Giỏ hàng ("+cart.TongSoLy+")";
 }
}
