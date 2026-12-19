using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace QuanLyKhachSan.DAL.Models
{
    public class NhaCungCap
    {
        [Browsable(false)]
        public int Id { get; set; }

        [Required, MaxLength(20)]
        [DisplayName("Mã NCC")]
        public string MaNCC { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        [DisplayName("Tên nhà cung cấp")]
        public string TenNCC { get; set; } = string.Empty;

        [MaxLength(15)]
        [DisplayName("Số điện thoại")]
        public string? SoDienThoai { get; set; }

        [MaxLength(255)]
        [DisplayName("Địa chỉ")]
        public string? DiaChi { get; set; }

        public override string ToString() => TenNCC;
    }
}