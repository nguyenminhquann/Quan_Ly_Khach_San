using QuanLyKhachSan.DAL;
using QuanLyKhachSan.DAL.Models;

namespace QuanLyKhachSan.BLL
{
    public class NhaCungCapBLL
    {
        private readonly NhaCungCapDAL nhaCungCapDAL = new NhaCungCapDAL();

        public List<NhaCungCap> LayTatCa()
        {
            return nhaCungCapDAL.LayTatCa();
        }

        public List<NhaCungCap> TimKiem(string tuKhoa)
        {
            if (string.IsNullOrWhiteSpace(tuKhoa))
                return nhaCungCapDAL.LayTatCa();

            return nhaCungCapDAL.TimKiem(tuKhoa.Trim());
        }

        public void Them(NhaCungCap ncc)
        {
            KiemTraHopLe(ncc);

            if (nhaCungCapDAL.KiemTraTrungMa(ncc.MaNCC))
                throw new Exception("Mã nhà cung cấp đã tồn tại!");

            nhaCungCapDAL.Them(ncc);
        }

        public void CapNhat(NhaCungCap ncc)
        {
            if (ncc.Id <= 0)
                throw new Exception("Vui lòng chọn nhà cung cấp cần sửa!");

            KiemTraHopLe(ncc);

            if (nhaCungCapDAL.KiemTraTrungMa(ncc.MaNCC, ncc.Id))
                throw new Exception("Mã nhà cung cấp đã bị trùng!");

            nhaCungCapDAL.CapNhat(ncc);
        }

        public void Xoa(int id)
        {
            if (id <= 0)
                throw new Exception("Vui lòng chọn nhà cung cấp cần xóa!");

            int soPhieuNhap = nhaCungCapDAL.DemSoPhieuNhap(id);
            if (soPhieuNhap > 0)
                throw new Exception(
                    $"Không thể xóa nhà cung cấp này vì đang có {soPhieuNhap} phiếu nhập.");

            nhaCungCapDAL.Xoa(id);
        }

        private void KiemTraHopLe(NhaCungCap ncc)
        {
            ncc.MaNCC = ncc.MaNCC?.Trim() ?? "";
            ncc.TenNCC = ncc.TenNCC?.Trim() ?? "";
            ncc.SoDienThoai = ncc.SoDienThoai?.Trim();
            ncc.DiaChi = ncc.DiaChi?.Trim();

            if (string.IsNullOrWhiteSpace(ncc.MaNCC))
                throw new Exception("Vui lòng nhập mã nhà cung cấp!");

            if (ncc.MaNCC.Length > 20)
                throw new Exception("Mã nhà cung cấp không được quá 20 ký tự!");

            if (string.IsNullOrWhiteSpace(ncc.TenNCC))
                throw new Exception("Vui lòng nhập tên nhà cung cấp!");

            if (ncc.TenNCC.Length > 100)
                throw new Exception("Tên nhà cung cấp không được quá 100 ký tự!");

            if (ncc.SoDienThoai?.Length > 15)
                throw new Exception("Số điện thoại không được quá 15 ký tự!");

            if (ncc.DiaChi?.Length > 255)
                throw new Exception("Địa chỉ không được quá 255 ký tự!");
        }
    }
}