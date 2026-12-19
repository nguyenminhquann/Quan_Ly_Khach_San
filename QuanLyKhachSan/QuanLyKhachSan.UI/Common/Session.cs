using QuanLyKhachSan.DAL.Models;

namespace QuanLyKhachSan.UI.Common
{
    public static class Session
    {
        public static NhanVien? NguoiDungHienTai { get; set; }

        public static void DangXuat()
        {
            NguoiDungHienTai = null;
        }
    }
}