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
 void MenuPage()
 {
     products=MenuBUS.LaySanPham();categories=MenuBUS.LayDanhMuc();Page("Thực đơn Highlands","Thực đơn","Chọn món yêu thích và thưởng thức theo cách của bạn.");
     var hero=new Panel{Dock=DockStyle.Top,Height=96,BackColor=Theme.Brand};
     var heroTitle=Ui.Label("Hương vị Highlands",22,true);heroTitle.ForeColor=Color.White;heroTitle.Location=new Point(20,10);hero.Controls.Add(heroTitle);
     var heroSub=Ui.Label("Cà phê, trà và những món ngon đang chờ bạn khám phá.",10);heroSub.ForeColor=Color.FromArgb(255,225,225);heroSub.Location=new Point(22,53);heroSub.AutoSize=false;heroSub.AutoEllipsis=true;hero.Controls.Add(heroSub);void FitHero(){heroSub.Width=Math.Max(1,hero.ClientSize.Width-heroSub.Left-LayoutHelper.Px(hero,20));heroSub.Height=LayoutHelper.Px(hero,26);}hero.SizeChanged+=(s,e)=>FitHero();FitHero();UiHelper.BoGocPanel(hero,12);
     var bar=Ui.Bar();bar.Height=70;bar.WrapContents=true;var search=Ui.Text();UiHelper.GoiY(search,"Tìm tên sản phẩm...");bar.Controls.Add(Ui.Input(search,230,42));
     var filter=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Width=170,Font=new Font("Segoe UI",11),Margin=new Padding(6,12,6,5)};filter.Items.Add("Tất cả danh mục");foreach(var c in categories)filter.Items.Add(c.Ten);filter.SelectedIndex=0;bar.Controls.Add(filter);bar.Controls.Add(Ui.Button("Làm mới",MenuPage,false));bar.Controls.Add(Ui.Button("Giỏ hàng ("+cart.TongSoLy+")",CartPage));
     var count=Ui.Muted("",10);count.Dock=DockStyle.Top;count.AutoSize=false;count.Height=36;count.TextAlign=ContentAlignment.MiddleLeft;
     var cards=new FlowLayoutPanel{Dock=DockStyle.Fill,AutoScroll=true,Padding=new Padding(0,0,0,12),BackColor=Theme.Nen,WrapContents=true};
     bool sizing=false;
     void FitCards(){if(sizing||cards.IsDisposed)return;sizing=true;try{
         int gap=LayoutHelper.Px(cards,12),min=LayoutHelper.Px(cards,210);
         int available=Math.Max(1,cards.ClientSize.Width-cards.Padding.Horizontal-SystemInformation.VerticalScrollBarWidth-4);
         int cols=Math.Max(1,Math.Min(5,available/(min+gap)));
         int width=Math.Max(1,available/cols-gap);
         cards.SuspendLayout();try{foreach(Control c in cards.Controls)if(c is OBo&&c.Width!=width)c.Width=width;}finally{cards.ResumeLayout();}
     }finally{sizing=false;}}
     cards.SizeChanged+=(s,e)=>FitCards();
     void FitBar(){int width=Math.Max(1,bar.ClientSize.Width-bar.Padding.Horizontal-SystemInformation.VerticalScrollBarWidth);int rows=1,used=0,rowHeight=0;foreach(Control c in bar.Controls){int cw=c.Width+c.Margin.Horizontal;rowHeight=Math.Max(rowHeight,c.Height+c.Margin.Vertical);if(used>0&&used+cw>width){rows++;used=0;}used+=cw;}int h=bar.Padding.Vertical+rows*rowHeight+4;if(bar.Height!=h)bar.Height=h;}
     bar.SizeChanged+=(s,e)=>FitBar();
     content.Controls.Add(cards);content.Controls.Add(count);content.Controls.Add(bar);content.Controls.Add(hero);
     void Draw()
     {
         cards.SuspendLayout();try{while(cards.Controls.Count>0)cards.Controls[0].Dispose();var query=UiHelper.BoDau(search.Text);
         var visible=products.Where(x=>(filter.SelectedIndex<=0||x.DanhMucId==categories[filter.SelectedIndex-1].Id)&&UiHelper.BoDau(x.Ten).Contains(query)).ToList();count.Text=visible.Count+" sản phẩm  •  Giá hiển thị chưa bao gồm tùy chọn";
         if(visible.Count==0){cards.Controls.Add(Ui.Muted("Không tìm thấy sản phẩm phù hợp. Hãy thử tên hoặc danh mục khác.",12));return;}
         foreach(var sp in visible)
         {
             int P(int n)=>LayoutHelper.Px(cards,n);
             var card=new OBo{Width=P(224),Height=P(304),BackColor=Color.White,Margin=new Padding(P(6),P(4),P(6),P(12)),BanKinh=P(12)};
             var photo=new PictureBox{Left=12,Top=12,Width=200,Height=146,SizeMode=PictureBoxSizeMode.Zoom,BackColor=Color.FromArgb(250,246,241),Cursor=Cursors.Hand};
             photo.Paint+=(s,e)=>{if(photo.Image==null)TextRenderer.DrawText(e.Graphics,"HIGHLANDS\nCOFFEE",photo.Font,photo.ClientRectangle,Theme.Brand,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.WordBreak);};card.Controls.Add(photo);UiHelper.BoGocPanel(photo,8);photo.Click+=(s,e)=>Ui.Run(()=>Choose(sp,null));if(!string.IsNullOrEmpty(sp.HinhAnh))LoadImage(photo,sp.HinhAnh);
             var category=Ui.Muted(sp.DanhMuc??"Thực đơn",9);category.AutoSize=false;category.SetBounds(13,164,198,20);category.AutoEllipsis=true;card.Controls.Add(category);
             var title=Ui.Label(sp.Ten,11,true);title.AutoSize=false;title.SetBounds(13,185,198,40);title.AutoEllipsis=true;card.Controls.Add(title);
             var price=Ui.Label(Theme.Tien(sp.Gia),13,true);price.ForeColor=Theme.Brand;price.Location=new Point(12,226);card.Controls.Add(price);
             var add=Ui.Button("Chi tiết  /  Thêm món",()=>Choose(sp,null));add.SetBounds(12,258,200,32);card.Controls.Add(add);
             void FitCard(){int pad=P(12),w=Math.Max(1,card.ClientSize.Width-2*pad);photo.SetBounds(pad,P(12),w,P(146));category.SetBounds(pad,P(164),w,P(20));title.SetBounds(pad,P(185),w,P(40));price.Location=new Point(pad,P(226));add.SetBounds(pad,P(258),w,P(36));}
             card.SizeChanged+=(s,e)=>FitCard();FitCard();cards.Controls.Add(card);
         }}finally{cards.ResumeLayout();FitCards();}
     }
     search.TextChanged+=(s,e)=>Draw();filter.SelectedIndexChanged+=(s,e)=>Draw();FitBar();Draw();
 }
 async void LoadImage(PictureBox p,string path){try{var im=await AnhLoader.LayAsync(path);if(!p.IsDisposed&&im!=null)p.Image=im;}catch{}}
 void Choose(SanPham sp,DongGioHang old){var fresh=MenuBUS.LaySanPham().FirstOrDefault(s=>s.Id==sp.Id)??throw new InvalidOperationException("Sản phẩm không còn bán.");bool options=MenuBUS.CoTuyChon(fresh);using var f=new FormChonMon(fresh,options?MenuBUS.LayKichCo():new(),options?MenuBUS.LayTopping():new(),old);if(f.ShowDialog(this)==DialogResult.OK){orderKey=null;if(old==null){cart.Them(f.Ket);Ui.Info("Đã thêm vào giỏ.");MenuPage();}else{cart.Thay(old,f.Ket);CartPage();}}}
 // Both order views use the same product image paths as the menu.
}
