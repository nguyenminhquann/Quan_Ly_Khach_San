using QuanLyKhachSan.DAL;
using QuanLyKhachSan.DAL.Models;

namespace QuanLyKhachSan.BLL
{
    public class DatPhongBLL
    {
        private readonly DatPhongDAL datPhongDAL = new DatPhongDAL();

        public List<PhieuDatPhong> LayDanhSachPhieu() => datPhongDAL.LayDanhSachPhieu();
        public List<Phong> LayDanhSachPhong() => datPhongDAL.LayDanhSachPhong();
        public List<NhanVien> LayDanhSachNhanVien() => datPhongDAL.LayDanhSachNhanVien();

        public void LapPhieuDat(
            string maPhieu,
            int khachHangId,
            int nhanVienId,
            int phongId,
            DateTime ngayNhan,
            DateTime ngayTra,
            string? tienCocText,
            string? ghiChu)
        {
            if (string.IsNullOrWhiteSpace(maPhieu))
                throw new Exception("Vui lòng nhập mã phiếu đặt phòng.");

            string maTrim = maPhieu.Trim().ToUpper();
            if (maTrim.Length > 20)
                throw new Exception("Mã phiếu không được vượt quá 20 ký tự.");

            if (datPhongDAL.KiemTraTrungMaPhieu(maTrim))
                throw new Exception($"Mã phiếu \"{maTrim}\" đã tồn tại.");

            if (khachHangId <= 0)
                throw new Exception("Vui lòng chọn khách hàng.");

            if (nhanVienId <= 0)
                throw new Exception("Vui lòng chọn nhân viên lập phiếu.");

            if (phongId <= 0)
                throw new Exception("Vui lòng chọn phòng.");

            if (ngayTra.Date <= ngayNhan.Date)
                throw new Exception("Ngày trả dự kiến phải sau ngày nhận phòng.");

            decimal tienCoc = 0;
            if (!string.IsNullOrWhiteSpace(tienCocText))
            {
                if (!decimal.TryParse(tienCocText.Trim(), out tienCoc) || tienCoc < 0)
                    throw new Exception("Tiền cọc phải là số hợp lệ và không âm.");
            }

            if (datPhongDAL.KiemTraTrungPhong(phongId, ngayNhan, ngayTra))
                throw new Exception("Phòng này đã có người đặt hoặc đang ở trong khoảng thời gian đã chọn.");

            PhieuDatPhong phieu = new PhieuDatPhong
            {
                MaPhieu = maTrim,
                KhachHangId = khachHangId,
                NhanVienId = nhanVienId,
                NgayDat = DateTime.Now,
                NgayNhanDuKien = ngayNhan,
                NgayTraDuKien = ngayTra,
                TienCoc = tienCoc,
                TrangThai = "Đã đặt",
                GhiChu = ghiChu?.Trim()
            };

            datPhongDAL.LapPhieuDat(phieu, new List<int> { phongId });
        }

        public void NhanPhong(int phieuId)
        {
            var phieu = datPhongDAL.LayTheoId(phieuId);
            if (phieu == null)
                throw new Exception("Vui lòng chọn phiếu đặt phòng cần nhận.");

            if (phieu.TrangThai != "Đã đặt")
                throw new Exception($"Chỉ có thể nhận phòng cho phiếu đang ở trạng thái \"Đã đặt\" (hiện tại: {phieu.TrangThai}).");

            datPhongDAL.CapNhatTrangThai(phieuId, "Đang ở", "Đang ở");
        }

        public void HuyDat(int phieuId)
        {
            var phieu = datPhongDAL.LayTheoId(phieuId);
            if (phieu == null)
                throw new Exception("Vui lòng chọn phiếu đặt phòng cần hủy.");

            if (phieu.TrangThai != "Đã đặt")
                throw new Exception($"Chỉ có thể hủy phiếu đang ở trạng thái \"Đã đặt\" (hiện tại: {phieu.TrangThai}).");

            datPhongDAL.CapNhatTrangThai(phieuId, "Đã hủy", "Trống");
        }
    }
}