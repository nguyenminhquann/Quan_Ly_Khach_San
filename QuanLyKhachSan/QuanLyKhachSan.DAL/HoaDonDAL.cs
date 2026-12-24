using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using QuanLyKhachSan.DAL.Models;
namespace QuanLyKhachSan.DAL
{
    public class HoaDonDAL : IDisposable
    {
        private readonly QuanLyKhachSanDbContext db = new QuanLyKhachSanDbContext();
        private IDbContextTransaction? giaoDich;
        public List<PhieuDatPhong> LayPhieuChoThanhToan() => db.PhieuDatPhongs.AsNoTracking().Where(p => !db.HoaDons.Any(h => h.PhieuDatPhongId == p.Id) && db.ChiTietDatPhongs.Any(c => c.PhieuDatPhongId == p.Id && c.NgayNhanThucTe != null && c.NgayTraThucTe == null)).OrderBy(p => p.MaPhieu).ToList();
        public PhieuDatPhong? TimPhieu(int id) => db.PhieuDatPhongs.Find(id);
        public bool DaCoHoaDon(int id) => db.HoaDons.Any(h => h.PhieuDatPhongId == id);
        public List<ChiTietDatPhong> LayChiTietPhong(int id) => db.ChiTietDatPhongs.Where(c => c.PhieuDatPhongId == id).OrderBy(c => c.Id).ToList();
        public bool PhongDangThueBoiPhieuKhac(int phongId, int phieuId) => db.ChiTietDatPhongs.Any(c => c.PhongId == phongId && c.PhieuDatPhongId != phieuId && c.NgayNhanThucTe != null && c.NgayTraThucTe == null);
        public List<ChiTietDichVu> LayDichVu(int id) => db.ChiTietDichVus.Where(d => d.PhieuDatPhongId == id).OrderBy(d => d.Id).ToList();
        public KhuyenMai? TimKhuyenMai(int id) => db.KhuyenMais.Find(id);
        public Phong? TimPhong(int id) => db.Phongs.Find(id);
        public bool NhanVienTonTai(int id) => db.NhanViens.Any(n => n.Id == id);
        public void BatDauGiaoDich() => giaoDich = db.Database.BeginTransaction(IsolationLevel.Serializable);
        public void ThemHoaDon(HoaDon hoaDon) => db.HoaDons.Add(hoaDon);
        public void Luu() => db.SaveChanges();
        public void HoanTatGiaoDich() => giaoDich!.Commit();
        public void Dispose() { giaoDich?.Dispose(); db.Dispose(); }
    }
}