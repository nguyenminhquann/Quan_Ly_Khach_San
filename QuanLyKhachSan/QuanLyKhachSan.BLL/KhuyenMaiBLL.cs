using System;
using System.Collections.Generic;
using System.Linq;
using QuanLyKhachSan.DAL;
using QuanLyKhachSan.DAL.Models;
namespace QuanLyKhachSan.BLL
{
    public class KhuyenMaiThongTin
    {
        public int Id { get; set; }
        public string MaKM { get; set; } = "";
        public string TenKM { get; set; } = "";
        public decimal PhanTramGiam { get; set; }
        public DateTime NgayBatDau { get; set; }
        public DateTime NgayKetThuc { get; set; }
        public bool TrangThai { get; set; }
    }
    public class KhuyenMaiBLL
    {
        public bool CoQuyenSua(string? chucVu) => chucVu == "Quản lý";        
        public List<KhuyenMaiThongTin> LayTatCa()
        {
            using var dal = new KhuyenMaiDAL();
            return dal.LayTatCa().Select(k => new KhuyenMaiThongTin { Id = k.Id, MaKM = k.MaKM, TenKM = k.TenKM, PhanTramGiam = k.PhanTramGiam, NgayBatDau = k.NgayBatDau, NgayKetThuc = k.NgayKetThuc, TrangThai = k.TrangThai }).ToList();
        }
        public List<KhuyenMaiThongTin> LayDangApDung(DateTime ngay) => LayTatCa().Where(k => k.TrangThai && k.NgayBatDau.Date <= ngay.Date && k.NgayKetThuc.Date >= ngay.Date).ToList();
        public void Luu(int? id, string ma, string ten, decimal phanTram, DateTime batDau, DateTime ketThuc, bool trangThai, string? chucVu)
        {
            if (chucVu != "Quản lý") throw new Exception("Chỉ Quản lý được thêm, sửa hoặc ngừng áp dụng khuyến mãi.");
            ma = ma.Trim();
            ten = ten.Trim();
            if (ma.Length == 0 || ten.Length == 0 || batDau.Date > ketThuc.Date || phanTram < 0 || phanTram > 100) throw new Exception("Nhập mã, tên, tỷ lệ và thời gian hợp lệ.");
            using var dal = new KhuyenMaiDAL();
            if (dal.TrungMa(ma, id)) throw new Exception("Mã khuyến mãi đã tồn tại.");
            var khuyenMai = id.HasValue ? dal.Tim(id.Value) ?? throw new Exception("Khuyến mãi không còn tồn tại.") : new KhuyenMai();
            if (!id.HasValue) dal.Them(khuyenMai);
            khuyenMai.MaKM = ma;
            khuyenMai.TenKM = ten;
            khuyenMai.PhanTramGiam = phanTram;
            khuyenMai.NgayBatDau = batDau.Date;
            khuyenMai.NgayKetThuc = ketThuc.Date;
            khuyenMai.TrangThai = trangThai;
            dal.Luu();
        }
    }
}