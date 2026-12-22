using QuanLyKhachSan.DAL.Models;

namespace QuanLyKhachSan.DAL
{
    public class PhieuNhapDAL
    {
        public bool KiemTraTrungMa(string maPN)
        {
            using var db = new QuanLyKhachSanDbContext();

            return db.PhieuNhaps.Any(pn => pn.MaPN == maPN);
        }

        public void Them(PhieuNhap pn)
        {
            using var db = new QuanLyKhachSanDbContext();

            db.PhieuNhaps.Add(pn);
            db.SaveChanges();
        }
    }
}