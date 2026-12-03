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
 static SqlParameter P(string k,object v)=>Database.Tham(k,v);
 static void Check(bool ok,string message){if(!ok)throw new InvalidOperationException(message);}
 public static void Install(){using var stream=typeof(KhachDAL).Assembly.GetManifestResourceStream("khach-hang.sql");
         using var reader=new StreamReader(stream!); Database.ThucThi(reader.ReadToEnd());}
 static SqlCommand Cmd(SqlConnection c,SqlTransaction t,string sql,params SqlParameter[] ps){var cmd=new SqlCommand(sql,c,t);
        cmd.Parameters.AddRange(ps);return cmd;}
 static int Exec(SqlConnection c,SqlTransaction t,string sql,params SqlParameter[] ps){using var cmd=Cmd(c,t,sql,ps);
        return cmd.ExecuteNonQuery();}
 static object Scalar(SqlConnection c,SqlTransaction t,string sql,params SqlParameter[] ps){using var cmd=Cmd(c,t,sql,ps);
        return cmd.ExecuteScalar();}
 static DataTable Query(SqlConnection c,SqlTransaction t,string sql,params SqlParameter[] ps){using var cmd=Cmd(c,t,sql,ps);
        using var da=new SqlDataAdapter(cmd);var dt=new DataTable();da.Fill(dt);return dt;}
}
