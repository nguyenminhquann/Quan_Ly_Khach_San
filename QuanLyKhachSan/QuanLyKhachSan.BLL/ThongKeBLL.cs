using QuanLyKhachSan.DAL;
namespace QuanLyKhachSan.BLL;

public class HoaDonThongKe
{
    public string MaHD { get; set; } = "";
    public int PhieuDatPhongId { get; set; }
    public DateTime NgayLap { get; set; }
    public decimal TienPhong { get; set; }
    public decimal TienDichVu { get; set; }
    public decimal PhuThu { get; set; }
    public decimal GiamGia { get; set; }
    public decimal TienCocTru { get; set; }
    public decimal TongThanhToan { get; set; }
    public string PhuongThucTT { get; set; } = "";
    public decimal DoanhThu => TienPhong + TienDichVu + PhuThu - GiamGia;
}

public class DongThongKe
{
    public DateTime Ky { get; set; }
    public int SoHoaDon { get; set; }
    public decimal DoanhThu { get; set; }
}
public class ThongKeBLL
{
    public List<HoaDonThongKe> LayHoaDon(DateTime tuNgay, DateTime denNgay)
    {
        if (tuNgay.Date > denNgay.Date)
            throw new Exception("Từ ngày phải trước đến ngày.");
        var dal = new ThongKeDAL();
        var danhSach = dal.LayHoaDon(tuNgay.Date, denNgay.Date.AddDays(1));
        return danhSach.Select(h => new HoaDonThongKe
        {
            MaHD = h.MaHD,
            PhieuDatPhongId = h.PhieuDatPhongId,
            NgayLap = h.NgayLap,
            TienPhong = h.TienPhong,
            TienDichVu = h.TienDichVu,
            PhuThu = h.PhuThu,
            GiamGia = h.GiamGia,
            TienCocTru = h.TienCocTru,
            TongThanhToan = h.TongThanhToan,
            PhuongThucTT = h.PhuongThucTT
        }).ToList();
    }
    public List<DongThongKe> TongHop(List<HoaDonThongKe> danhSach, bool theoThang)
    {
        var cacNhom = danhSach.GroupBy(h => theoThang
            ? new DateTime(h.NgayLap.Year, h.NgayLap.Month, 1)
            : h.NgayLap.Date);

        var ketQua = new List<DongThongKe>();
        foreach (var nhom in cacNhom.OrderBy(g => g.Key))
        {
            ketQua.Add(new DongThongKe
            {
                Ky = nhom.Key,
                SoHoaDon = nhom.Count(),
                DoanhThu = nhom.Sum(h => h.DoanhThu)
            });
        }
        return ketQua;
    }

    public decimal TinhTongDoanhThu(List<DongThongKe> danhSach)
    {
        return danhSach.Sum(x => x.DoanhThu);
    }

    public int TinhTongSoHoaDon(List<DongThongKe> danhSach)
    {
        return danhSach.Sum(x => x.SoHoaDon);
    }
}