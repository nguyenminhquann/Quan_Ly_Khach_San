using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyKhachSan.DAL.Models
{
    public class DichVu
    {
        [Browsable(false)]
        public int Id { get; set; }

        [Required, MaxLength(20)]
        [DisplayName("Mã DV")]
        public string MaDV { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        [DisplayName("Tên dịch vụ / SP")]
        public string TenDV { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        [DisplayName("Loại")]
        public string LoaiDV { get; set; } = "Dịch vụ";

        [Required, MaxLength(30)]
        [DisplayName("Đơn vị tính")]
        public string DonViTinh { get; set; } = "Lần";

        [Column(TypeName = "decimal(18,0)")]
        [DisplayName("Đơn giá")]
        public decimal DonGia { get; set; }

        [DisplayName("Số lượng tồn")]
        public int SoLuongTon { get; set; } = 0;

        [DisplayName("Quản lý tồn kho")]
        public bool LaHangHoa { get; set; } = false;

        public override string ToString() => TenDV;
    }
}