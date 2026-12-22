using QuanLyKhachSan.DAL;
using QuanLyKhachSan.DAL.Models;

namespace QuanLyKhachSan.BLL
{
    public class DichVuBLL
    {
        private readonly DichVuDAL dichVuDAL = new DichVuDAL();

        public List<DichVu> LayTatCa()
        {
            return dichVuDAL.LayTatCa();
        }

        public List<DichVu> TimKiem(string tuKhoa)
        {
            if (string.IsNullOrWhiteSpace(tuKhoa))
                return dichVuDAL.LayTatCa();

            return dichVuDAL.TimKiem(tuKhoa.Trim());
        }

        public void Them(DichVu dv)
        {
            KiemTraHopLe(dv);

            if (dichVuDAL.KiemTraTrungMa(dv.MaDV))
                throw new Exception("Mã dịch vụ đã tồn tại!");

            dv.SoLuongTon = 0;
            dichVuDAL.Them(dv);
        }

        public void CapNhat(DichVu dv)
        {
            if (dv.Id <= 0)
                throw new Exception("Vui lòng chọn dịch vụ cần sửa!");

            KiemTraHopLe(dv);

            if (dichVuDAL.KiemTraTrungMa(dv.MaDV, dv.Id))
                throw new Exception("Mã dịch vụ đã bị trùng!");

            dichVuDAL.CapNhat(dv);
        }

        public void Xoa(int id)
        {
            if (id <= 0)
                throw new Exception("Vui lòng chọn dịch vụ cần xóa!");

            int soLanSuDung = dichVuDAL.DemSoLanSuDung(id);
            if (soLanSuDung > 0)
                throw new Exception(
                    "Không thể xóa dịch vụ/hàng hóa đã có trong phiếu nhập hoặc phiếu sử dụng.");

            dichVuDAL.Xoa(id);
        }
        public void KiemTraDuocNhapKho(int dichVuId)
        {
            if (dichVuId <= 0)
                throw new Exception("Mặt hàng không hợp lệ!");

            var dv = dichVuDAL.LayTheoId(dichVuId);
            if (dv == null)
                throw new Exception("Không tìm thấy mặt hàng!");

            if (!dv.LaHangHoa)
                throw new Exception("Chỉ hàng hóa/minibar mới được nhập kho!");
        }
        public void CongTonKho(int dichVuId, int soLuongNhap)
        {
            if (dichVuId <= 0)
                throw new Exception("Mặt hàng không hợp lệ!");

            if (soLuongNhap <= 0)
                throw new Exception("Số lượng nhập phải lớn hơn 0!");

            var dv = dichVuDAL.LayTheoId(dichVuId);
            if (dv == null)
                throw new Exception("Không tìm thấy mặt hàng!");

            if (!dv.LaHangHoa)
                throw new Exception("Chỉ hàng hóa/minibar mới được nhập kho!");

            int tonMoi = dv.SoLuongTon + soLuongNhap;
            dichVuDAL.CapNhatSoLuongTon(dv.Id, tonMoi);
        }

        public void TruTonKho(int dichVuId, int soLuongSuDung)
        {
            if (dichVuId <= 0)
                throw new Exception("Mặt hàng không hợp lệ!");

            if (soLuongSuDung <= 0)
                throw new Exception("Số lượng sử dụng phải lớn hơn 0!");

            var dv = dichVuDAL.LayTheoId(dichVuId);
            if (dv == null)
                throw new Exception("Không tìm thấy dịch vụ/hàng hóa!");

            // Dịch vụ không quản lý tồn kho thì không trừ số lượng.
            if (!dv.LaHangHoa)
                return;

            if (dv.SoLuongTon < soLuongSuDung)
                throw new Exception($"Tồn kho của \"{dv.TenDV}\" không đủ!");

            int tonMoi = dv.SoLuongTon - soLuongSuDung;
            dichVuDAL.CapNhatSoLuongTon(dv.Id, tonMoi);
        }
        public List<ChiTietDatPhong> LayPhongDangO()
        {
            return dichVuDAL.LayPhongDangO();
        }
        public void GoiDichVu(int chiTietDatPhongId, int dichVuId, int soLuong)
        {
            if (chiTietDatPhongId <= 0)
                throw new Exception("Vui lòng chọn phòng đang ở!");

            if (dichVuId <= 0)
                throw new Exception("Vui lòng chọn dịch vụ!");

            if (soLuong <= 0)
                throw new Exception("Số lượng phải lớn hơn 0!");

            var chiTietPhong = dichVuDAL.LayChiTietPhongDangO(chiTietDatPhongId);
            if (chiTietPhong == null)
                throw new Exception("Phòng này không còn lượt ở đang hoạt động!");

            var dichVu = dichVuDAL.LayTheoId(dichVuId);
            if (dichVu == null)
                throw new Exception("Không tìm thấy dịch vụ!");

            TruTonKho(dichVuId, soLuong);

            var chiTiet = new ChiTietDichVu
            {
                PhieuDatPhongId = chiTietPhong.PhieuDatPhongId,
                PhongId = chiTietPhong.PhongId,
                DichVuId = dichVuId,
                SoLuong = soLuong,
                DonGiaLucBan = dichVu.DonGia,
                NgaySuDung = DateTime.Now
            };

            dichVuDAL.ThemChiTietDichVu(chiTiet);
        }

        private void KiemTraHopLe(DichVu dv)
        {
            dv.MaDV = dv.MaDV?.Trim() ?? "";
            dv.TenDV = dv.TenDV?.Trim() ?? "";
            dv.LoaiDV = dv.LoaiDV?.Trim() ?? "";
            dv.DonViTinh = dv.DonViTinh?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(dv.MaDV))
                throw new Exception("Vui lòng nhập mã dịch vụ!");

            if (dv.MaDV.Length > 20)
                throw new Exception("Mã dịch vụ không được quá 20 ký tự!");

            if (string.IsNullOrWhiteSpace(dv.TenDV))
                throw new Exception("Vui lòng nhập tên dịch vụ!");

            if (dv.TenDV.Length > 100)
                throw new Exception("Tên dịch vụ không được quá 100 ký tự!");

            if (string.IsNullOrWhiteSpace(dv.LoaiDV))
                throw new Exception("Vui lòng nhập loại dịch vụ!");

            if (dv.LoaiDV.Length > 50)
                throw new Exception("Loại dịch vụ không được quá 50 ký tự!");

            if (string.IsNullOrWhiteSpace(dv.DonViTinh))
                throw new Exception("Vui lòng nhập đơn vị tính!");

            if (dv.DonViTinh.Length > 30)
                throw new Exception("Đơn vị tính không được quá 30 ký tự!");

            if (dv.DonGia <= 0)
                throw new Exception("Đơn giá phải lớn hơn 0!");
        }
    }
}