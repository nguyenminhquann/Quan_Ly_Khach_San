using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyKhachSan.DAL.Models
{
    public class LoaiPhong
    {
        [Browsable(false)]
        public int Id { get; set; }

        [Required, MaxLength(20)]
        [DisplayName("Mã loại")]
        public string MaLoai { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        [DisplayName("Tên loại phòng")]
        public string TenLoai { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,0)")]
        [DisplayName("Đơn giá ngày")]
        public decimal DonGiaNgay { get; set; }

        [Column(TypeName = "decimal(18,0)")]
        [DisplayName("Đơn giá giờ")]
        public decimal DonGiaGio { get; set; }

        [MaxLength(255)]
        [DisplayName("Mô tả")]
        public string? MoTa { get; set; }

        [Browsable(false)]
        public ICollection<Phong> Phongs { get; set; } = new List<Phong>();

        public override string ToString() => TenLoai;
    }
}