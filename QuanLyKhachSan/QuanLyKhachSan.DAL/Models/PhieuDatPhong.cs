using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyKhachSan.DAL.Models
{
    public class PhieuDatPhong
    {
        [Browsable(false)]
        public int Id { get; set; }

        [Required, MaxLength(20)]
        [DisplayName("Mã phiếu")]
        public string MaPhieu { get; set; } = string.Empty;

        [Browsable(false)]
        public int KhachHangId { get; set; }

        [Browsable(false)]
        public KhachHang? KhachHang { get; set; }

        [Browsable(false)]
        public int NhanVienId { get; set; }

        [Browsable(false)]
        public NhanVien? NhanVien { get; set; }

        [DisplayName("Ngày đặt")]
        public DateTime NgayDat { get; set; } = DateTime.Now;

        [DisplayName("Ngày nhận dự kiến")]
        public DateTime NgayNhanDuKien { get; set; }

        [DisplayName("Ngày trả dự kiến")]
        public DateTime NgayTraDuKien { get; set; }

        [Column(TypeName = "decimal(18,0)")]
        [DisplayName("Tiền cọc")]
        public decimal TienCoc { get; set; }

        [Required, MaxLength(30)]
        [DisplayName("Trạng thái")]
        public string TrangThai { get; set; } = "Đã đặt";

        [MaxLength(255)]
        [DisplayName("Ghi chú")]
        public string? GhiChu { get; set; }

        [Browsable(false)]
        public ICollection<ChiTietDatPhong> ChiTietDatPhongs { get; set; } = new List<ChiTietDatPhong>();
    }
}