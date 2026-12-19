using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyKhachSan.DAL.Models
{
    public class PhieuNhap
    {
        [Browsable(false)]
        public int Id { get; set; }

        [Required, MaxLength(20)]
        [DisplayName("Mã phiếu nhập")]
        public string MaPN { get; set; } = string.Empty;

        [Browsable(false)]
        public int NhaCungCapId { get; set; }

        [Browsable(false)]
        public NhaCungCap? NhaCungCap { get; set; }

        [Browsable(false)]
        public int NhanVienId { get; set; }

        [Browsable(false)]
        public NhanVien? NhanVien { get; set; }

        [DisplayName("Ngày nhập")]
        public DateTime NgayNhap { get; set; } = DateTime.Now;

        [Column(TypeName = "decimal(18,0)")]
        [DisplayName("Tổng tiền")]
        public decimal TongTien { get; set; }

        [MaxLength(255)]
        [DisplayName("Ghi chú")]
        public string? GhiChu { get; set; }

        [Browsable(false)]
        public ICollection<ChiTietPhieuNhap> ChiTietPhieuNhaps { get; set; } = new List<ChiTietPhieuNhap>();
    }
}