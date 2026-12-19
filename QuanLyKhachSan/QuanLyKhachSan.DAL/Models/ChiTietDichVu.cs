using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyKhachSan.DAL.Models
{
    public class ChiTietDichVu
    {
        [Browsable(false)]
        public int Id { get; set; }

        [Browsable(false)]
        public int PhieuDatPhongId { get; set; }

        [Browsable(false)]
        public PhieuDatPhong? PhieuDatPhong { get; set; }

        [Browsable(false)]
        public int PhongId { get; set; }

        [Browsable(false)]
        public Phong? Phong { get; set; }

        [Browsable(false)]
        public int DichVuId { get; set; }

        [Browsable(false)]
        public DichVu? DichVu { get; set; }

        [DisplayName("Số lượng")]
        public int SoLuong { get; set; } = 1;

        [Column(TypeName = "decimal(18,0)")]
        [DisplayName("Đơn giá lúc bán")]
        public decimal DonGiaLucBan { get; set; }

        [DisplayName("Ngày sử dụng")]
        public DateTime NgaySuDung { get; set; } = DateTime.Now;
    }
}