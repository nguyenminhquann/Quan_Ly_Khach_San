using System;
using System.Collections.Generic;
using System.Linq;
using QuanLyKhachSan.DAL;
using QuanLyKhachSan.DAL.Models;
namespace QuanLyKhachSan.BLL
{
    public class BangTinh
    {
        public int PhieuId;
        public int? KMId;
        public DateTime NgayTra;
        public decimal Phong, DichVu, PhuThu, Giam, Coc, Tong;
        public string DauVet = "";
        public string ThongBao => Tong < 0 ? "Cọc vượt số tiền phải trả. Cần xử lý hoàn cọc trước khi thanh toán." : "";
    }
    public class PhieuHoaDonThongTin
    {
        public int Id { get; set; }
        public string MaPhieu { get; set; } = "";
    }
    public class HoaDonBLL
    {
        public List<PhieuHoaDonThongTin> LayPhieuChoThanhToan()
        {
            using var dal = new HoaDonDAL();
            return dal.LayPhieuChoThanhToan().Select(p => new PhieuHoaDonThongTin { Id = p.Id, MaPhieu = p.MaPhieu }).ToList();
        }
        public BangTinh TinhTien(int? phieuId, int? kmId, decimal phuThu)
        {
            if (!phieuId.HasValue) throw new Exception("Chọn phiếu đặt phòng.");
            using var dal = new HoaDonDAL();
            return LapBangTinh(dal, phieuId.Value, kmId, phuThu, DateTime.Now);
        }
        private BangTinh LapBangTinh(HoaDonDAL dal, int id, int? kmId, decimal phuThu, DateTime lucTra)
        {
            var phieu = dal.TimPhieu(id) ?? throw new Exception("Phiếu không tồn tại.");
            if (dal.DaCoHoaDon(id)) throw new Exception("Phiếu đã có hóa đơn.");
            var phong = dal.LayChiTietPhong(id);
            if (phong.Count == 0 || phong.Any(c => c.NgayNhanThucTe == null || c.NgayTraThucTe != null)) throw new Exception("Tất cả phòng trong phiếu phải đã nhận và chưa trả.");
            if (phong.Select(c => c.PhongId).Distinct().Count() != phong.Count) throw new Exception("Phiếu có phòng trùng.");
            var bang = new BangTinh { PhieuId = id, KMId = kmId, NgayTra = lucTra, PhuThu = phuThu, Coc = phieu.TienCoc };
            if (bang.Coc < 0 || phuThu < 0) throw new Exception("Cọc hoặc phụ thu không hợp lệ.");
            foreach (var chiTiet in phong)
            {
                if (chiTiet.NgayNhanThucTe!.Value > lucTra || chiTiet.DonGiaLucDat < 0) throw new Exception("Giờ nhận hoặc đơn giá phòng không hợp lệ.");
                if (dal.PhongDangThueBoiPhieuKhac(chiTiet.PhongId, id)) throw new Exception("Phòng đang gắn với một lượt thuê khác.");
                var thoiGian = lucTra - chiTiet.NgayNhanThucTe.Value;
                double donVi;
                if (chiTiet.HinhThucThue == "Theo ngày") donVi = thoiGian.TotalDays;
                else if (chiTiet.HinhThucThue == "Theo giờ") donVi = thoiGian.TotalHours;
                else throw new Exception("Chưa hỗ trợ hình thức thuê: " + chiTiet.HinhThucThue);
                bang.Phong += chiTiet.DonGiaLucDat * (decimal)Math.Max(1, Math.Ceiling(donVi));
            }
            var dichVu = dal.LayDichVu(id);
            if (dichVu.Any(d => d.SoLuong < 0 || d.DonGiaLucBan < 0)) throw new Exception("Chi tiết dịch vụ không hợp lệ.");
            bang.DichVu = dichVu.Sum(d => d.SoLuong * d.DonGiaLucBan);
            if (kmId.HasValue)
            {
                var km = dal.TimKhuyenMai(kmId.Value) ?? throw new Exception("Không tìm thấy khuyến mãi.");
                if (!km.TrangThai || km.NgayBatDau.Date > lucTra.Date || km.NgayKetThuc.Date < lucTra.Date || km.PhanTramGiam < 0 || km.PhanTramGiam > 100) throw new Exception("Khuyến mãi không còn hợp lệ.");
                bang.Giam = decimal.Round((bang.Phong + bang.DichVu + bang.PhuThu) * km.PhanTramGiam / 100m, 0, MidpointRounding.AwayFromZero);
            }
            bang.Tong = bang.Phong + bang.DichVu + bang.PhuThu - bang.Giam - bang.Coc;
            bang.DauVet = string.Join("|", phong.Select(c => $"{c.Id}:{c.PhongId}:{c.NgayNhanThucTe!.Value.Ticks}:{c.HinhThucThue}:{c.DonGiaLucDat}")) + "#" + string.Join("|", dichVu.Select(d => $"{d.Id}:{d.PhongId}:{d.SoLuong}:{d.DonGiaLucBan}"));
            return bang;
        }
        public void KiemTraThanhToan(BangTinh? bang, int? nhanVienId)
        {
            if (bang == null) throw new Exception("Hãy tính tiền trước.");
            if (bang.Tong < 0) throw new Exception("Cọc dư; cần xử lý hoàn cọc trước.");
            if (!nhanVienId.HasValue) throw new Exception("Cần đăng nhập để thanh toán.");
            var bayGio = DateTime.Now;
            if (bayGio < bang.NgayTra || bayGio - bang.NgayTra > TimeSpan.FromMinutes(5) || bayGio.Date != bang.NgayTra.Date) throw new Exception("Bảng tính đã cũ, hãy tính lại.");
        }
        public string ThanhToan(BangTinh? bangTinh, int? nhanVienId, string phuongThuc)
        {
            KiemTraThanhToan(bangTinh, nhanVienId);
            var bang = bangTinh!;
            if (string.IsNullOrWhiteSpace(phuongThuc)) throw new Exception("Chọn phương thức thanh toán.");
            using var dal = new HoaDonDAL();
            dal.BatDauGiaoDich();
            if (!dal.NhanVienTonTai(nhanVienId!.Value)) throw new Exception("Nhân viên không còn tồn tại.");
            var bangMoi = LapBangTinh(dal, bang.PhieuId, bang.KMId, bang.PhuThu, bang.NgayTra);
            if (bangMoi.DauVet != bang.DauVet || bangMoi.Phong != bang.Phong || bangMoi.DichVu != bang.DichVu || bangMoi.Giam != bang.Giam || bangMoi.Coc != bang.Coc || bangMoi.Tong != bang.Tong) throw new Exception("Dữ liệu đã thay đổi, hãy tính lại.");
            var phieu = dal.TimPhieu(bang.PhieuId) ?? throw new Exception("Phiếu không tồn tại.");
            foreach (var chiTiet in dal.LayChiTietPhong(bang.PhieuId))
            {
                var phong = dal.TimPhong(chiTiet.PhongId) ?? throw new Exception("Phòng không tồn tại.");
                chiTiet.NgayTraThucTe = bang.NgayTra;
                chiTiet.TrangThai = "Đã trả";
                phong.TrangThai = "Trống";
            }
            phieu.TrangThai = "Đã hoàn thành";
            var hoaDon = new HoaDon();
            hoaDon.MaHD = "HD" + Guid.NewGuid().ToString("N").Substring(0, 10);
            hoaDon.PhieuDatPhongId = bang.PhieuId;
            hoaDon.NhanVienId = nhanVienId!.Value;
            hoaDon.KhuyenMaiId = bang.KMId;
            hoaDon.NgayLap = DateTime.Now;
            hoaDon.TienPhong = bang.Phong;
            hoaDon.TienDichVu = bang.DichVu;
            hoaDon.PhuThu = bang.PhuThu;
            hoaDon.GiamGia = bang.Giam;
            hoaDon.TienCocTru = bang.Coc;
            hoaDon.TongThanhToan = bang.Tong;
            hoaDon.PhuongThucTT = phuongThuc;
            dal.ThemHoaDon(hoaDon);
            dal.Luu();
            dal.HoanTatGiaoDich();
            return hoaDon.MaHD;
        }
    }
}