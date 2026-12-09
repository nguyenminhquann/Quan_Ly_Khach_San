using System.Data;
using Microsoft.Data.SqlClient;

namespace QuanLyKhachSan.DAL
{
    public static class DatabaseHelper
    {
        // Chuỗi kết nối đúng tên SQL Server trên máy bạn
        private static readonly string ConnectionString =
            @"Server=.\SQLEXPRESS;Database=QuanLyKhachSan;Integrated Security=True;TrustServerCertificate=True;";

        // Dùng cho lệnh SELECT (lấy dữ liệu đổ ra bảng)
        public static DataTable ExecuteQuery(string sql, SqlParameter[]? parameters = null)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }

        // Dùng cho lệnh INSERT, UPDATE, DELETE
        public static int ExecuteNonQuery(string sql, SqlParameter[]? parameters = null)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        // Dùng khi chỉ cần lấy 1 giá trị duy nhất (VD: COUNT, SUM)
        public static object? ExecuteScalar(string sql, SqlParameter[]? parameters = null)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                conn.Open();
                return cmd.ExecuteScalar();
            }
        }
    }
}