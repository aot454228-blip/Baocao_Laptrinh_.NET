using System.Data;
using Microsoft.Data.SqlClient;

namespace HighlandsWinForms.Data
{
    public static class Database
    {
        public static string ChuoiKetNoi => HighlandsBanHang.Data.Database.CauHinh?.TaoChuoiKetNoi()
            ?? throw new InvalidOperationException("Chưa cấu hình SQL Server.");

        // Tạo tham số, giá trị null sẽ thành NULL trong SQL
        public static SqlParameter Tham(string ten, object giaTri)
        {
            return new SqlParameter(ten, giaTri ?? DBNull.Value);
        }

        // SELECT -> DataTable
        public static DataTable LayBang(string sql, params SqlParameter[] ps)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(ChuoiKetNoi))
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

        // INSERT / UPDATE / DELETE
        public static int ThucThi(string sql, params SqlParameter[] ps)
        {
            using (SqlConnection conn = new SqlConnection(ChuoiKetNoi))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddRange(ps);
                conn.Open();
                try
                {
                    return cmd.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    // 2601 / 2627: vi phạm ràng buộc UNIQUE (ví dụ 2 người thêm trùng cùng lúc)
                    if (ex.Number == 2601 || ex.Number == 2627)
                    {
                        throw new Exception("Dữ liệu bị trùng với bản ghi đã có (tên hoặc mã đã tồn tại)");
                    }
                    throw;
                }
            }
        }

        // SELECT trả về 1 giá trị (COUNT, SUM, ...)
        public static object LayGiaTri(string sql, params SqlParameter[] ps)
        {
            using (SqlConnection conn = new SqlConnection(ChuoiKetNoi))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddRange(ps);
                conn.Open();
                return cmd.ExecuteScalar();
            }
        }
    }
}
