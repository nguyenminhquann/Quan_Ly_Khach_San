using QuanLyKhachSan.DAL;
using QuanLyKhachSan.DAL.Models;

namespace QuanLyKhachSan.BLL
{
    public class PhongBLL
    {
        private readonly PhongDAL phongDAL = new PhongDAL();

        public List<Phong> LayTatCa()
        {
            return phongDAL.LayTatCa();
        }

        public List<Phong> TimKiem(string? tuKhoa, int loaiPhongId = 0, string? trangThai = null)
        {
            return phongDAL.TimKiem(tuKhoa?.Trim(), loaiPhongId, trangThai);
        }

        public void Them(Phong phong)
        {
            KiemTraHopLe(phong);

            if (phongDAL.KiemTraTrungSoPhong(phong.SoPhong))
                throw new Exception("Số phòng này đã tồn tại!");

            phongDAL.Them(phong);
        }

        public void CapNhat(Phong phong)
        {
            if (phong.Id <= 0)
                throw new Exception("Vui lòng chọn phòng cần sửa!");

            KiemTraHopLe(phong);

            if (phongDAL.KiemTraTrungSoPhong(phong.SoPhong, phong.Id))
                throw new Exception("Số phòng đã bị trùng với phòng khác!");

            phongDAL.CapNhat(phong);
        }

        public void Xoa(int id)
        {
            if (id <= 0)
                throw new Exception("Vui lòng chọn phòng cần xóa!");

            if (phongDAL.DangDuocSuDung(id))
                throw new Exception("Không thể xóa! Phòng này đã có lịch sử đặt phòng hoặc dịch vụ.");

            phongDAL.Xoa(id);
        }

        private void KiemTraHopLe(Phong phong)
        {
            phong.SoPhong = phong.SoPhong.Trim();

            if (string.IsNullOrWhiteSpace(phong.SoPhong))
                throw new Exception("Vui lòng nhập số phòng!");

            if (phong.Tang <= 0)
                throw new Exception("Tầng phải là số nguyên lớn hơn 0!");

            if (phong.LoaiPhongId <= 0)
                throw new Exception("Vui lòng chọn loại phòng!");

            if (string.IsNullOrWhiteSpace(phong.TrangThai))
                throw new Exception("Vui lòng chọn trạng thái phòng!");
        }
    }
}