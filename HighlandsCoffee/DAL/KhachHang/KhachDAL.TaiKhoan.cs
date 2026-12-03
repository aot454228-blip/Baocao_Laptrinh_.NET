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
 static void Validate(string name,string phone,string addr){Check(name.Trim().Length is >0 and <=100,"Nhập họ tên (tối đa 100 ký tự).");
         Check(Regex.IsMatch(phone,@"^[0-9+]{8,20}$"),"Số điện thoại không hợp lệ."); Check(addr.Trim().Length is >0 and <=300,"Nhập địa chỉ (tối đa 300 ký tự).");
        }
 static void Password(string pw){Check(pw.Length>=8 && pw.Length<=128 && pw.Trim().Length>0,"Mật khẩu từ 8 đến 128 ký tự.");
        }
 public static void Register(string login,string pw,string name,string phone,string addr){login=login.Trim();
         Check(Regex.IsMatch(login,@"^[a-zA-Z0-9_.-]{3,50}$"),"Tên đăng nhập: 3-50 ký tự chữ, số, _, . hoặc -.");
         Password(pw);Validate(name,phone,addr);Check(Convert.ToInt32(Database.LayGiaTri("SELECT COUNT(*) FROM dbo.tai_khoan_nv WHERE ten_dang_nhap=@u",P("@u",login)))==0,"Tên đăng nhập đã được sử dụng.");
        try{Database.ThucThi("INSERT dbo.tai_khoan_kh(ten_dang_nhap,mat_khau_hash,ho_ten,so_dien_thoai,dia_chi) VALUES(@u,@p,@n,@s,@a)",P("@u",login),P("@p",MatKhauHelper.Bam(pw)),P("@n",name.Trim()),P("@s",phone),P("@a",addr.Trim()));
            }catch(SqlException e) when(e.Number==2601||e.Number==2627){throw new InvalidOperationException("Tên đăng nhập đã tồn tại.");
            }}
 public static long Login(string login,string pw){using var c=Database.MoKetNoi();using var t=c.BeginTransaction();
         var dt=Query(c,t,"SELECT id,mat_khau_hash,sai,CASE WHEN khoa_den>SYSDATETIME() THEN 1 ELSE 0 END AS locked FROM dbo.tai_khoan_kh WITH(UPDLOCK,ROWLOCK) WHERE ten_dang_nhap=@u",P("@u",login.Trim()));
         if(dt.Rows.Count==0){MatKhauHelper.TinhGiaDeCanBangThoiGian(pw);throw new InvalidOperationException("Thông tin đăng nhập không đúng.");
            }var r=dt.Rows[0];long id=(long)r["id"]; Check(Convert.ToInt32(r["locked"])==0,"Tài khoản tạm khóa. Thử lại sau 5 phút.");
        if(!MatKhauHelper.KiemTra(pw,(string)r["mat_khau_hash"])){Exec(c,t,"UPDATE dbo.tai_khoan_kh SET sai=CASE WHEN sai>=4 THEN 0 ELSE sai+1 END,khoa_den=CASE WHEN sai>=4 THEN DATEADD(minute,5,SYSDATETIME()) ELSE NULL END WHERE id=@id",P("@id",id));
            t.Commit();throw new InvalidOperationException("Thông tin đăng nhập không đúng.");}Exec(c,t,"UPDATE dbo.tai_khoan_kh SET sai=0,khoa_den=NULL WHERE id=@id",P("@id",id));
        t.Commit();return id;}
 public static KhachHangDTO Profile(long id)
 {
     DataRow r = Database.LayBang("SELECT ten_dang_nhap,ho_ten,so_dien_thoai,dia_chi FROM dbo.tai_khoan_kh WHERE id=@id",P("@id",id)).Rows[0];
        
     return new KhachHangDTO
     {
         TenDangNhap = Convert.ToString(r["ten_dang_nhap"]),
         HoTen = Convert.ToString(r["ho_ten"]),
         SoDienThoai = Convert.ToString(r["so_dien_thoai"]),
         DiaChi = Convert.ToString(r["dia_chi"])
     };
 }
 public static void Update(long id,string name,string phone,string addr){Validate(name,phone,addr);
        Database.ThucThi("UPDATE dbo.tai_khoan_kh SET ho_ten=@n,so_dien_thoai=@s,dia_chi=@a WHERE id=@id",P("@n",name.Trim()),P("@s",phone),P("@a",addr.Trim()),P("@id",id));
        }
 public static void ChangePassword(long id,string old,string pw){Password(pw);var hash=(string)Database.LayGiaTri("SELECT mat_khau_hash FROM dbo.tai_khoan_kh WHERE id=@id",P("@id",id));
        Check(MatKhauHelper.KiemTra(old,hash),"Mật khẩu cũ không đúng.");Check(Database.ThucThi("UPDATE dbo.tai_khoan_kh SET mat_khau_hash=@p WHERE id=@id AND mat_khau_hash=@old",P("@p",MatKhauHelper.Bam(pw)),P("@id",id),P("@old",hash))==1,"Mật khẩu đã thay đổi; thử lại.");
        }
}
