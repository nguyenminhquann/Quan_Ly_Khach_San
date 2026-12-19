using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace QuanLyKhachSan.DAL.Models
{
    public class KhachHang
    {
        [Browsable(false)]
        public int Id { get; set; }

        [Required, MaxLength(20)]
        [DisplayName("Mã KH")]
        public string MaKH { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        [DisplayName("Họ tên")]
        public string HoTen { get; set; } = string.Empty;

        [Required, MaxLength(20)]
        [DisplayName("CCCD")]
        public string CCCD { get; set; } = string.Empty;

        [MaxLength(15)]
        [DisplayName("Số điện thoại")]
        public string? SoDienThoai { get; set; }

        [MaxLength(100)]
        [DisplayName("Email")]
        public string? Email { get; set; }

        [MaxLength(255)]
        [DisplayName("Địa chỉ")]
        public string? DiaChi { get; set; }

        public override string ToString() => HoTen;
    }
}