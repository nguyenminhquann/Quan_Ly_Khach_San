using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyKhachSan.DAL.Models
{
    public class ChiTietDatPhong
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

        [DisplayName("Ngày nhận thực tế")]
        public DateTime? NgayNhanThucTe { get; set; }

        [DisplayName("Ngày trả thực tế")]
        public DateTime? NgayTraThucTe { get; set; }

        [Required, MaxLength(20)]
        [DisplayName("Hình thức thuê")]
        public string HinhThucThue { get; set; } = "Theo ngày";

        [Column(TypeName = "decimal(18,0)")]
        [DisplayName("Đơn giá lúc đặt")]
        public decimal DonGiaLucDat { get; set; }

        [DisplayName("Số người")]
        public int SoNguoi { get; set; } = 1;

        [Required, MaxLength(30)]
        [DisplayName("Trạng thái")]
        public string TrangThai { get; set; } = "Đã đặt";
    }
}