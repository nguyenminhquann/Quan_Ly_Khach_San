using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace QuanLyKhachSan.DAL.Models
{
    public class Phong
    {
        [Browsable(false)]
        public int Id { get; set; }

        [Required, MaxLength(20)]
        [DisplayName("Số phòng")]
        public string SoPhong { get; set; } = string.Empty;

        [DisplayName("Tầng")]
        public int Tang { get; set; }

        [Required, MaxLength(30)]
        [DisplayName("Trạng thái")]
        public string TrangThai { get; set; } = "Trống";

        [Browsable(false)]
        public int LoaiPhongId { get; set; }

        [Browsable(false)]
        public LoaiPhong? LoaiPhong { get; set; }

        public override string ToString() => SoPhong;
    }
}