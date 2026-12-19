using QuanLyKhachSan.DAL;
using QuanLyKhachSan.DAL.Models;

namespace QuanLyKhachSan.BLL
{
    public class LoaiPhongBLL
    {
        private readonly LoaiPhongDAL loaiPhongDAL = new LoaiPhongDAL();

        public List<LoaiPhong> LayTatCa()
        {
            return loaiPhongDAL.LayTatCa();
        }

        public List<LoaiPhong> TimKiem(string tuKhoa)
        {
            if (string.IsNullOrWhiteSpace(tuKhoa))
                return loaiPhongDAL.LayTatCa();

            return loaiPhongDAL.TimKiem(tuKhoa.Trim());
        }

        public void Them(LoaiPhong lp)
        {
            KiemTraHopLe(lp);

            if (loaiPhongDAL.KiemTraTrungMa(lp.MaLoai))
                throw new Exception("Mã loại phòng đã tồn tại!");

            loaiPhongDAL.Them(lp);
        }

        public void CapNhat(LoaiPhong lp)
        {
            if (lp.Id <= 0)
                throw new Exception("Vui lòng chọn loại phòng cần sửa!");

            KiemTraHopLe(lp);

            if (loaiPhongDAL.KiemTraTrungMa(lp.MaLoai, lp.Id))
                throw new Exception("Mã loại phòng đã bị trùng với loại phòng khác!");

            loaiPhongDAL.CapNhat(lp);
        }

        public void Xoa(int id)
        {
            if (id <= 0)
                throw new Exception("Vui lòng chọn loại phòng cần xóa!");

            int soPhong = loaiPhongDAL.DemSoPhong(id);
            if (soPhong > 0)
                throw new Exception($"Không thể xóa! Loại phòng này đang có {soPhong} phòng.");

            loaiPhongDAL.Xoa(id);
        }

        private void KiemTraHopLe(LoaiPhong lp)
        {
            lp.MaLoai = lp.MaLoai.Trim();
            lp.TenLoai = lp.TenLoai.Trim();
            lp.MoTa = lp.MoTa?.Trim();

            if (string.IsNullOrWhiteSpace(lp.MaLoai))
                throw new Exception("Vui lòng nhập mã loại phòng!");

            if (string.IsNullOrWhiteSpace(lp.TenLoai))
                throw new Exception("Vui lòng nhập tên loại phòng!");

            if (lp.DonGiaNgay <= 0)
                throw new Exception("Đơn giá ngày phải lớn hơn 0!");

            if (lp.DonGiaGio <= 0)
                throw new Exception("Đơn giá giờ phải lớn hơn 0!");
        }
    }
}