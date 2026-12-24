using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using QuanLyKhachSan.DAL.Models;
namespace QuanLyKhachSan.DAL
{
    public class KhuyenMaiDAL : IDisposable
    {
        private readonly QuanLyKhachSanDbContext db = new QuanLyKhachSanDbContext();
        public List<KhuyenMai> LayTatCa() => db.KhuyenMais.AsNoTracking().OrderBy(k => k.MaKM).ToList();
        public bool TrungMa(string ma, int? id) => db.KhuyenMais.Any(k => k.MaKM == ma && k.Id != (id ?? 0));
        public KhuyenMai? Tim(int id) => db.KhuyenMais.Find(id);
        public void Them(KhuyenMai khuyenMai) => db.KhuyenMais.Add(khuyenMai);
        public void Luu() => db.SaveChanges();
        public void Dispose() => db.Dispose();
    }
}