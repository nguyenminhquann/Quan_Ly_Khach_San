using QuanLyKhachSan.DAL.Models;

namespace QuanLyKhachSan.DAL
{
    public class NhaCungCapDAL
    {
        public List<NhaCungCap> LayTatCa()
        {
            using var db = new QuanLyKhachSanDbContext();

            return db.NhaCungCaps
                .OrderBy(ncc => ncc.MaNCC)
                .ToList();
        }

        public List<NhaCungCap> TimKiem(string tuKhoa)
        {
            using var db = new QuanLyKhachSanDbContext();

            return db.NhaCungCaps
                .Where(ncc =>
                    ncc.MaNCC.Contains(tuKhoa) ||
                    ncc.TenNCC.Contains(tuKhoa) ||
                    (ncc.SoDienThoai != null &&
                     ncc.SoDienThoai.Contains(tuKhoa)))
                .OrderBy(ncc => ncc.MaNCC)
                .ToList();
        }

        public bool KiemTraTrungMa(string maNCC, int idBoQua = 0)
        {
            using var db = new QuanLyKhachSanDbContext();

            return db.NhaCungCaps
                .Any(ncc => ncc.MaNCC == maNCC && ncc.Id != idBoQua);
        }
        public int DemSoPhieuNhap(int nhaCungCapId)
        {
            using var db = new QuanLyKhachSanDbContext();

            return db.PhieuNhaps
                .Count(pn => pn.NhaCungCapId == nhaCungCapId);
        }

        public void Them(NhaCungCap ncc)
        {
            using var db = new QuanLyKhachSanDbContext();

            db.NhaCungCaps.Add(ncc);
            db.SaveChanges();
        }

        public void CapNhat(NhaCungCap ncc)
        {
            using var db = new QuanLyKhachSanDbContext();

            var hienTai = db.NhaCungCaps.Find(ncc.Id);
            if (hienTai != null)
            {
                hienTai.MaNCC = ncc.MaNCC;
                hienTai.TenNCC = ncc.TenNCC;
                hienTai.SoDienThoai = ncc.SoDienThoai;
                hienTai.DiaChi = ncc.DiaChi;

                db.SaveChanges();
            }
        }

        public void Xoa(int id)
        {
            using var db = new QuanLyKhachSanDbContext();

            var hienTai = db.NhaCungCaps.Find(id);
            if (hienTai != null)
            {
                db.NhaCungCaps.Remove(hienTai);
                db.SaveChanges();
            }
        }
    }
}