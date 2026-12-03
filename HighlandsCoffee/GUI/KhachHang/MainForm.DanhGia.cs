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
 void ReviewPage()
 {
     Page("Đánh giá & phản hồi","Đánh giá & phản hồi","Đánh giá món đã mua sau khi nhân viên hoàn thành đơn và thu tiền.");
        
     var data=KhachBUS.Purchased(user);
     var g=Ui.Grid();
     var bar=new FlowLayoutPanel{Dock=DockStyle.Fill,BackColor=Color.White,Padding=new Padding(8,4,8,4),WrapContents=true,AutoSize=true,AutoSizeMode=AutoSizeMode.GrowAndShrink};
        
     var hint=Ui.Muted("",10);hint.AutoSize=true;hint.Dock=DockStyle.Fill;hint.Padding=new Padding(8,8,8,8);
        
     var layout=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=3,BackColor=Color.White};
        
     layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
     layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent,100));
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
            
         stars.Items.AddRange(new object[]{"1 sao - Rất không hài lòng","2 sao - Không hài lòng","3 sao - Bình thường","4 sao - Hài lòng","5 sao - Rất hài lòng"});
            stars.SelectedIndex=4;f.Add(stars);
         var msg=f.Field("Nhận xét (không bắt buộc)","",500);msg.Multiline=true;msg.ScrollBars=ScrollBars.Vertical;
            
         f.Finish("Gửi đánh giá",()=>KhachBUS.Review(user,line,stars.SelectedIndex+1,msg.Text));
            
         if(f.ShowDialog(this)==DialogResult.OK){Ui.Info("Đã lưu đánh giá thành công.");ReviewPage();
                }
     }
     bar.Controls.Add(Ui.Button("Gửi phản hồi",()=>{using var f=new Fields("Gửi phản hồi",360);var msg=f.Field("Nội dung","",1000);msg.Multiline=true;msg.ScrollBars=ScrollBars.Vertical;f.Finish("Gửi",()=>KhachBUS.Feedback(user,msg.Text));if(f.ShowDialog(this)==DialogResult.OK)Ui.Info("Đã gửi phản hồi.");},false));
        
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
