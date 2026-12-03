using System;
using System.IO;
using System.Linq;
using System.Data;
using System.Text.RegularExpressions;
using HighlandsBanHang.Data;
using HighlandsBanHang.Models;
using HighlandsBanHang.Services;
using Microsoft.Data.SqlClient;
namespace HighlandsKhachHang;
internal static class KhachDAL
{
 static SqlParameter P(string k,object v)=>Database.Tham(k,v);
 static void Check(bool ok,string message){if(!ok)throw new InvalidOperationException(message);}
 public static void Install(){using var stream=typeof(KhachDAL).Assembly.GetManifestResourceStream("khach-hang.sql"); using var reader=new StreamReader(stream!); Database.ThucThi(reader.ReadToEnd());}
 static void Validate(string name,string phone,string addr){Check(name.Trim().Length is >0 and <=100,"Nhập họ tên (tối đa 100 ký tự)."); Check(Regex.IsMatch(phone,@"^[0-9+]{8,20}$"),"Số điện thoại không hợp lệ."); Check(addr.Trim().Length is >0 and <=300,"Nhập địa chỉ (tối đa 300 ký tự).");}
 static void Password(string pw){Check(pw.Length>=8 && pw.Length<=128 && pw.Trim().Length>0,"Mật khẩu từ 8 đến 128 ký tự.");}
 public static void Register(string login,string pw,string name,string phone,string addr){login=login.Trim(); Check(Regex.IsMatch(login,@"^[a-zA-Z0-9_.-]{3,50}$"),"Tên đăng nhập: 3-50 ký tự chữ, số, _, . hoặc -."); Password(pw);Validate(name,phone,addr);Check(Convert.ToInt32(Database.LayGiaTri("SELECT COUNT(*) FROM dbo.tai_khoan_nv WHERE ten_dang_nhap=@u",P("@u",login)))==0,"Tên đăng nhập đã được sử dụng.");try{Database.ThucThi("INSERT dbo.tai_khoan_kh(ten_dang_nhap,mat_khau_hash,ho_ten,so_dien_thoai,dia_chi) VALUES(@u,@p,@n,@s,@a)",P("@u",login),P("@p",MatKhauHelper.Bam(pw)),P("@n",name.Trim()),P("@s",phone),P("@a",addr.Trim()));}catch(SqlException e) when(e.Number==2601||e.Number==2627){throw new InvalidOperationException("Tên đăng nhập đã tồn tại.");}}
 public static long Login(string login,string pw){using var c=Database.MoKetNoi();using var t=c.BeginTransaction(); var dt=Query(c,t,"SELECT id,mat_khau_hash,sai,CASE WHEN khoa_den>SYSDATETIME() THEN 1 ELSE 0 END AS locked FROM dbo.tai_khoan_kh WITH(UPDLOCK,ROWLOCK) WHERE ten_dang_nhap=@u",P("@u",login.Trim())); if(dt.Rows.Count==0){MatKhauHelper.TinhGiaDeCanBangThoiGian(pw);throw new InvalidOperationException("Thông tin đăng nhập không đúng.");}var r=dt.Rows[0];long id=(long)r["id"]; Check(Convert.ToInt32(r["locked"])==0,"Tài khoản tạm khóa. Thử lại sau 5 phút.");if(!MatKhauHelper.KiemTra(pw,(string)r["mat_khau_hash"])){Exec(c,t,"UPDATE dbo.tai_khoan_kh SET sai=CASE WHEN sai>=4 THEN 0 ELSE sai+1 END,khoa_den=CASE WHEN sai>=4 THEN DATEADD(minute,5,SYSDATETIME()) ELSE NULL END WHERE id=@id",P("@id",id));t.Commit();throw new InvalidOperationException("Thông tin đăng nhập không đúng.");}Exec(c,t,"UPDATE dbo.tai_khoan_kh SET sai=0,khoa_den=NULL WHERE id=@id",P("@id",id));t.Commit();return id;}
 public static DataRow Profile(long id)=>Database.LayBang("SELECT ten_dang_nhap,ho_ten,so_dien_thoai,dia_chi FROM dbo.tai_khoan_kh WHERE id=@id",P("@id",id)).Rows[0];
 public static void Update(long id,string name,string phone,string addr){Validate(name,phone,addr);Database.ThucThi("UPDATE dbo.tai_khoan_kh SET ho_ten=@n,so_dien_thoai=@s,dia_chi=@a WHERE id=@id",P("@n",name.Trim()),P("@s",phone),P("@a",addr.Trim()),P("@id",id));}
 public static void ChangePassword(long id,string old,string pw){Password(pw);var hash=(string)Database.LayGiaTri("SELECT mat_khau_hash FROM dbo.tai_khoan_kh WHERE id=@id",P("@id",id));Check(MatKhauHelper.KiemTra(old,hash),"Mật khẩu cũ không đúng.");Check(Database.ThucThi("UPDATE dbo.tai_khoan_kh SET mat_khau_hash=@p WHERE id=@id AND mat_khau_hash=@old",P("@p",MatKhauHelper.Bam(pw)),P("@id",id),P("@old",hash))==1,"Mật khẩu đã thay đổi; thử lại.");}
 static SqlCommand Cmd(SqlConnection c,SqlTransaction t,string sql,params SqlParameter[] ps){var cmd=new SqlCommand(sql,c,t);cmd.Parameters.AddRange(ps);return cmd;}
 static int Exec(SqlConnection c,SqlTransaction t,string sql,params SqlParameter[] ps){using var cmd=Cmd(c,t,sql,ps);return cmd.ExecuteNonQuery();}
 static object Scalar(SqlConnection c,SqlTransaction t,string sql,params SqlParameter[] ps){using var cmd=Cmd(c,t,sql,ps);return cmd.ExecuteScalar();}
 static DataTable Query(SqlConnection c,SqlTransaction t,string sql,params SqlParameter[] ps){using var cmd=Cmd(c,t,sql,ps);using var da=new SqlDataAdapter(cmd);var dt=new DataTable();da.Fill(dt);return dt;}
 public static KhuyenMai Promo(string code)=>KhuyenMaiDAL.LayDangHieuLuc().FirstOrDefault(k=>!string.IsNullOrWhiteSpace(k.Ma)&&string.Equals(k.Ma,code.Trim(),StringComparison.OrdinalIgnoreCase));
 public static long Order(long user,GioHang cart,string name,string phone,string addr,string note,string method,KhuyenMai promo,string key){Validate(name,phone,addr);Check(!cart.Rong,"Giỏ hàng trống.");Check(method=="TIEN_MAT"||method=="CHUYEN_KHOAN","Phương thức không hợp lệ.");using var c=Database.MoKetNoi();using var t=c.BeginTransaction(IsolationLevel.Serializable);
  var existing=Scalar(c,t,"SELECT id FROM don_ban WITH(UPDLOCK,HOLDLOCK) WHERE nguon=N'ONLINE' AND ma_ngoai=@key AND khach_hang_id=@u",P("@key",key),P("@u",user));if(existing!=null){t.Commit();return Convert.ToInt64(existing);}
  long total=0;foreach(var d in cart.Dong){var dt=Query(c,t,"SELECT s.ten,s.gia,dm.ten AS danh_muc FROM san_pham s JOIN danh_muc dm ON dm.id=s.danh_muc_id WHERE s.id=@id",P("@id",d.SanPham.Id));Check(dt.Rows.Count==1,"Món đã bị xóa; vui lòng sửa giỏ.");var r=dt.Rows[0];Check(Convert.ToInt64(r["gia"])==d.SanPham.Gia && (string)r["ten"]==d.SanPham.Ten,"Menu đã đổi; hãy cập nhật món trong giỏ.");bool options=MenuDAL.CoTuyChon(new SanPham{DanhMuc=(string)r["danh_muc"]});Check(options||(d.KichCo==null&&d.Toppings.Count==0),"Tùy chọn món đã đổi.");if(d.KichCo!=null){var v=Scalar(c,t,"SELECT phu_thu FROM kich_co WHERE ma=@ma",P("@ma",d.KichCo.Ma));Check(v!=null&&Convert.ToInt64(v)==d.KichCo.PhuThu,"Size đã đổi; hãy sửa món.");}foreach(var tp in d.Toppings){var v=Scalar(c,t,"SELECT gia FROM topping WHERE id=@id AND ten=@ten",P("@id",tp.Id),P("@ten",tp.Ten));Check(v!=null&&Convert.ToInt64(v)==tp.Gia,"Topping đã đổi; hãy sửa món.");}Check(d.SoLuong is >=1 and <=99 && d.DonGia>=0,"Món không hợp lệ.");total=checked(total+d.ThanhTien);}
  long discount=0; if(promo!=null){var dt=Query(c,t,"SELECT id,ten,ma,loai,phan_tram_giam,so_tien_giam,don_toi_thieu FROM khuyen_mai WHERE id=@id AND "+KhuyenMaiDAL.DieuKienConHan,P("@id",promo.Id));Check(dt.Rows.Count==1,"Mã giảm giá hết hiệu lực.");var p=KhuyenMaiDAL.TuDong(dt.Rows[0]);discount=p.TinhGiam(total);Check(p.Ma==promo.Ma&&discount==promo.TinhGiam(total)&&discount>0,"Khuyến mãi đã thay đổi hoặc chưa đủ điều kiện.");promo=p;}
  long id=Convert.ToInt64(Scalar(c,t,"INSERT don_ban(nguon,trang_thai,ma_ngoai,khach_hang_id,ten_khach,so_dien_thoai,dia_chi,ghi_chu,tam_tinh,giam_gia,tong_tien,ma_khuyen_mai,ten_khuyen_mai,phuong_thuc) OUTPUT INSERTED.id VALUES(N'ONLINE',N'CHO_XAC_NHAN',@key,@u,@n,@s,@a,@note,@tam,@g,@tong,@ma,@km,@pt)",P("@key",key),P("@u",user),P("@n",name.Trim()),P("@s",phone),P("@a",addr.Trim()),P("@note",note),P("@tam",total),P("@g",discount),P("@tong",total-discount),P("@ma",promo?.Ma),P("@km",promo?.Ten),P("@pt",method)));
  foreach(var d in cart.Dong){long line=Convert.ToInt64(Scalar(c,t,"INSERT don_ban_ct(don_ban_id,san_pham_id,ten_san_pham,kich_co,so_luong,don_gia,ghi_chu) OUTPUT INSERTED.id VALUES(@id,@sp,@ten,@size,@sl,@gia,@note)",P("@id",id),P("@sp",d.SanPham.Id),P("@ten",d.SanPham.Ten),P("@size",d.KichCo?.Ma),P("@sl",d.SoLuong),P("@gia",d.DonGia),P("@note",d.GhiChu)));foreach(var tp in d.Toppings)Exec(c,t,"INSERT don_ban_topping(ct_id,topping_id,ten,don_gia) VALUES(@ct,@tp,@ten,@gia)",P("@ct",line),P("@tp",tp.Id),P("@ten",tp.Ten),P("@gia",tp.Gia));}
  Exec(c,t,"INSERT don_ban_nhat_ky(don_ban_id,den_trang_thai,ghi_chu) VALUES(@id,N'CHO_XAC_NHAN',N'Khách hàng đặt đơn')",P("@id",id));t.Commit();return id;
 }
 public static DataTable Orders(long user)=>Database.LayBang("SELECT id AS [Mã đơn],ngay_tao AS [Ngày đặt],CASE trang_thai WHEN 'CHO_XAC_NHAN' THEN N'Chờ xác nhận' WHEN 'DA_XAC_NHAN' THEN N'Đã xác nhận' WHEN 'HOAN_THANH' THEN N'Hoàn thành' ELSE N'Đã hủy' END AS [Trạng thái],tong_tien AS [Tổng tiền],CASE phuong_thuc WHEN 'CHUYEN_KHOAN' THEN N'Chuyển khoản' ELSE N'Tiền mặt' END AS [Thanh toán],ly_do_huy AS [Lý do hủy] FROM don_ban WHERE nguon='ONLINE' AND khach_hang_id=@u ORDER BY id DESC",P("@u",user));
 public static DataTable Details(long u,long id)=>Database.LayBang("SELECT ct.ten_san_pham AS [Món],ct.kich_co AS [Size],ct.so_luong AS [SL],ct.don_gia AS [Đơn giá],ct.so_luong*ct.don_gia AS [Thành tiền],ct.ghi_chu AS [Ghi chú],(SELECT STRING_AGG(t.ten,', ') FROM don_ban_topping t WHERE t.ct_id=ct.id) AS [Topping] FROM don_ban_ct ct JOIN don_ban b ON b.id=ct.don_ban_id WHERE b.id=@id AND b.khach_hang_id=@u AND b.nguon='ONLINE'",P("@id",id),P("@u",u));
 public static void Cancel(long u,long id){using var c=Database.MoKetNoi();using var t=c.BeginTransaction();Check(Exec(c,t,"UPDATE don_ban SET trang_thai=N'DA_HUY',ly_do_huy=N'Khách hàng hủy',ngay_cap_nhat=SYSDATETIME() WHERE id=@id AND khach_hang_id=@u AND nguon='ONLINE' AND trang_thai='CHO_XAC_NHAN' AND don_hang_id IS NULL",P("@id",id),P("@u",u))==1,"Chỉ được hủy đơn đang chờ xác nhận.");Exec(c,t,"INSERT don_ban_nhat_ky(don_ban_id,tu_trang_thai,den_trang_thai,ghi_chu) VALUES(@id,N'CHO_XAC_NHAN',N'DA_HUY',N'Khách hàng hủy')",P("@id",id));t.Commit();}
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
     {throw new InvalidOperationException("Món này đã được đánh giá hoặc trùng khóa dữ liệu. Hãy làm mới danh sách.",e);}
     catch(SqlException e)
     {throw new InvalidOperationException($"Không lưu được đánh giá (SQL {e.Number}): {e.Message}",e);}

 }
 public static void Feedback(long u,string content){Check(!string.IsNullOrWhiteSpace(content),"Nhập nội dung phản hồi.");Database.ThucThi("INSERT dbo.phan_hoi_kh(khach_hang_id,noi_dung) VALUES(@u,@n)",P("@u",u),P("@n",content.Trim()));}
}
