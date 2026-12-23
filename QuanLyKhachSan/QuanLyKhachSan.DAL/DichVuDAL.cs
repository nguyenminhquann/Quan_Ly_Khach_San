using QuanLyKhachSan.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace QuanLyKhachSan.DAL
{
    public class DichVuDAL
    {
        public List<DichVu> LayTatCa()
        {
            using var db = new QuanLyKhachSanDbContext();

            return db.DichVus
                .OrderBy(dv => dv.MaDV)
                .ToList();
        }

        public List<DichVu> TimKiem(string tuKhoa)
        {
            using var db = new QuanLyKhachSanDbContext();

            return db.DichVus
                .Where(dv =>
                    dv.MaDV.Contains(tuKhoa) ||
                    dv.TenDV.Contains(tuKhoa) ||
                    dv.LoaiDV.Contains(tuKhoa))
                .OrderBy(dv => dv.MaDV)
                .ToList();
        }

        public bool KiemTraTrungMa(string maDV, int idBoQua = 0)
        {
            using var db = new QuanLyKhachSanDbContext();

            return db.DichVus
                .Any(dv => dv.MaDV == maDV && dv.Id != idBoQua);
        }

        public int DemSoLanSuDung(int dichVuId)
        {
            using var db = new QuanLyKhachSanDbContext();

            int soLanGoiDichVu = db.ChiTietDichVus
                .Count(ct => ct.DichVuId == dichVuId);

            int soLanNhapKho = db.ChiTietPhieuNhaps
                .Count(ct => ct.DichVuId == dichVuId);

            return soLanGoiDichVu + soLanNhapKho;
        }
        public DichVu? LayTheoId(int id)
        {
            using var db = new QuanLyKhachSanDbContext();

            return db.DichVus.Find(id);
        }

        public void CapNhatSoLuongTon(int id, int soLuongTonMoi)
        {
            using var db = new QuanLyKhachSanDbContext();

            var hienTai = db.DichVus.Find(id);
            if (hienTai != null)
            {
                hienTai.SoLuongTon = soLuongTonMoi;
                db.SaveChanges();
            }
        }

        public void Them(DichVu dv)
        {
            using var db = new QuanLyKhachSanDbContext();

            db.DichVus.Add(dv);
            db.SaveChanges();
        }

        public void CapNhat(DichVu dv)
        {
            using var db = new QuanLyKhachSanDbContext();

            var hienTai = db.DichVus.Find(dv.Id);
            if (hienTai != null)
            {
                hienTai.MaDV = dv.MaDV;
                hienTai.TenDV = dv.TenDV;
                hienTai.LoaiDV = dv.LoaiDV;
                hienTai.DonViTinh = dv.DonViTinh;
                hienTai.DonGia = dv.DonGia;
                hienTai.LaHangHoa = dv.LaHangHoa;

                db.SaveChanges();
            }
        }

        public void Xoa(int id)
        {
            using var db = new QuanLyKhachSanDbContext();

            var hienTai = db.DichVus.Find(id);
            if (hienTai != null)
            {
                db.DichVus.Remove(hienTai);
                db.SaveChanges();
            }
        }
        public List<ChiTietDatPhong> LayPhongDangO()
        {
            using var db = new QuanLyKhachSanDbContext();

            return db.ChiTietDatPhongs
                .Include(ct => ct.Phong)
                .Include(ct => ct.PhieuDatPhong)
                .Where(ct => ct.NgayNhanThucTe != null
                          && ct.NgayTraThucTe == null)
                .OrderBy(ct => ct.Phong!.SoPhong)
                .ToList();
        }
        public ChiTietDatPhong? LayChiTietPhongDangO(int id)
        {
            using var db = new QuanLyKhachSanDbContext();

            return db.ChiTietDatPhongs
                .FirstOrDefault(ct =>
                    ct.Id == id
                    && ct.NgayNhanThucTe != null
                    && ct.NgayTraThucTe == null);
        }

        public void ThemChiTietDichVu(ChiTietDichVu chiTiet)
        {
            using var db = new QuanLyKhachSanDbContext();

            db.ChiTietDichVus.Add(chiTiet);
            db.SaveChanges();
        }
    }


}