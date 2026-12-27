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
                throw new Exception("Sai tên đăng nhập hoặc mật khẩu (hoặc tài khoản đã bị khóa)!");

            return nv;
        }

        public List<NhanVien> LayTatCa()
        {
            return nhanVienDAL.LayTatCa();
        }

        public List<NhanVien> TimKiem(string? tuKhoa)
        {
            if (string.IsNullOrWhiteSpace(tuKhoa))
                return nhanVienDAL.LayTatCa();

            return nhanVienDAL.TimKiem(tuKhoa.Trim());
        }

        public void Them(NhanVien nv)
        {
            KiemTraHopLe(nv, laThemMoi: true);

            if (nhanVienDAL.KiemTraTrungMaNV(nv.MaNV))
                throw new Exception("Mã nhân viên đã tồn tại!");

            if (nhanVienDAL.KiemTraTrungTenDangNhap(nv.TenDangNhap))
                throw new Exception("Tên đăng nhập đã được sử dụng!");

            nhanVienDAL.Them(nv);
        }

        public void CapNhat(NhanVien nv)
        {
            if (nv.Id <= 0)
                throw new Exception("Vui lòng chọn nhân viên cần sửa!");

            KiemTraHopLe(nv, laThemMoi: false);

            if (nhanVienDAL.KiemTraTrungMaNV(nv.MaNV, nv.Id))
                throw new Exception("Mã nhân viên bị trùng với nhân viên khác!");

            if (nhanVienDAL.KiemTraTrungTenDangNhap(nv.TenDangNhap, nv.Id))
                throw new Exception("Tên đăng nhập đã bị trùng với nhân viên khác!");

            nhanVienDAL.CapNhat(nv);
        }

        public void Xoa(int id, int idNguoiDangDangNhap)
        {
            if (id <= 0)
                throw new Exception("Vui lòng chọn nhân viên cần xóa!");

            if (id == idNguoiDangDangNhap)
                throw new Exception("Không thể xóa tài khoản đang đăng nhập!");

            if (nhanVienDAL.CoDuLieuLienQuan(id))
                throw new Exception("Không thể xóa! Nhân viên này đã từng lập phiếu/hóa đơn. Hãy bỏ tick 'Đang làm việc' để khóa tài khoản.");

            nhanVienDAL.Xoa(id);
        }

        private void KiemTraHopLe(NhanVien nv, bool laThemMoi)
        {
            nv.MaNV = nv.MaNV.Trim();
            nv.HoTen = nv.HoTen.Trim();
            nv.TenDangNhap = nv.TenDangNhap.Trim();
            nv.SoDienThoai = nv.SoDienThoai?.Trim();

            if (string.IsNullOrWhiteSpace(nv.MaNV))
                throw new Exception("Vui lòng nhập mã nhân viên!");

            if (string.IsNullOrWhiteSpace(nv.HoTen))
                throw new Exception("Vui lòng nhập họ tên nhân viên!");

            if (string.IsNullOrWhiteSpace(nv.ChucVu))
                throw new Exception("Vui lòng chọn chức vụ!");

            if (string.IsNullOrWhiteSpace(nv.TenDangNhap))
                throw new Exception("Vui lòng nhập tên đăng nhập!");

            if (laThemMoi && string.IsNullOrWhiteSpace(nv.MatKhau))
                throw new Exception("Vui lòng nhập mật khẩu cho nhân viên mới!");
        }
    }
}