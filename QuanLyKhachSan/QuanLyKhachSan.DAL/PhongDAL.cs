using Microsoft.EntityFrameworkCore;
using QuanLyKhachSan.DAL.Models;

namespace QuanLyKhachSan.DAL
{
    public class PhongDAL
    {
        public List<Phong> LayTatCa()
        {
            using var db = new QuanLyKhachSanDbContext();
            return db.Phongs
                .Include(p => p.LoaiPhong)
                .OrderBy(p => p.Tang)
                .ThenBy(p => p.SoPhong)
                .ToList();
        }

        public List<Phong> TimKiem(string? tuKhoa, int loaiPhongId, string? trangThai)
        {
            using var db = new QuanLyKhachSanDbContext();
            var query = db.Phongs.Include(p => p.LoaiPhong).AsQueryable();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
                query = query.Where(p => p.SoPhong.Contains(tuKhoa));

            if (loaiPhongId > 0)
                query = query.Where(p => p.LoaiPhongId == loaiPhongId);

            if (!string.IsNullOrWhiteSpace(trangThai) && trangThai != "Tất cả")
                query = query.Where(p => p.TrangThai == trangThai);

            return query
                .OrderBy(p => p.Tang)
                .ThenBy(p => p.SoPhong)
                .ToList();
        }

        public bool KiemTraTrungSoPhong(string soPhong, int idBoQua = 0)
        {
            using var db = new QuanLyKhachSanDbContext();
            return db.Phongs.Any(p => p.SoPhong == soPhong && p.Id != idBoQua);
        }

        public bool DangDuocSuDung(int phongId)
        {
            using var db = new QuanLyKhachSanDbContext();
            return db.ChiTietDatPhongs.Any(ct => ct.PhongId == phongId)
                || db.ChiTietDichVus.Any(ct => ct.PhongId == phongId);
        }

        public void Them(Phong phong)
        {
            using var db = new QuanLyKhachSanDbContext();
            db.Phongs.Add(phong);
            db.SaveChanges();
        }

        public void CapNhat(Phong phong)
        {
            using var db = new QuanLyKhachSanDbContext();
            var existing = db.Phongs.Find(phong.Id);
            if (existing != null)
            {
                existing.SoPhong = phong.SoPhong;
                existing.Tang = phong.Tang;
                existing.TrangThai = phong.TrangThai;
                existing.LoaiPhongId = phong.LoaiPhongId;
                db.SaveChanges();
            }
        }

        public void Xoa(int id)
        {
            using var db = new QuanLyKhachSanDbContext();
            var existing = db.Phongs.Find(id);
            if (existing != null)
            {
                db.Phongs.Remove(existing);
                db.SaveChanges();
            }
        }
    }
}