using Microsoft.EntityFrameworkCore;
using QuanLyKhachSan.DAL.Models;

namespace QuanLyKhachSan.DAL
{
    public class DatPhongDAL
    {
        public List<PhieuDatPhong> LayDanhSachPhieu()
        {
            using var db = new QuanLyKhachSanDbContext();
            return db.PhieuDatPhongs
                .Include(p => p.KhachHang)
                .Include(p => p.NhanVien)
                .Include(p => p.ChiTietDatPhongs)
                    .ThenInclude(ct => ct.Phong)
                .OrderByDescending(p => p.Id)
                .ToList();
        }

        public List<Phong> LayDanhSachPhong()
        {
            using var db = new QuanLyKhachSanDbContext();
            return db.Phongs.OrderBy(p => p.Id).ToList();
        }

        public List<NhanVien> LayDanhSachNhanVien()
        {
            using var db = new QuanLyKhachSanDbContext();
            return db.NhanViens.OrderBy(nv => nv.Id).ToList();
        }

        public PhieuDatPhong? LayTheoId(int id)
        {
            using var db = new QuanLyKhachSanDbContext();
            return db.PhieuDatPhongs
                .Include(p => p.KhachHang)
                .Include(p => p.ChiTietDatPhongs)
                    .ThenInclude(ct => ct.Phong)
                .FirstOrDefault(p => p.Id == id);
        }

        public bool KiemTraTrungMaPhieu(string maPhieu)
        {
            using var db = new QuanLyKhachSanDbContext();
            return db.PhieuDatPhongs.Any(p => p.MaPhieu == maPhieu);
        }

        public bool KiemTraTrungPhong(int phongId, DateTime ngayNhan, DateTime ngayTra, int? idPhieuLoaiTru = null)
        {
            using var db = new QuanLyKhachSanDbContext();
            return db.ChiTietDatPhongs.Any(ct =>
                ct.PhongId == phongId
                && ct.PhieuDatPhong != null
                && (idPhieuLoaiTru == null || ct.PhieuDatPhongId != idPhieuLoaiTru.Value)
                && (ct.PhieuDatPhong.TrangThai == "Đã đặt" || ct.PhieuDatPhong.TrangThai == "Đang ở")
                && ngayNhan < ct.PhieuDatPhong.NgayTraDuKien
                && ngayTra > ct.PhieuDatPhong.NgayNhanDuKien);
        }

        public void LapPhieuDat(PhieuDatPhong phieu, List<int> danhSachPhongId)
        {
            using var db = new QuanLyKhachSanDbContext();
            using var transaction = db.Database.BeginTransaction();
            try
            {
                db.PhieuDatPhongs.Add(phieu);
                db.SaveChanges();

                foreach (int phongId in danhSachPhongId)
                {
                    var phong = db.Phongs
                        .Include(p => p.LoaiPhong)
                        .FirstOrDefault(p => p.Id == phongId);

                    if (phong == null) continue;

                    db.ChiTietDatPhongs.Add(new ChiTietDatPhong
                    {
                        PhieuDatPhongId = phieu.Id,
                        PhongId = phongId,
                        DonGiaLucDat = phong.LoaiPhong?.DonGiaNgay ?? 0,
                        HinhThucThue = "Theo ngày",
                        TrangThai = "Đã đặt"
                    });

                    phong.TrangThai = "Đã đặt";
                }

                db.SaveChanges();
                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public void CapNhatTrangThai(int phieuId, string trangThaiPhieu, string trangThaiPhong)
        {
            using var db = new QuanLyKhachSanDbContext();
            var phieu = db.PhieuDatPhongs
                .Include(p => p.ChiTietDatPhongs)
                .FirstOrDefault(p => p.Id == phieuId);

            if (phieu == null)
                throw new Exception("Không tìm thấy phiếu đặt phòng trong cơ sở dữ liệu.");

            phieu.TrangThai = trangThaiPhieu;

            foreach (var ct in phieu.ChiTietDatPhongs)
            {
                if (trangThaiPhieu == "Đang ở")
                {
                    ct.NgayNhanThucTe = DateTime.Now;
                }

                ct.TrangThai = trangThaiPhieu;

                var phong = db.Phongs.Find(ct.PhongId);
                if (phong != null)
                    phong.TrangThai = trangThaiPhong;
            }

            db.SaveChanges();
        }
    }
}