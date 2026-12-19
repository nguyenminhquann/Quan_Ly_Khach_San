using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace QuanLyKhachSan.DAL.Models
{
    public class NhanVien
    {
        [Browsable(false)]
        public int Id { get; set; }

        [Required, MaxLength(20)]
        [DisplayName("Mã NV")]
        public string MaNV { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        [DisplayName("Họ tên")]
        public string HoTen { get; set; } = string.Empty;

        [MaxLength(15)]
        [DisplayName("Số điện thoại")]
        public string? SoDienThoai { get; set; }

        [Required, MaxLength(50)]
        [DisplayName("Chức vụ")]
        public string ChucVu { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        [DisplayName("Tên đăng nhập")]
        public string TenDangNhap { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        [Browsable(false)]
        public string MatKhau { get; set; } = string.Empty;

        [DisplayName("Đang làm việc")]
        public bool TrangThai { get; set; } = true;

        public override string ToString() => HoTen;
    }
}