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
 public static KhuyenMai Promo(string code)=>KhuyenMaiDAL.LayDangHieuLuc().FirstOrDefault(k=>!string.IsNullOrWhiteSpace(k.Ma)&&string.Equals(k.Ma,code.Trim(),StringComparison.OrdinalIgnoreCase));
    
 public static long Order(long user,IList<DongGioHang> cart,string name,string phone,string addr,string note,string method,KhuyenMai promo,string key){Validate(name,phone,addr);
        Check(cart.Count != 0,"Giỏ hàng trống.");Check(method=="TIEN_MAT"||method=="CHUYEN_KHOAN","Phương thức không hợp lệ.");
        using var c=Database.MoKetNoi();using var t=c.BeginTransaction(IsolationLevel.Serializable);
        
  var existing=Scalar(c,t,"SELECT id FROM don_ban WITH(UPDLOCK,HOLDLOCK) WHERE nguon=N'ONLINE' AND ma_ngoai=@key AND khach_hang_id=@u",P("@key",key),P("@u",user));
        if(existing!=null){t.Commit();return Convert.ToInt64(existing);}
  long total=0;foreach(var d in cart){var dt=Query(c,t,"SELECT s.ten,s.gia,dm.ten AS danh_muc FROM san_pham s JOIN danh_muc dm ON dm.id=s.danh_muc_id WHERE s.id=@id",P("@id",d.SanPham.Id));
            Check(dt.Rows.Count==1,"Món đã bị xóa; vui lòng sửa giỏ.");var r=dt.Rows[0];Check(Convert.ToInt64(r["gia"])==d.SanPham.Gia && (string)r["ten"]==d.SanPham.Ten,"Menu đã đổi; hãy cập nhật món trong giỏ.");
            bool options=MenuDAL.CoTuyChon(new SanPham{DanhMuc=(string)r["danh_muc"]});Check(options||(d.KichCo==null&&d.Toppings.Count==0),"Tùy chọn món đã đổi.");
            if(d.KichCo!=null){var v=Scalar(c,t,"SELECT phu_thu FROM kich_co WHERE ma=@ma",P("@ma",d.KichCo.Ma));
                Check(v!=null&&Convert.ToInt64(v)==d.KichCo.PhuThu,"Size đã đổi; hãy sửa món.");
                }foreach(var tp in d.Toppings){var v=Scalar(c,t,"SELECT gia FROM topping WHERE id=@id AND ten=@ten",P("@id",tp.Id),P("@ten",tp.Ten));
                Check(v!=null&&Convert.ToInt64(v)==tp.Gia,"Topping đã đổi; hãy sửa món.");}Check(d.SoLuong is >=1 and <=99 && d.DonGia>=0,"Món không hợp lệ.");
            total=checked(total+d.ThanhTien);}
  long discount=0; if(promo!=null){var dt=Query(c,t,"SELECT id,ten,ma,loai,phan_tram_giam,so_tien_giam,don_toi_thieu FROM khuyen_mai WHERE id=@id AND "+KhuyenMaiDAL.DieuKienConHan,P("@id",promo.Id));
            Check(dt.Rows.Count==1,"Mã giảm giá hết hiệu lực.");var p=KhuyenMaiDAL.TuDong(dt.Rows[0]);
            discount=p.TinhGiam(total);Check(p.Ma==promo.Ma&&discount==promo.TinhGiam(total)&&discount>0,"Khuyến mãi đã thay đổi hoặc chưa đủ điều kiện.");
            promo=p;}
  long id=Convert.ToInt64(Scalar(c,t,"INSERT don_ban(nguon,trang_thai,ma_ngoai,khach_hang_id,ten_khach,so_dien_thoai,dia_chi,ghi_chu,tam_tinh,giam_gia,tong_tien,ma_khuyen_mai,ten_khuyen_mai,phuong_thuc) OUTPUT INSERTED.id VALUES(N'ONLINE',N'CHO_XAC_NHAN',@key,@u,@n,@s,@a,@note,@tam,@g,@tong,@ma,@km,@pt)",P("@key",key),P("@u",user),P("@n",name.Trim()),P("@s",phone),P("@a",addr.Trim()),P("@note",note),P("@tam",total),P("@g",discount),P("@tong",total-discount),P("@ma",promo?.Ma),P("@km",promo?.Ten),P("@pt",method)));
        
  foreach(var d in cart){long line=Convert.ToInt64(Scalar(c,t,"INSERT don_ban_ct(don_ban_id,san_pham_id,ten_san_pham,kich_co,so_luong,don_gia,ghi_chu) OUTPUT INSERTED.id VALUES(@id,@sp,@ten,@size,@sl,@gia,@note)",P("@id",id),P("@sp",d.SanPham.Id),P("@ten",d.SanPham.Ten),P("@size",d.KichCo?.Ma),P("@sl",d.SoLuong),P("@gia",d.DonGia),P("@note",d.GhiChu)));
            foreach(var tp in d.Toppings)Exec(c,t,"INSERT don_ban_topping(ct_id,topping_id,ten,don_gia) VALUES(@ct,@tp,@ten,@gia)",P("@ct",line),P("@tp",tp.Id),P("@ten",tp.Ten),P("@gia",tp.Gia));
            }
  Exec(c,t,"INSERT don_ban_nhat_ky(don_ban_id,den_trang_thai,ghi_chu) VALUES(@id,N'CHO_XAC_NHAN',N'Khách hàng đặt đơn')",P("@id",id));
        t.Commit();return id;
 }
 public static DataTable Orders(long user)=>Database.LayBang("SELECT id AS [Mã đơn],ngay_tao AS [Ngày đặt],CASE trang_thai WHEN 'CHO_XAC_NHAN' THEN N'Chờ xác nhận' WHEN 'DA_XAC_NHAN' THEN N'Đã xác nhận' WHEN 'HOAN_THANH' THEN N'Hoàn thành' ELSE N'Đã hủy' END AS [Trạng thái],tong_tien AS [Tổng tiền],CASE phuong_thuc WHEN 'CHUYEN_KHOAN' THEN N'Chuyển khoản' ELSE N'Tiền mặt' END AS [Thanh toán],ly_do_huy AS [Lý do hủy] FROM don_ban WHERE nguon='ONLINE' AND khach_hang_id=@u ORDER BY id DESC",P("@u",user));
    
 public static DataTable Details(long u,long id)=>Database.LayBang("SELECT ct.ten_san_pham AS [Món],ct.kich_co AS [Size],ct.so_luong AS [SL],ct.don_gia AS [Đơn giá],ct.so_luong*ct.don_gia AS [Thành tiền],ct.ghi_chu AS [Ghi chú],(SELECT STRING_AGG(t.ten,', ') FROM don_ban_topping t WHERE t.ct_id=ct.id) AS [Topping] FROM don_ban_ct ct JOIN don_ban b ON b.id=ct.don_ban_id WHERE b.id=@id AND b.khach_hang_id=@u AND b.nguon='ONLINE'",P("@id",id),P("@u",u));
    
 public static void Cancel(long u,long id){using var c=Database.MoKetNoi();using var t=c.BeginTransaction();
        Check(Exec(c,t,"UPDATE don_ban SET trang_thai=N'DA_HUY',ly_do_huy=N'Khách hàng hủy',ngay_cap_nhat=SYSDATETIME() WHERE id=@id AND khach_hang_id=@u AND nguon='ONLINE' AND trang_thai='CHO_XAC_NHAN' AND don_hang_id IS NULL",P("@id",id),P("@u",u))==1,"Chỉ được hủy đơn đang chờ xác nhận.");
        Exec(c,t,"INSERT don_ban_nhat_ky(don_ban_id,tu_trang_thai,den_trang_thai,ghi_chu) VALUES(@id,N'CHO_XAC_NHAN',N'DA_HUY',N'Khách hàng hủy')",P("@id",id));
        t.Commit();}
}
