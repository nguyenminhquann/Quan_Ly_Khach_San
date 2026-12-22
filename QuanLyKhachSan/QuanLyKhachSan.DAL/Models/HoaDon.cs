
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyKhachSan.DAL.Models
{
    public class HoaDon
    {
        [Browsable(false)]
        public int Id { get; set; }

        [Required, MaxLength(20)]
        [DisplayName("Mã hóa đơn")]
        public string MaHD { get; set; } = string.Empty;

        [Browsable(false)]
        public int PhieuDatPhongId { get; set; }

        [Browsable(false)]
        public PhieuDatPhong? PhieuDatPhong { get; set; }

        [Browsable(false)]
        public int NhanVienId { get; set; }

        [Browsable(false)]
        public NhanVien? NhanVien { get; set; }

        [Browsable(false)]
        public int? KhuyenMaiId { get; set; }

        [Browsable(false)]
        public KhuyenMai? KhuyenMai { get; set; }

        [DisplayName("Ngày lập")]
        public DateTime NgayLap { get; set; } = DateTime.Now;

        [Column(TypeName = "decimal(18,0)")]
        [DisplayName("Tiền phòng")]
        public decimal TienPhong { get; set; }

        [Column(TypeName = "decimal(18,0)")]
        [DisplayName("Tiền dịch vụ")]
        public decimal TienDichVu { get; set; }

        [Column(TypeName = "decimal(18,0)")]
        [DisplayName("Phụ thu")]
        public decimal PhuThu { get; set; }

        [Column(TypeName = "decimal(18,0)")]
        [DisplayName("Giảm giá")]
        public decimal GiamGia { get; set; }

        [Column(TypeName = "decimal(18,0)")]
        [DisplayName("Tiền cọc đã trừ")]
        public decimal TienCocTru { get; set; }

        [Column(TypeName = "decimal(18,0)")]
        [DisplayName("Tổng thanh toán")]
        public decimal TongThanhToan { get; set; }

        [Required, MaxLength(50)]
        [DisplayName("Phương thức TT")]
        public string PhuongThucTT { get; set; } = "Tiền mặt";

        [Required, MaxLength(30)]
        [DisplayName("Trạng thái")]
        public string TrangThai { get; set; } = "Đã thanh toán";
    }
}