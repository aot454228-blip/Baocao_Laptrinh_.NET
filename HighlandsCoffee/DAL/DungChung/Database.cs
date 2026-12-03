using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace HighlandsBanHang.Data
{
    public static class Database
    {
        private static string chuoiKetNoi;

        public static CauHinhKetNoi CauHinh { get; private set; }

        public static void DatCauHinh(CauHinhKetNoi c)
        {
            CauHinh = c;
            chuoiKetNoi = c.TaoChuoiKetNoi();
        }

        public static SqlParameter Tham(string ten, object giaTri)
        {
            return new SqlParameter(ten, giaTri ?? DBNull.Value);
        }

        public static SqlConnection MoKetNoi()
        {
            SqlConnection conn = new SqlConnection(chuoiKetNoi);
            try
            {
                conn.Open();
            }
            catch
            {
                conn.Dispose();
                throw;
            }
            return conn;
        }

        public static DataTable LayBang(string sql, params SqlParameter[] ps)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(chuoiKetNoi))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddRange(ps);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }

        public static int ThucThi(string sql, params SqlParameter[] ps)
        {
            using (SqlConnection conn = MoKetNoi())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddRange(ps);
                return cmd.ExecuteNonQuery();
            }
        }

        public static object LayGiaTri(string sql, params SqlParameter[] ps)
        {
            using (SqlConnection conn = MoKetNoi())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddRange(ps);
                return cmd.ExecuteScalar();
            }
        }

        // Thử mở kết nối bằng cấu hình c (ném lỗi nếu không được)
        public static void ThuKetNoi(CauHinhKetNoi c)
        {
            using (SqlConnection conn = new SqlConnection(c.TaoChuoiKetNoi()))
            {
                conn.Open();
            }
        }

        // Tạo CSDL nếu chưa có (kết nối vào master)
        public static void TaoCoSoDuLieu(CauHinhKetNoi c)
        {
            SqlConnectionStringBuilder b = c.TaoBuilder();
            string ten = b.InitialCatalog;
            b.InitialCatalog = "master";
            using (SqlConnection conn = new SqlConnection(b.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(
                "IF DB_ID(@n) IS NULL EXEC('CREATE DATABASE ' + QUOTENAME(@n))", conn))
            {
                cmd.Parameters.AddWithValue("@n", ten);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
