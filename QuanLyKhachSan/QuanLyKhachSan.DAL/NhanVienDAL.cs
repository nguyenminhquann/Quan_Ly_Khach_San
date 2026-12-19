using QuanLyKhachSan.DAL.Models;

namespace QuanLyKhachSan.DAL
{
    public class NhanVienDAL
    {
        public NhanVien? DangNhap(string tenDangNhap, string matKhau)
        {
            using var db = new QuanLyKhachSanDbContext();
            return db.NhanViens.FirstOrDefault(nv =>
                nv.TenDangNhap == tenDangNhap &&
                nv.MatKhau == matKhau &&
                nv.TrangThai);
        }

        public List<NhanVien> LayTatCa()
        {
            using var db = new QuanLyKhachSanDbContext();
            return db.NhanViens.ToList();
        }
    }
}