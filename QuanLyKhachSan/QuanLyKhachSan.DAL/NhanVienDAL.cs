using QuanLyKhachSan.DAL.Models;

namespace QuanLyKhachSan.DAL
{
    public class NhanVienDAL
    {
        public NhanVien? DangNhap(string tenDangNhap, string matKhau)
        {
            using var db = new QuanLyKhachSanDbContext();
            return db.NhanViens.FirstOrDefault(nv =>
                nv.TenDangNhap == tenDangNhap &&
                nv.MatKhau == matKhau &&
                nv.TrangThai);
        }

        public List<NhanVien> LayTatCa()
        {
            using var db = new QuanLyKhachSanDbContext();
            return db.NhanViens.OrderBy(nv => nv.MaNV).ToList();
        }

        public List<NhanVien> TimKiem(string tuKhoa)
        {
            using var db = new QuanLyKhachSanDbContext();
            return db.NhanViens
                .Where(nv =>
                    nv.MaNV.Contains(tuKhoa) ||
                    nv.HoTen.Contains(tuKhoa) ||
                    nv.TenDangNhap.Contains(tuKhoa) ||
                    nv.ChucVu.Contains(tuKhoa) ||
                    (nv.SoDienThoai != null && nv.SoDienThoai.Contains(tuKhoa)))
                .OrderBy(nv => nv.MaNV)
                .ToList();
        }

        public bool KiemTraTrungMaNV(string maNV, int idBoQua = 0)
        {
            using var db = new QuanLyKhachSanDbContext();
            return db.NhanViens.Any(nv => nv.MaNV == maNV && nv.Id != idBoQua);
        }

        public bool KiemTraTrungTenDangNhap(string tenDangNhap, int idBoQua = 0)
        {
            using var db = new QuanLyKhachSanDbContext();
            return db.NhanViens.Any(nv => nv.TenDangNhap == tenDangNhap && nv.Id != idBoQua);
        }

        public bool CoDuLieuLienQuan(int nhanVienId)
        {
            using var db = new QuanLyKhachSanDbContext();
            return db.PhieuDatPhongs.Any(p => p.NhanVienId == nhanVienId)
                || db.PhieuNhaps.Any(p => p.NhanVienId == nhanVienId)
                || db.HoaDons.Any(h => h.NhanVienId == nhanVienId);
        }

        public void Them(NhanVien nv)
        {
            using var db = new QuanLyKhachSanDbContext();
            db.NhanViens.Add(nv);
            db.SaveChanges();
        }

        public void CapNhat(NhanVien nv)
        {
            using var db = new QuanLyKhachSanDbContext();
            var existing = db.NhanViens.Find(nv.Id);
            if (existing != null)
            {
                existing.MaNV = nv.MaNV;
                existing.HoTen = nv.HoTen;
                existing.SoDienThoai = nv.SoDienThoai;
                existing.ChucVu = nv.ChucVu;
                existing.TenDangNhap = nv.TenDangNhap;
                existing.TrangThai = nv.TrangThai;

                // Chỉ đổi mật khẩu nếu người dùng có nhập mật khẩu mới
                if (!string.IsNullOrWhiteSpace(nv.MatKhau))
                    existing.MatKhau = nv.MatKhau;

                db.SaveChanges();
            }
        }

        public void Xoa(int id)
        {
            using var db = new QuanLyKhachSanDbContext();
            var existing = db.NhanViens.Find(id);
            if (existing != null)
            {
                db.NhanViens.Remove(existing);
                db.SaveChanges();
            }
        }
    }
}