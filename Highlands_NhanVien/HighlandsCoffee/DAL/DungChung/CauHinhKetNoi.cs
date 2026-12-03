using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Data.SqlClient;

namespace HighlandsBanHang.Data
{
    // Thông tin kết nối SQL Server. KHÔNG có mật khẩu mặc định trong code và KHÔNG bao giờ ghi mật khẩu ra file:
    //   - Windows Authentication: không cần mật khẩu.
    //   - SQL Authentication: mật khẩu nhập lúc mở app (FormKetNoi) hoặc lấy từ biến môi trường HIGHLANDS_DB_PASSWORD.
    //   - Biến môi trường HIGHLANDS_DB_CONNECTION (nếu có) được dùng nguyên văn.
    public class CauHinhKetNoi
    {
        public const string BienChuoiKetNoi = "HIGHLANDS_DB_CONNECTION";
        public const string BienMatKhau = "HIGHLANDS_DB_PASSWORD";

        public string MayChu = @"localhost\SQLEXPRESS";
        public string CoSoDuLieu = "HighlandsDB";
        public bool DungWindows = true;
        public string TaiKhoan = "";
        public string MatKhau = "";          // chỉ nằm trong bộ nhớ
        public bool TinCayChungChi = true;
        public string DiaChiAnh = "http://localhost:8080";
        public string ChuoiRieng;            // lấy từ biến môi trường, nếu có

        public static string DuongDanFile
        {
            get { return Path.Combine(AppContext.BaseDirectory, "ketnoi.config"); }
        }

        public static CauHinhKetNoi Tai()
        {
            CauHinhKetNoi c = new CauHinhKetNoi();
            try
            {
                if (File.Exists(DuongDanFile))
                {
                    foreach (string dong in File.ReadAllLines(DuongDanFile))
                    {
                        string d = dong.Trim();
                        if (d.Length == 0 || d.StartsWith("#")) continue;
                        int i = d.IndexOf('=');
                        if (i <= 0) continue;
                        string k = d.Substring(0, i).Trim();
                        string v = d.Substring(i + 1).Trim();
                        switch (k.ToLowerInvariant())
                        {
                            case "maychu": if (v != "") c.MayChu = v; break;
                            case "cosodulieu": if (v != "") c.CoSoDuLieu = v; break;
                            case "xacthuc": c.DungWindows = !v.Equals("Sql", StringComparison.OrdinalIgnoreCase); break;
                            case "taikhoan": c.TaiKhoan = v; break;
                            case "tincaychungchi": c.TinCayChungChi = !v.Equals("false", StringComparison.OrdinalIgnoreCase); break;
                            case "diachianh": if (v != "") c.DiaChiAnh = v; break;
                        }
                    }
                }
            }
            catch
            {
                // file hỏng thì dùng giá trị mặc định
            }

            string mk = Environment.GetEnvironmentVariable(BienMatKhau);
            if (!string.IsNullOrEmpty(mk)) c.MatKhau = mk;
            string chuoi = Environment.GetEnvironmentVariable(BienChuoiKetNoi);
            if (!string.IsNullOrWhiteSpace(chuoi)) c.ChuoiRieng = chuoi;
            return c;
        }

        // Ghi lại phần không bí mật (tên server, DB, cách đăng nhập, tên tài khoản)
        public void Luu()
        {
            List<string> d = new List<string>();
            d.Add("# Cấu hình kết nối SQL Server. File này KHÔNG chứa mật khẩu.");
            d.Add("MayChu=" + MayChu);
            d.Add("CoSoDuLieu=" + CoSoDuLieu);
            d.Add("XacThuc=" + (DungWindows ? "Windows" : "Sql"));
            d.Add("TaiKhoan=" + TaiKhoan);
            d.Add("TinCayChungChi=" + (TinCayChungChi ? "true" : "false"));
            d.Add("DiaChiAnh=" + DiaChiAnh);
            File.WriteAllLines(DuongDanFile, d.ToArray());
        }

        public SqlConnectionStringBuilder TaoBuilder()
        {
            SqlConnectionStringBuilder b;
            if (!string.IsNullOrWhiteSpace(ChuoiRieng))
            {
                b = new SqlConnectionStringBuilder(ChuoiRieng);
            }
            else
            {
                b = new SqlConnectionStringBuilder();
                b.DataSource = MayChu;
                b.InitialCatalog = CoSoDuLieu;
                b.TrustServerCertificate = TinCayChungChi;
                if (DungWindows)
                {
                    b.IntegratedSecurity = true;
                }
                else
                {
                    b.UserID = TaiKhoan;
                    b.Password = MatKhau;
                }
            }
            b.ConnectTimeout = 5; // SQL Server tắt thì báo lỗi sau 5 giây
            b.ApplicationName = "HighlandsBanHang";
            return b;
        }

        public string TaoChuoiKetNoi()
        {
            return TaoBuilder().ConnectionString;
        }

        // Bản sao để sửa trong hộp thoại kết nối mà không ảnh hưởng bản đang chạy
        public CauHinhKetNoi BanSao()
        {
            return (CauHinhKetNoi)MemberwiseClone();
        }
    }
}
