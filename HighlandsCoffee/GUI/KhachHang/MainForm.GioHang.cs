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
         if(money){c.DefaultCellStyle.Alignment=DataGridViewContentAlignment.MiddleRight;c.DefaultCellStyle.Format="N0";
                c.DefaultCellStyle.FormatProvider=Theme.Vi;}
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
     layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));layout.RowStyles.Add(new RowStyle(SizeType.Percent,100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
     content.Controls.Add(layout);
     DongGioHang Selected(){if(grid.CurrentRow?.Tag is DongGioHang d)return d;throw new InvalidOperationException("Hãy chọn món.");
            }
     var bar=new FlowLayoutPanel{Dock=DockStyle.Fill,AutoSize=true,WrapContents=true,Padding=new Padding(8,5,8,5),BackColor=Color.White};
        
     var edit=Ui.Button("Sửa món",()=>{var d=Selected();Choose(d.SanPham,d);},false);
     var plus=Ui.Button("+ 1",()=>{cart.DoiSoLuong(Selected(),1);orderKey=null;CartPage();},false);
        
     var minus=Ui.Button("− 1",()=>{cart.DoiSoLuong(Selected(),-1);orderKey=null;CartPage();},false);
        
     var remove=Ui.Button("Xóa món",()=>{cart.Xoa(Selected());orderKey=null;CartPage();},false);
        
     foreach(var button in new[]{edit,plus,minus,remove}){button.Enabled=!cart.Rong;bar.Controls.Add(button);
            }
     bar.Controls.Add(Ui.Button("Thêm món",MenuPage));
     layout.Controls.Add(bar,0,0);
     if(cart.Rong)
     {
         grid.Dispose();var empty=Ui.Muted("Giỏ hàng đang trống. Hãy chọn món từ thực đơn.",12);
            empty.AutoSize=false;empty.Dock=DockStyle.Fill;empty.TextAlign=ContentAlignment.MiddleCenter;
            empty.BackColor=Color.White;layout.Controls.Add(empty,0,1);
     }
     else layout.Controls.Add(grid,0,1);
     var bottom=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=3,AutoSize=true,BackColor=Color.White,Padding=new Padding(12)};
        
     bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
     for(int i=0;i<3;i++)bottom.RowStyles.Add(new RowStyle(SizeType.AutoSize));
     var p=new FlowLayoutPanel{Dock=DockStyle.Fill,AutoSize=true,WrapContents=true};var code=Ui.Text(promo?.Ma??"",50);
        UiHelper.GoiY(code,"Nhập mã giảm giá");p.Controls.Add(Ui.Input(code,190,42));
     p.Controls.Add(Ui.Button("Áp dụng mã",()=>{var k=KhachBUS.Promo(code.Text);if(k==null||k.TinhGiam(cart.TamTinh)<=0)throw new InvalidOperationException("Mã không hợp lệ hoặc chưa đủ điều kiện.");promo=k;orderKey=null;CartPage();}));
        
     p.Controls.Add(Ui.Button("Bỏ mã",()=>{promo=null;orderKey=null;CartPage();},false));bottom.Controls.Add(p,0,0);
        
     long discount=promo?.TinhGiam(cart.TamTinh)??0;
     bottom.Controls.Add(Ui.Muted("Tạm tính: "+Theme.Tien(cart.TamTinh)+"  •  Giảm: "+Theme.Tien(discount),10),0,1);
        
     var totalRow=new FlowLayoutPanel{Dock=DockStyle.Fill,AutoSize=true,WrapContents=true};
     var total=Ui.Label("Tổng thanh toán: "+Theme.Tien(cart.TamTinh-discount),14,true);total.ForeColor=Theme.Brand;
        totalRow.Controls.Add(total);
     var checkout=Ui.Button("Đặt hàng",Checkout);checkout.Enabled=!cart.Rong;totalRow.Controls.Add(checkout);
        bottom.Controls.Add(totalRow,0,2);layout.Controls.Add(bottom,0,2);
 }
}
