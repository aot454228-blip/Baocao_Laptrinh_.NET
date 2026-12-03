using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace HighlandsBanHang.Data
{
    // Chạy các script SQL nhúng trong exe (sql/cai-dat.sql, sql/menu-mau.sql), tách theo dòng "GO".
    public static class CaiDatCSDL
    {
        public static bool DaCaiDat()
        {
            object v = Database.LayGiaTri(
                "SELECT CASE WHEN OBJECT_ID('kich_co') IS NOT NULL AND OBJECT_ID('chi_tiet_topping') IS NOT NULL "
                + "AND COL_LENGTH('don_hang','phuong_thuc') IS NOT NULL AND COL_LENGTH('don_hang','nhan_vien') IS NOT NULL "
                + "AND COL_LENGTH('chi_tiet_don_hang','kich_co') IS NOT NULL "
                + "AND COL_LENGTH('tai_khoan_nv','mat_khau_hash') IS NOT NULL AND OBJECT_ID('don_ban') IS NOT NULL "
                + "AND OBJECT_ID('don_ban_ct') IS NOT NULL AND OBJECT_ID('don_ban_topping') IS NOT NULL "
                + "AND OBJECT_ID('don_ban_nhat_ky') IS NOT NULL THEN 1 ELSE 0 END");
            return Convert.ToInt32(v) == 1;
        }

        public static bool CoSanPham()
        {
            object v = Database.LayGiaTri(
                "SELECT CASE WHEN OBJECT_ID('san_pham') IS NOT NULL AND EXISTS (SELECT 1 FROM san_pham) THEN 1 ELSE 0 END");
            return Convert.ToInt32(v) == 1;
        }

        public static void CaiDat()
        {
            ChayScript("cai-dat.sql");
        }

        // Đưa các đơn đã thanh toán có sẵn trong don_hang (chưa có trong sổ don_ban) vào lịch sử giao dịch. Chỉ THÊM dữ liệu.
        public static void DongBoDonCu()
        {
            object v = Database.LayGiaTri(
                "SELECT CASE WHEN EXISTS (SELECT 1 FROM don_hang d WHERE NOT EXISTS (SELECT 1 FROM don_ban b WHERE b.don_hang_id = d.id)) THEN 1 ELSE 0 END");
            if (Convert.ToInt32(v) == 1) ChayScript("dong-bo-don-cu.sql");
        }

        public static void NapMenuMau()
        {
            ChayScript("menu-mau.sql");
        }

        private static void ChayScript(string tenResource)
        {
            string noiDung;
            using (Stream s = Assembly.GetExecutingAssembly().GetManifestResourceStream(tenResource))
            {
                if (s == null) throw new Exception("Thiếu script " + tenResource + " trong chương trình");
                using (StreamReader r = new StreamReader(s))
                {
                    noiDung = r.ReadToEnd();
                }
            }

            string[] batches = Regex.Split(noiDung, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase);
            using (SqlConnection conn = Database.MoKetNoi())
            {
                foreach (string b in batches)
                {
                    string sql = b.Trim();
                    if (sql.Length == 0) continue;
                    // Batch đánh dấu SSMS-ONLY (CREATE DATABASE / USE) chỉ dành cho khi chạy tay trong SSMS
                    if (sql.Contains("-- SSMS-ONLY")) continue;
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }
    }
}
