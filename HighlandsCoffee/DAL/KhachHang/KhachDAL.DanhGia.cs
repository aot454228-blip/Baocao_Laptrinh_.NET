using System;
using System.IO;
using System.Linq;
using System.Data;
using System.Text.RegularExpressions;
using HighlandsBanHang.Data;
using HighlandsBanHang.Models;
using Microsoft.Data.SqlClient;
namespace HighlandsKhachHang;
public static partial class KhachDAL
{
 // List every online order line owned by the signed-in customer, with review eligibility and history.
 public static DataTable Purchased(long u)=>Database.LayBang(@"SELECT ct.id AS [Mã dòng], b.id AS [Mã đơn], ct.ten_san_pham AS [Sản phẩm],
 b.ngay_tao AS [Ngày đặt],
 CASE WHEN d.id IS NOT NULL THEN N'Đã đánh giá' WHEN b.trang_thai=N'HOAN_THANH' THEN N'Có thể đánh giá'
 WHEN b.trang_thai=N'DA_HUY' THEN N'Đã hủy' ELSE N'Chờ hoàn thành' END AS [Trạng thái đánh giá],
 d.sao AS [Số sao], d.noi_dung AS [Nhận xét],
 CAST(CASE WHEN d.id IS NULL AND b.trang_thai=N'HOAN_THANH' THEN 1 ELSE 0 END AS bit) AS [CoTheDanhGia]
 FROM dbo.don_ban_ct ct JOIN dbo.don_ban b ON b.id=ct.don_ban_id
 LEFT JOIN dbo.danh_gia_kh d ON d.khach_hang_id=b.khach_hang_id AND d.don_ban_ct_id=ct.id
 WHERE b.khach_hang_id=@u AND b.nguon=N'ONLINE'
 ORDER BY CASE WHEN d.id IS NULL AND b.trang_thai=N'HOAN_THANH' THEN 0 ELSE 1 END, b.id DESC, ct.id",P("@u",u));
    
 public static void Review(long u,long line,int stars,string content)
 {
     Check(stars is >=1 and <=5,"Chọn từ 1 đến 5 sao.");
     content=(content??"").Trim(); Check(content.Length<=500,"Nhận xét tối đa 500 ký tự.");
     try
     {
         using var c=Database.MoKetNoi();
         using var t=c.BeginTransaction(IsolationLevel.Serializable);
         // Verify ownership and live order state on the server, not the cached grid.
         var state=Scalar(c,t,@"SELECT b.trang_thai FROM dbo.don_ban_ct ct
 JOIN dbo.don_ban b WITH(UPDLOCK,HOLDLOCK) ON b.id=ct.don_ban_id
 WHERE ct.id=@id AND b.khach_hang_id=@u AND b.nguon=N'ONLINE'",P("@id",line),P("@u",u));
         Check(state!=null && state!=DBNull.Value,"Không tìm thấy món trong đơn online của tài khoản này. Hãy làm mới.");
            
         Check(Convert.ToString(state)=="HOAN_THANH","Đơn chưa hoàn thành ("+state+"). Nhân viên phải hoàn thành và thu tiền trước khi đánh giá.");
            
         var duplicate=Scalar(c,t,@"SELECT COUNT(*) FROM dbo.danh_gia_kh WITH(UPDLOCK,HOLDLOCK)
 WHERE khach_hang_id=@u AND don_ban_ct_id=@id",P("@u",u),P("@id",line));
         Check(Convert.ToInt32(duplicate)==0,"Món này đã được đánh giá. Hãy làm mới danh sách.");
            
         Exec(c,t,@"INSERT dbo.danh_gia_kh(khach_hang_id,don_ban_ct_id,sao,noi_dung)
 VALUES(@u,@id,@s,@n)",P("@u",u),P("@id",line),P("@s",stars),P("@n",content));
         // Verify the row was actually saved, independent of NOCOUNT and triggers.
         var saved=Scalar(c,t,@"SELECT COUNT(*) FROM dbo.danh_gia_kh WHERE khach_hang_id=@u AND don_ban_ct_id=@id AND sao=@s AND noi_dung=@n",
             P("@u",u),P("@id",line),P("@s",stars),P("@n",content));
         Check(Convert.ToInt32(saved)==1,"SQL chưa lưu được đánh giá. Giao dịch đã được hủy.");
         t.Commit();
     }
     catch(SqlException e) when(e.Number==2601||e.Number==2627)
     {throw new InvalidOperationException("Món này đã được đánh giá hoặc trùng khóa dữ liệu. Hãy làm mới danh sách.",e);
            }
     catch(SqlException e)
     {throw new InvalidOperationException($"Không lưu được đánh giá (SQL {e.Number}): {e.Message}",e);
            }

 }
 public static void Feedback(long u,string content){Check(!string.IsNullOrWhiteSpace(content),"Nhập nội dung phản hồi.");
        Database.ThucThi("INSERT dbo.phan_hoi_kh(khach_hang_id,noi_dung) VALUES(@u,@n)",P("@u",u),P("@n",content.Trim()));
        }
}
