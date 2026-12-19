using Microsoft.EntityFrameworkCore;
using QuanLyKhachSan.DAL.Models;

namespace QuanLyKhachSan.DAL
{
    public class LoaiPhongDAL
    {
        public List<LoaiPhong> LayTatCa()
        {
            using var db = new QuanLyKhachSanDbContext();
            return db.LoaiPhongs
                .Include(lp => lp.Phongs)
                .OrderBy(lp => lp.MaLoai)
                .ToList();
        }

        public List<LoaiPhong> TimKiem(string tuKhoa)
        {
            using var db = new QuanLyKhachSanDbContext();
            return db.LoaiPhongs
                .Include(lp => lp.Phongs)
                .Where(lp => lp.MaLoai.Contains(tuKhoa) || lp.TenLoai.Contains(tuKhoa))
                .OrderBy(lp => lp.MaLoai)
                .ToList();
        }

        public bool KiemTraTrungMa(string maLoai, int idBoQua = 0)
        {
            using var db = new QuanLyKhachSanDbContext();
            return db.LoaiPhongs.Any(lp => lp.MaLoai == maLoai && lp.Id != idBoQua);
        }

        public int DemSoPhong(int loaiPhongId)
        {
            using var db = new QuanLyKhachSanDbContext();
            return db.Phongs.Count(p => p.LoaiPhongId == loaiPhongId);
        }

        public void Them(LoaiPhong lp)
        {
            using var db = new QuanLyKhachSanDbContext();
            db.LoaiPhongs.Add(lp);
            db.SaveChanges();
        }

        public void CapNhat(LoaiPhong lp)
        {
            using var db = new QuanLyKhachSanDbContext();
            var existing = db.LoaiPhongs.Find(lp.Id);
            if (existing != null)
            {
                existing.MaLoai = lp.MaLoai;
                existing.TenLoai = lp.TenLoai;
                existing.DonGiaNgay = lp.DonGiaNgay;
                existing.DonGiaGio = lp.DonGiaGio;
                existing.MoTa = lp.MoTa;
                db.SaveChanges();
            }
        }

        public void Xoa(int id)
        {
            using var db = new QuanLyKhachSanDbContext();
            var existing = db.LoaiPhongs.Find(id);
            if (existing != null)
            {
                db.LoaiPhongs.Remove(existing);
                db.SaveChanges();
            }
        }
    }
}