using System.Data;
using Microsoft.Data.SqlClient;

namespace QuanLyKhachSan.DAL
{
    public static class PhongDAL
    {
        public static DataTable LayDanhSach(string? trangThai)
        {
            string sql = @"SELECT p.MaPhong, p.TenPhong, lp.TenLoai, p.Tang, p.SoNguoiToiDa, p.TrangThai
                           FROM Phong p
                           INNER JOIN LoaiPhong lp ON p.MaLoai = lp.MaLoai
                           WHERE @TrangThai IS NULL OR p.TrangThai = @TrangThai
                           ORDER BY p.Tang, p.MaPhong";
            SqlParameter[] prms = {
                new SqlParameter("@TrangThai", SqlDbType.NVarChar, 20)
                {
                    Value = (object?)trangThai ?? DBNull.Value
                }
            };
            return DatabaseHelper.ExecuteQuery(sql, prms);
        }
    }
}
