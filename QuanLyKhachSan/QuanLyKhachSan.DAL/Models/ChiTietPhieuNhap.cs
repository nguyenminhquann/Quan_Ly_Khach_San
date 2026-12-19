using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyKhachSan.DAL.Models
{
    public class ChiTietPhieuNhap
    {
        [Browsable(false)]
        public int Id { get; set; }

        [Browsable(false)]
        public int PhieuNhapId { get; set; }

        [Browsable(false)]
        public PhieuNhap? PhieuNhap { get; set; }

        [Browsable(false)]
        public int DichVuId { get; set; }

        [Browsable(false)]
        public DichVu? DichVu { get; set; }

        [DisplayName("Số lượng")]
        public int SoLuong { get; set; }

        [Column(TypeName = "decimal(18,0)")]
        [DisplayName("Đơn giá nhập")]
        public decimal DonGiaNhap { get; set; }
    }
}