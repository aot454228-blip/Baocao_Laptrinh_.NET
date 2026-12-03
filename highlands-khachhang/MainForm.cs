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
internal sealed class MainForm:Form
{
 readonly long user; readonly GioHang cart=new(); KhuyenMai promo; string orderKey;
 readonly Panel content=new(){Dock=DockStyle.Fill,Padding=new Padding(20),BackColor=Theme.Nen};
 readonly Label heading=Ui.Label("Thực đơn",20,true), customer=Ui.Label("",11,true), subtitle=Ui.Muted("");
 readonly FlowLayoutPanel nav=new(){Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,WrapContents=false,Padding=new Padding(14,18,14,8),BackColor=Theme.Brand,AutoScroll=true};
 readonly Dictionary<string,NutMenu> navButtons=new();
 readonly Label sidebarName=new(){AutoSize=false,Font=new Font("Segoe UI",10.5f,FontStyle.Bold),ForeColor=Color.White,BackColor=Color.Transparent,TextAlign=ContentAlignment.MiddleLeft,AutoEllipsis=true,UseMnemonic=false};
 List<SanPham> products=new(); List<DanhMuc> categories=new(); public bool Logout{get;private set;}
 public MainForm(long id)
 {
     Icon=LogoHelper.BieuTuong;user=id;Text="Highlands Coffee | Khách hàng";StartPosition=FormStartPosition.CenterScreen;WindowState=FormWindowState.Maximized;MinimumSize=new Size(880,560);Font=new Font("Segoe UI",10);BackColor=Theme.Nen;AutoScaleMode=AutoScaleMode.Dpi;
     // Reuse the same sidebar controls and spacing as the employee module.
     var shell=new Panel{Dock=DockStyle.Left,Width=248,BackColor=Theme.Brand};
     var logo=new Panel{Dock=DockStyle.Top,Height=100,BackColor=Theme.Brand};
     logo.Paint+=(s,e)=>LogoHelper.Ve(e.Graphics,new Rectangle(LayoutHelper.Px(logo,14),LayoutHelper.Px(logo,7),Math.Max(1,logo.Width-LayoutHelper.Px(logo,28)),Math.Max(1,logo.Height-LayoutHelper.Px(logo,14))),true);
     var foot=new Panel{Dock=DockStyle.Bottom,Height=152,BackColor=Theme.Brand};
     var role=new Label{Text="Khách hàng",AutoSize=false,Font=new Font("Segoe UI",9),ForeColor=Color.FromArgb(254,202,202),BackColor=Color.Transparent,TextAlign=ContentAlignment.MiddleLeft,AutoEllipsis=true};
     var outButton=SidebarButton("Đăng xuất",BieuTuong.DangXuat,()=>{if(!cart.Rong&&!Ui.Ask("Giỏ hàng chưa đặt sẽ bị xóa. Đăng xuất?"))return;Logout=true;Close();});
     outButton.TabIndex=6;
     foot.Controls.Add(sidebarName);foot.Controls.Add(role);foot.Controls.Add(outButton);
     void FitFooter(){int P(int n)=>LayoutHelper.Px(foot,n);int w=Math.Max(1,foot.ClientSize.Width-P(80));sidebarName.SetBounds(P(68),P(16),w,P(22));role.SetBounds(P(68),P(40),w,P(20));outButton.SetBounds(P(14),Math.Max(P(68),foot.ClientSize.Height-P(64)),Math.Max(1,foot.ClientSize.Width-P(28)),P(46));}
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
     customer.AutoSize=false;customer.TextAlign=ContentAlignment.MiddleRight;customer.AutoEllipsis=true;customer.ForeColor=Theme.Brand;
     void FitTop(){int pad=LayoutHelper.Px(top,20), gap=LayoutHelper.Px(top,12);int w=Math.Max(1,top.ClientSize.Width-2*pad);int name=Math.Min(LayoutHelper.Px(top,250),w/3);int text=Math.Max(1,w-name-gap);heading.SetBounds(pad,LayoutHelper.Px(top,8),text,LayoutHelper.Px(top,38));subtitle.SetBounds(pad,LayoutHelper.Px(top,47),text,LayoutHelper.Px(top,27));customer.SetBounds(pad+text+gap,0,name,top.ClientSize.Height);}
     top.SizeChanged+=(s,e)=>FitTop();
     top.Controls.Add(heading);top.Controls.Add(subtitle);top.Controls.Add(customer);
     Controls.Add(content);Controls.Add(top);Controls.Add(shell);FitTop();
     Nav("Thực đơn",BieuTuong.BanHang,MenuPage);Nav("Giỏ hàng",BieuTuong.GioHang,CartPage);Nav("Đơn hàng của tôi",BieuTuong.DonHang,OrdersPage);Nav("Thông tin cá nhân",BieuTuong.CaNhan,ProfilePage);Nav("Đánh giá & phản hồi",BieuTuong.DanhGia,ReviewPage);
     void FitNav(){int required=nav.Padding.Vertical+nav.Controls.Cast<Control>().Sum(c=>c.Height+c.Margin.Vertical);int reserve=required>nav.ClientSize.Height?SystemInformation.VerticalScrollBarWidth:0;int width=Math.Max(1,shell.ClientSize.Width-nav.Padding.Horizontal-reserve);foreach(Control c in nav.Controls)if(c.Width!=width)c.Width=width;}
     nav.SizeChanged+=(s,e)=>FitNav();nav.HandleCreated+=(s,e)=>FitNav();Shown+=(s,e)=>{FitFooter();FitNav();};FitNav();
     RefreshName();MenuPage();
 }
 void RefreshName(){string name=Convert.ToString(KhachDAL.Profile(user)["ho_ten"]);customer.Text="Xin chào, "+name;sidebarName.Text=name;sidebarName.Parent?.Invalidate();}
 NutMenu SidebarButton(string title,BieuTuong icon,Action action)
 {
     var b=new NutMenu{Text=title,AccessibleName=title,BieuTuong=icon,Size=new Size(220,46),BackColor=Theme.Brand,Margin=new Padding(0,0,0,6)};
     b.Click+=(s,e)=>Ui.Run(action);return b;
 }
 void Nav(string title,BieuTuong icon,Action a){var b=SidebarButton(title,icon,a);b.TabIndex=navButtons.Count;navButtons.Add(title,b);nav.Controls.Add(b);}
 void Page(string title,string active="",string desc="")
 {
     heading.Text=title;subtitle.Text=desc;while(content.Controls.Count>0)content.Controls[0].Dispose();
     foreach(var pair in navButtons)pair.Value.Chon=pair.Key==(active==""?title:active);
     navButtons["Giỏ hàng"].SoDem=cart.TongSoLy;
     navButtons["Giỏ hàng"].AccessibleName="Giỏ hàng ("+cart.TongSoLy+")";
 }
 void MenuPage()
 {
     products=MenuDAL.LaySanPham();categories=MenuDAL.LayDanhMuc();Page("Thực đơn Highlands","Thực đơn","Chọn món yêu thích và thưởng thức theo cách của bạn.");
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
 void Choose(SanPham sp,DongGioHang old){var fresh=MenuDAL.LaySanPham().FirstOrDefault(s=>s.Id==sp.Id)??throw new InvalidOperationException("Sản phẩm không còn bán.");bool options=MenuDAL.CoTuyChon(fresh);using var f=new FormChonMon(fresh,options?MenuDAL.LayKichCo():new(),options?MenuDAL.LayTopping():new(),old);if(f.ShowDialog(this)==DialogResult.OK){orderKey=null;if(old==null){cart.Them(f.Ket);Ui.Info("Đã thêm vào giỏ.");MenuPage();}else{cart.Thay(old,f.Ket);CartPage();}}}
 // Both order views use the same product image paths as the menu.
 DataGridView CartGrid(bool compact=false)
 {
     var g=Ui.Grid();
     g.AutoGenerateColumns=false;
     g.AllowUserToResizeRows=false;
     g.RowTemplate.Height=LayoutHelper.Px(g,86);
     g.RowTemplate.MinimumHeight=g.RowTemplate.Height;
     var photo=new DataGridViewImageColumn{ Name="Photo",HeaderText="Hình ảnh",ImageLayout=DataGridViewImageCellLayout.Zoom,
         AutoSizeMode=DataGridViewAutoSizeColumnMode.None,Width=LayoutHelper.Px(g,90),SortMode=DataGridViewColumnSortMode.NotSortable };
     photo.DefaultCellStyle.Padding=new Padding(6);
     g.Columns.Add(photo);
     void AddColumn(string name,string title,float weight,int min,bool money=false)
     {
         var c=new DataGridViewTextBoxColumn{Name=name,HeaderText=title,FillWeight=weight,MinimumWidth=LayoutHelper.Px(g,min),SortMode=DataGridViewColumnSortMode.NotSortable};
         c.DefaultCellStyle.WrapMode=DataGridViewTriState.True;
         if(money){c.DefaultCellStyle.Alignment=DataGridViewContentAlignment.MiddleRight;c.DefaultCellStyle.Format="N0";c.DefaultCellStyle.FormatProvider=Theme.Vi;}
         if(name=="Qty")c.DefaultCellStyle.Alignment=DataGridViewContentAlignment.MiddleCenter;
         g.Columns.Add(c);
     }
     AddColumn("Product","Món",compact?170:145,compact?105:120);
     if(!compact)AddColumn("Options","Tùy chọn",175,100);
     AddColumn("Qty","SL",45,42);
     if(!compact)AddColumn("Price","Đơn giá",90,84,true);
     AddColumn("Amount","Thành tiền",100,85,true);
     g.Columns["Product"].DefaultCellStyle.Font=new Font("Segoe UI",10,FontStyle.Bold);
     var placeholder=new Bitmap(96,96);
     using(var graphics=Graphics.FromImage(placeholder))
     {
         graphics.Clear(Color.FromArgb(250,246,241));
         using var pen=new Pen(Theme.Brand,3);
         graphics.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
         graphics.DrawArc(pen,59,28,18,22,-90,180);graphics.DrawRectangle(pen,25,23,35,35);graphics.DrawLine(pen,19,64,70,64);
         using var font=new Font("Segoe UI",8,FontStyle.Regular);
         TextRenderer.DrawText(graphics,"Chưa có ảnh",font,new Rectangle(0,70,96,22),Theme.Muted,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter);
     }
     g.Disposed+=(s,e)=>placeholder.Dispose();
     var pending=new List<(DataGridViewRow Row,string Path)>();
     foreach(var d in cart.Dong)
     {
         string options=d.MoTa();
         var currentImage=AnhLoader.TrongBoNho(d.SanPham.HinhAnh)??placeholder;
         int i=compact?g.Rows.Add(currentImage,d.SanPham.Ten+(string.IsNullOrWhiteSpace(options)?"":"\n"+options),d.SoLuong,d.ThanhTien)
                      :g.Rows.Add(currentImage,d.SanPham.Ten,options,d.SoLuong,d.DonGia,d.ThanhTien);
         var row=g.Rows[i];row.Tag=d;row.Cells["Product"].ToolTipText=d.SanPham.Ten+"\n"+options;
         if(!compact)row.Cells["Options"].ToolTipText=options;
         if(ReferenceEquals(currentImage,placeholder)&&!string.IsNullOrWhiteSpace(d.SanPham.HinhAnh))pending.Add((row,d.SanPham.HinhAnh));
     }
     // Start asynchronous image requests only when the grid is attached to a live UI.
     bool started=false;
     async void StartImages(object sender,EventArgs e)
     {
         if(started||g.IsDisposed)return;started=true;
         foreach(var entry in pending)
         {
             if(g.IsDisposed)return;
             try
             {
                 var image=await AnhLoader.LayAsync(entry.Path);
                 // AnhLoader owns cached images; do not dispose them with a row or form.
                 if(!g.IsDisposed&&entry.Row.DataGridView==g&&image!=null)entry.Row.Cells["Photo"].Value=image;
             }
             catch{ /* Keep the placeholder if the product image is unavailable. */ }
         }
     }
     g.HandleCreated+=StartImages;
     if(g.IsHandleCreated)StartImages(g,EventArgs.Empty);
     return g;
 }
 void CartPage()
 {
     Page("Giỏ hàng","Giỏ hàng","Kiểm tra món đã chọn trước khi đặt hàng.");
     var grid=CartGrid();
     var layout=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=3,BackColor=Theme.Nen};
     layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
     layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));layout.RowStyles.Add(new RowStyle(SizeType.Percent,100));layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
     content.Controls.Add(layout);
     DongGioHang Selected(){if(grid.CurrentRow?.Tag is DongGioHang d)return d;throw new InvalidOperationException("Hãy chọn món.");}
     var bar=new FlowLayoutPanel{Dock=DockStyle.Fill,AutoSize=true,WrapContents=true,Padding=new Padding(8,5,8,5),BackColor=Color.White};
     var edit=Ui.Button("Sửa món",()=>{var d=Selected();Choose(d.SanPham,d);},false);
     var plus=Ui.Button("+ 1",()=>{cart.DoiSoLuong(Selected(),1);orderKey=null;CartPage();},false);
     var minus=Ui.Button("− 1",()=>{cart.DoiSoLuong(Selected(),-1);orderKey=null;CartPage();},false);
     var remove=Ui.Button("Xóa món",()=>{cart.Xoa(Selected());orderKey=null;CartPage();},false);
     foreach(var button in new[]{edit,plus,minus,remove}){button.Enabled=!cart.Rong;bar.Controls.Add(button);}
     bar.Controls.Add(Ui.Button("Thêm món",MenuPage));
     layout.Controls.Add(bar,0,0);
     if(cart.Rong)
     {
         grid.Dispose();var empty=Ui.Muted("Giỏ hàng đang trống. Hãy chọn món từ thực đơn.",12);empty.AutoSize=false;empty.Dock=DockStyle.Fill;empty.TextAlign=ContentAlignment.MiddleCenter;empty.BackColor=Color.White;layout.Controls.Add(empty,0,1);
     }
     else layout.Controls.Add(grid,0,1);
     var bottom=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=3,AutoSize=true,BackColor=Color.White,Padding=new Padding(12)};
     bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
     for(int i=0;i<3;i++)bottom.RowStyles.Add(new RowStyle(SizeType.AutoSize));
     var p=new FlowLayoutPanel{Dock=DockStyle.Fill,AutoSize=true,WrapContents=true};var code=Ui.Text(promo?.Ma??"",50);UiHelper.GoiY(code,"Nhập mã giảm giá");p.Controls.Add(Ui.Input(code,190,42));
     p.Controls.Add(Ui.Button("Áp dụng mã",()=>{var k=KhachDAL.Promo(code.Text);if(k==null||k.TinhGiam(cart.TamTinh)<=0)throw new InvalidOperationException("Mã không hợp lệ hoặc chưa đủ điều kiện.");promo=k;orderKey=null;CartPage();}));
     p.Controls.Add(Ui.Button("Bỏ mã",()=>{promo=null;orderKey=null;CartPage();},false));bottom.Controls.Add(p,0,0);
     long discount=promo?.TinhGiam(cart.TamTinh)??0;
     bottom.Controls.Add(Ui.Muted("Tạm tính: "+Theme.Tien(cart.TamTinh)+"  •  Giảm: "+Theme.Tien(discount),10),0,1);
     var totalRow=new FlowLayoutPanel{Dock=DockStyle.Fill,AutoSize=true,WrapContents=true};
     var total=Ui.Label("Tổng thanh toán: "+Theme.Tien(cart.TamTinh-discount),14,true);total.ForeColor=Theme.Brand;totalRow.Controls.Add(total);
     var checkout=Ui.Button("Đặt hàng",Checkout);checkout.Enabled=!cart.Rong;totalRow.Controls.Add(checkout);bottom.Controls.Add(totalRow,0,2);layout.Controls.Add(bottom,0,2);
 }
 void Checkout()
 {
     if(cart.Rong)throw new InvalidOperationException("Giỏ hàng trống.");
     var r=KhachDAL.Profile(user);long discount=promo?.TinhGiam(cart.TamTinh)??0;
     var summary=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=4,BackColor=Color.White,Padding=new Padding(10)};
     summary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
     summary.RowStyles.Add(new RowStyle(SizeType.AutoSize));summary.RowStyles.Add(new RowStyle(SizeType.Percent,100));summary.RowStyles.Add(new RowStyle(SizeType.AutoSize));summary.RowStyles.Add(new RowStyle(SizeType.AutoSize));
     var caption=Ui.Label("Đơn hàng của bạn  •  "+cart.TongSoLy+" món",14,true);summary.Controls.Add(caption,0,0);
     var items=CartGrid(true);summary.Controls.Add(items,0,1);
     var subtotal=Ui.Muted("Tạm tính: "+Theme.Tien(cart.TamTinh)+"\nGiảm giá: "+Theme.Tien(discount),10);summary.Controls.Add(subtotal,0,2);
     var total=Ui.Label("Tổng: "+Theme.Tien(cart.TamTinh-discount),15,true);total.ForeColor=Theme.Brand;summary.Controls.Add(total,0,3);
     using var f=new Fields("Thông tin nhận hàng",610,summary);
     var name=f.Field("Người nhận",(string)r["ho_ten"]);var phone=f.Field("Số điện thoại",(string)r["so_dien_thoai"],20);var addr=f.Field("Địa chỉ giao hàng",(string)r["dia_chi"],300);var note=f.Field("Ghi chú","",500);
     f.Add(Ui.Label("Phương thức thanh toán"));var method=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Width=390,Font=new Font("Segoe UI",11),Margin=new Padding(4,4,4,12)};method.Items.AddRange(new object[]{"Tiền mặt khi nhận hàng","Chuyển khoản (nhân viên xác nhận)"});method.SelectedIndex=0;f.Add(method);
     long id=0;f.Finish("Xác nhận đặt hàng",()=>{orderKey??=Guid.NewGuid().ToString("N");id=KhachDAL.Order(user,cart,name.Text,phone.Text,addr.Text,note.Text,method.SelectedIndex==0?"TIEN_MAT":"CHUYEN_KHOAN",promo,orderKey);});
     if(f.ShowDialog(this)==DialogResult.OK){cart.XoaHet();promo=null;orderKey=null;Ui.Info("Đã gửi đơn #"+id+". Chờ nhân viên xác nhận; chưa ghi nhận thanh toán.");OrdersPage();}
 }
 void OrdersPage(){Page("Đơn hàng của tôi","Đơn hàng của tôi","Theo dõi trạng thái và xem lại các đơn đã đặt.");var g=Ui.Grid();g.DataSource=KhachDAL.Orders(user);content.Controls.Add(g);var bar=Ui.Bar();content.Controls.Add(bar);long Id()=>Convert.ToInt64(Ui.Selected(g));bar.Controls.Add(Ui.Button("Làm mới",OrdersPage,false));bar.Controls.Add(Ui.Button("Chi tiết",()=>{using var f=new Form{Text="Chi tiết đơn #"+Id(),StartPosition=FormStartPosition.CenterParent,Size=new Size(850,480),BackColor=Theme.Nen,Padding=new Padding(16),Font=new Font("Segoe UI",10)};var d=Ui.Grid();d.DataSource=KhachDAL.Details(user,Id());f.Controls.Add(d);f.ShowDialog(this);}));bar.Controls.Add(Ui.Button("Hủy đơn",()=>{if(Ui.Ask("Hủy đơn đang chờ xác nhận?")){KhachDAL.Cancel(user,Id());OrdersPage();}},false));var timer=new System.Windows.Forms.Timer{Interval=5000};timer.Tick+=(s,e)=>{try{long id=g.CurrentRow==null?0:Id();g.DataSource=KhachDAL.Orders(user);foreach(DataGridViewRow row in g.Rows)if(Convert.ToInt64(row.Cells[0].Value)==id){g.CurrentCell=row.Cells[0];break;}}catch{}};g.Disposed+=(s,e)=>timer.Dispose();timer.Start();}
 void ProfilePage(){Page("Thông tin cá nhân","Thông tin cá nhân","Quản lý hồ sơ và bảo mật tài khoản của bạn.");var r=KhachDAL.Profile(user);var p=new FlowLayoutPanel{Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,WrapContents=false,Padding=new Padding(30,22,20,20),AutoScroll=true,BackColor=Color.White};content.Controls.Add(p);LayoutHelper.CenterStack(p,520,22);p.Controls.Add(Ui.Label("Hồ sơ của bạn",20,true));p.Controls.Add(Ui.Muted("Tên đăng nhập: "+r["ten_dang_nhap"],11));TextBox Field(string label,string key,int max){p.Controls.Add(Ui.Label(label,10,true));var t=Ui.Text(Convert.ToString(r[key]),max);p.Controls.Add(Ui.Input(t,440));return t;}var name=Field("Họ tên","ho_ten",100);var phone=Field("Số điện thoại","so_dien_thoai",20);var addr=Field("Địa chỉ","dia_chi",300);p.Controls.Add(Ui.Button("Lưu thay đổi",()=>{KhachDAL.Update(user,name.Text,phone.Text,addr.Text);RefreshName();Ui.Info("Đã cập nhật.");}));p.Controls.Add(Ui.Button("Đổi mật khẩu",()=>{using var f=new Fields("Đổi mật khẩu",380);var old=f.Field("Mật khẩu hiện tại","",128,true);var pw=f.Field("Mật khẩu mới","",128,true);var again=f.Field("Nhập lại mật khẩu","",128,true);f.Finish("Lưu mật khẩu",()=>{if(pw.Text!=again.Text)throw new InvalidOperationException("Mật khẩu không khớp.");KhachDAL.ChangePassword(user,old.Text,pw.Text);});if(f.ShowDialog(this)==DialogResult.OK)Ui.Info("Đã đổi mật khẩu.");},false));}
 void ReviewPage()
 {
     Page("Đánh giá & phản hồi","Đánh giá & phản hồi","Đánh giá món đã mua sau khi nhân viên hoàn thành đơn và thu tiền.");
     var data=KhachDAL.Purchased(user);
     var g=Ui.Grid();
     var bar=new FlowLayoutPanel{Dock=DockStyle.Fill,BackColor=Color.White,Padding=new Padding(8,4,8,4),WrapContents=true,AutoSize=true,AutoSizeMode=AutoSizeMode.GrowAndShrink};
     var hint=Ui.Muted("",10);hint.AutoSize=true;hint.Dock=DockStyle.Fill;hint.Padding=new Padding(8,8,8,8);
     var layout=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=3,BackColor=Color.White};
     layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
     layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));layout.RowStyles.Add(new RowStyle(SizeType.Percent,100));
     layout.Controls.Add(bar,0,0);layout.Controls.Add(hint,0,1);layout.Controls.Add(g,0,2);content.Controls.Add(layout);
     bool Eligible(DataRowView row)=>row!=null && row.Row.Field<bool>("CoTheDanhGia");
     int ready=data.AsEnumerable().Count(row=>row.Field<bool>("CoTheDanhGia"));
     hint.Text=data.Rows.Count==0?"Bạn chưa đặt món online. Hãy đặt hàng bằng tài khoản này.":
         ready==0?"Chưa có món mới đủ điều kiện đánh giá. Đơn phải hoàn thành; bấm Làm mới để cập nhật.":
         $"Có {ready} món có thể đánh giá. Bấm nút Đánh giá ngay bên cạnh món bạn muốn nhận xét.";
     void OpenReview(DataRowView row)
     {
         if(!Eligible(row))return;
         long line=Convert.ToInt64(row["Mã dòng"]);
         using var f=new Fields("Đánh giá sản phẩm",490);
         f.Add(Ui.Label($"Đơn #{row["Mã đơn"]} • {row["Sản phẩm"]}",12,true));
         f.Add(Ui.Label("Chọn số sao",10,true));
         var stars=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Width=390,Font=new Font("Segoe UI",12),Margin=new Padding(4,4,4,12)};
         stars.Items.AddRange(new object[]{"1 sao - Rất không hài lòng","2 sao - Không hài lòng","3 sao - Bình thường","4 sao - Hài lòng","5 sao - Rất hài lòng"});stars.SelectedIndex=4;f.Add(stars);
         var msg=f.Field("Nhận xét (không bắt buộc)","",500);msg.Multiline=true;msg.ScrollBars=ScrollBars.Vertical;
         f.Finish("Gửi đánh giá",()=>KhachDAL.Review(user,line,stars.SelectedIndex+1,msg.Text));
         if(f.ShowDialog(this)==DialogResult.OK){Ui.Info("Đã lưu đánh giá thành công.");ReviewPage();}
     }
     bar.Controls.Add(Ui.Button("Gửi phản hồi",()=>{using var f=new Fields("Gửi phản hồi",360);var msg=f.Field("Nội dung","",1000);msg.Multiline=true;msg.ScrollBars=ScrollBars.Vertical;f.Finish("Gửi",()=>KhachDAL.Feedback(user,msg.Text));if(f.ShowDialog(this)==DialogResult.OK)Ui.Info("Đã gửi phản hồi.");},false));
     bar.Controls.Add(Ui.Button("Làm mới",ReviewPage,false));
     g.RowTemplate.Height=50;
     g.DataSource=data;
     g.Columns["CoTheDanhGia"].Visible=false;g.Columns["Mã dòng"].Visible=false;
     g.Columns["Nhận xét"].FillWeight=170;
     g.Columns["Trạng thái đánh giá"].FillWeight=145;
     g.Columns["Ngày đặt"].DefaultCellStyle.Format="dd/MM/yyyy HH:mm";
     g.Columns["Sản phẩm"].FillWeight=145;
     g.Columns["Mã đơn"].FillWeight=65;
     g.Columns["Số sao"].FillWeight=55;
     var action=new DataGridViewButtonColumn
     {
         Name="ReviewAction",HeaderText="Thao tác",UseColumnTextForButtonValue=false,
         FlatStyle=FlatStyle.Flat,AutoSizeMode=DataGridViewAutoSizeColumnMode.None,
         Width=LayoutHelper.Px(g,112),SortMode=DataGridViewColumnSortMode.NotSortable
     };
     action.DefaultCellStyle.Alignment=DataGridViewContentAlignment.MiddleCenter;
     action.DefaultCellStyle.Padding=new Padding(5,4,5,4);
     g.Columns.Add(action);
     // Không phụ thuộc CurrentRow/SelectedRows: luôn lấy đúng món của nút vừa bấm.
     g.CellFormatting+=(s,e)=>{
         if(e.RowIndex<0||e.ColumnIndex<0)return;
         var name=g.Columns[e.ColumnIndex].Name;
         var row=g.Rows[e.RowIndex].DataBoundItem as DataRowView;
         if(name=="Trạng thái đánh giá")
             e.CellStyle.ForeColor=Convert.ToString(e.Value)=="Có thể đánh giá"?Theme.Ok:Theme.Muted;
         if(name=="ReviewAction")
         {
             e.Value=Eligible(row)?"Đánh giá":"";
             e.FormattingApplied=true;
         }
     };
     // Vẽ nút đỏ rõ ràng; món chưa đủ điều kiện chỉ hiển thị dấu gạch (không có nút).
     g.CellPainting+=(s,e)=>{
         if(e.RowIndex<0||e.ColumnIndex!=action.Index)return;
         bool enabled=Eligible(g.Rows[e.RowIndex].DataBoundItem as DataRowView);
         e.Paint(e.ClipBounds,DataGridViewPaintParts.Background|DataGridViewPaintParts.SelectionBackground|DataGridViewPaintParts.Border);
         if(enabled)
         {
             var bounds=Rectangle.Inflate(e.CellBounds,-7,-6);
             if(bounds.Width>0&&bounds.Height>0)
             {
                 using var brush=new SolidBrush(Theme.Brand);
                 e.Graphics.FillRectangle(brush,bounds);
                 TextRenderer.DrawText(e.Graphics,"Đánh giá",e.CellStyle.Font,bounds,Color.White,
                     TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis);
             }
             if((e.State&DataGridViewElementStates.Selected)!=0)
                 e.Paint(e.ClipBounds,DataGridViewPaintParts.Focus);
         }
         else TextRenderer.DrawText(e.Graphics,"—",e.CellStyle.Font,e.CellBounds,Theme.Muted,
             TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter);
         e.Handled=true;
     };
     g.CellMouseMove+=(s,e)=>{
         g.Cursor=e.RowIndex>=0&&e.ColumnIndex==action.Index&&Eligible(g.Rows[e.RowIndex].DataBoundItem as DataRowView)?Cursors.Hand:Cursors.Default;
     };
     g.MouseLeave+=(s,e)=>g.Cursor=Cursors.Default;
     g.CellClick+=(s,e)=>{
         if(e.RowIndex<0||e.ColumnIndex!=action.Index)return;
         var row=g.Rows[e.RowIndex].DataBoundItem as DataRowView;
         if(Eligible(row))Ui.Run(()=>OpenReview(row));
     };
     g.Invalidate();
 }
}
