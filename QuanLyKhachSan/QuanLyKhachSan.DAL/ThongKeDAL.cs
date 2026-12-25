using Microsoft.EntityFrameworkCore;
using QuanLyKhachSan.DAL.Models;
namespace QuanLyKhachSan.DAL;

public class ThongKeDAL
{
    public List<HoaDon> LayHoaDon(DateTime tuNgay, DateTime denNgay)
    {
        using var db = new QuanLyKhachSanDbContext();
        return db.HoaDons.AsNoTracking().Where(h => h.TrangThai == "Đã thanh toán" && h.NgayLap >= tuNgay && h.NgayLap < denNgay).OrderBy(h => h.NgayLap).ToList();
    }
}