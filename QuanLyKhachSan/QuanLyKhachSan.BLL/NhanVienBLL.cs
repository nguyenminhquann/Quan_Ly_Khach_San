using QuanLyKhachSan.DAL;
using QuanLyKhachSan.DAL.Models;

namespace QuanLyKhachSan.BLL
{
    public class NhanVienBLL
    {
        private readonly NhanVienDAL nhanVienDAL = new NhanVienDAL();

        public NhanVien DangNhap(string tenDangNhap, string matKhau)
        {
            if (string.IsNullOrWhiteSpace(tenDangNhap))
                throw new Exception("Vui lòng nhập tên đăng nhập!");

            if (string.IsNullOrWhiteSpace(matKhau))
                throw new Exception("Vui lòng nhập mật khẩu!");

            var nv = nhanVienDAL.DangNhap(tenDangNhap.Trim(), matKhau);
            if (nv == null)
                throw new Exception("Sai tên đăng nhập hoặc mật khẩu!");

            return nv;
        }
    }
}