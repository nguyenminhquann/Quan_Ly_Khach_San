using System.Data;
using Microsoft.Data.SqlClient;

namespace QuanLyKhachSan.DAL
{
    public static class LoaiPhongDAL
    {
        public static DataTable LayTatCa()
        {
            string sql = @"SELECT lp.MaLoai, lp.TenLoai, lp.DonGiaNgay, lp.DonGiaGio, lp.MoTa,
                          COUNT(p.MaPhong) AS TongSoPhong,
                          SUM(CASE WHEN p.TrangThai = N'Trống' THEN 1 ELSE 0 END) AS SoPhongTrong
                   FROM LoaiPhong lp
                   LEFT JOIN Phong p ON lp.MaLoai = p.MaLoai
                   GROUP BY lp.MaLoai, lp.TenLoai, lp.DonGiaNgay, lp.DonGiaGio, lp.MoTa";
            return DatabaseHelper.ExecuteQuery(sql);
        }

        public static DataTable TimKiem(string tuKhoa)
        {
            string sql = @"SELECT lp.MaLoai, lp.TenLoai, lp.DonGiaNgay, lp.DonGiaGio, lp.MoTa,
                          COUNT(p.MaPhong) AS TongSoPhong,
                          SUM(CASE WHEN p.TrangThai = N'Trống' THEN 1 ELSE 0 END) AS SoPhongTrong
                   FROM LoaiPhong lp
                   LEFT JOIN Phong p ON lp.MaLoai = p.MaLoai
                   WHERE lp.MaLoai LIKE @TuKhoa OR lp.TenLoai LIKE @TuKhoa
                   GROUP BY lp.MaLoai, lp.TenLoai, lp.DonGiaNgay, lp.DonGiaGio, lp.MoTa";
            SqlParameter[] prms = { new SqlParameter("@TuKhoa", "%" + tuKhoa + "%") };
            return DatabaseHelper.ExecuteQuery(sql, prms);
        }

        public static int Them(string maLoai, string tenLoai, decimal giaNgay, decimal giaGio, string moTa)
        {
            string sql = @"INSERT INTO LoaiPhong (MaLoai, TenLoai, DonGiaNgay, DonGiaGio, MoTa)
                           VALUES (@MaLoai, @TenLoai, @GiaNgay, @GiaGio, @MoTa)";
            SqlParameter[] prms = {
                new SqlParameter("@MaLoai", maLoai),
                new SqlParameter("@TenLoai", tenLoai),
                new SqlParameter("@GiaNgay", giaNgay),
                new SqlParameter("@GiaGio", giaGio),
                new SqlParameter("@MoTa", moTa)
            };
            return DatabaseHelper.ExecuteNonQuery(sql, prms);
        }

        public static int Sua(string maLoai, string tenLoai, decimal giaNgay, decimal giaGio, string moTa)
        {
            string sql = @"UPDATE LoaiPhong 
                           SET TenLoai = @TenLoai, DonGiaNgay = @GiaNgay, DonGiaGio = @GiaGio, MoTa = @MoTa
                           WHERE MaLoai = @MaLoai";
            SqlParameter[] prms = {
                new SqlParameter("@MaLoai", maLoai),
                new SqlParameter("@TenLoai", tenLoai),
                new SqlParameter("@GiaNgay", giaNgay),
                new SqlParameter("@GiaGio", giaGio),
                new SqlParameter("@MoTa", moTa)
            };
            return DatabaseHelper.ExecuteNonQuery(sql, prms);
        }

        public static int Xoa(string maLoai)
        {
            string sql = "DELETE FROM LoaiPhong WHERE MaLoai = @MaLoai";
            SqlParameter[] prms = { new SqlParameter("@MaLoai", maLoai) };
            return DatabaseHelper.ExecuteNonQuery(sql, prms);
        }
    }
}