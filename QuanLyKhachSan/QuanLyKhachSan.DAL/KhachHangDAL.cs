using QuanLyKhachSan.DAL.Models;

namespace QuanLyKhachSan.DAL
{
    public class KhachHangDAL
    {
        public List<KhachHang> LayTatCa()
        {
            using var db = new QuanLyKhachSanDbContext();
            return db.KhachHangs.OrderBy(kh => kh.MaKH).ToList();
        }

        public KhachHang? LayTheoId(int id)
        {
            using var db = new QuanLyKhachSanDbContext();
            return db.KhachHangs.Find(id);
        }

        public bool KiemTraTrungMa(string maKH, int? idLoaiTru = null)
        {
            using var db = new QuanLyKhachSanDbContext();
            return db.KhachHangs.Any(kh => kh.MaKH == maKH && (idLoaiTru == null || kh.Id != idLoaiTru.Value));
        }

        public bool KiemTraTrungCCCD(string cccd, int? idLoaiTru = null)
        {
            using var db = new QuanLyKhachSanDbContext();
            return db.KhachHangs.Any(kh => kh.CCCD == cccd && (idLoaiTru == null || kh.Id != idLoaiTru.Value));
        }

        public List<KhachHang> TimKiem(string tuKhoa)
        {
            using var db = new QuanLyKhachSanDbContext();
            string kw = tuKhoa.Trim().ToLower();
            return db.KhachHangs
                .Where(kh => (kh.HoTen != null && kh.HoTen.ToLower().Contains(kw))
                          || (kh.CCCD != null && kh.CCCD.ToLower().Contains(kw))
                          || (kh.SoDienThoai != null && kh.SoDienThoai.ToLower().Contains(kw))
                          || (kh.MaKH != null && kh.MaKH.ToLower().Contains(kw)))
                .OrderBy(kh => kh.MaKH)
                .ToList();
        }

        public void Them(KhachHang kh)
        {
            using var db = new QuanLyKhachSanDbContext();
            db.KhachHangs.Add(kh);
            db.SaveChanges();
        }

        public void CapNhat(KhachHang kh)
        {
            using var db = new QuanLyKhachSanDbContext();
            var khTrongDb = db.KhachHangs.Find(kh.Id);
            if (khTrongDb == null) return;

            khTrongDb.HoTen = kh.HoTen;
            khTrongDb.CCCD = kh.CCCD;
            khTrongDb.SoDienThoai = kh.SoDienThoai;
            khTrongDb.Email = kh.Email;
            khTrongDb.DiaChi = kh.DiaChi;

            db.SaveChanges();
        }

        public void Xoa(int id)
        {
            using var db = new QuanLyKhachSanDbContext();
            var khTrongDb = db.KhachHangs.Find(id);
            if (khTrongDb == null) return;

            db.KhachHangs.Remove(khTrongDb);
            db.SaveChanges();
        }

        public int DemPhieuDatPhong(int khachHangId)
        {
            using var db = new QuanLyKhachSanDbContext();
            return db.PhieuDatPhongs.Count(p => p.KhachHangId == khachHangId);
        }
    }
}