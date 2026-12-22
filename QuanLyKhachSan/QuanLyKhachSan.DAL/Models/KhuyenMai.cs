
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyKhachSan.DAL.Models
{
    public class KhuyenMai
    {
        [Browsable(false)]
        public int Id { get; set; }

        [Required, MaxLength(20)]
        [DisplayName("Mã KM")]
        public string MaKM { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        [DisplayName("Tên khuyến mãi")]
        public string TenKM { get; set; } = string.Empty;

        [Column(TypeName = "decimal(5,2)")]
        [DisplayName("Giảm (%)")]
        public decimal PhanTramGiam { get; set; }

        [DisplayName("Ngày bắt đầu")]
        public DateTime NgayBatDau { get; set; }

        [DisplayName("Ngày kết thúc")]
        public DateTime NgayKetThuc { get; set; }

        [DisplayName("Đang áp dụng")]
        public bool TrangThai { get; set; } = true;

        public override string ToString() => $"{TenKM} (-{PhanTramGiam:0}%)";
    }
}