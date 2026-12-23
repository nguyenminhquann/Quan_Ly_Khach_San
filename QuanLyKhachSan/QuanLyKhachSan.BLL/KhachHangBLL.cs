using QuanLyKhachSan.DAL;
using QuanLyKhachSan.DAL.Models;

namespace QuanLyKhachSan.BLL
{
    public class KhachHangBLL
    {
        private readonly KhachHangDAL khachHangDAL = new KhachHangDAL();

        public List<KhachHang> LayTatCa()
        {
            return khachHangDAL.LayTatCa();
        }

        public KhachHang? LayTheoId(int id)
        {
            return khachHangDAL.LayTheoId(id);
        }

        public List<KhachHang> TimKiem(string? tuKhoa)
        {
            if (string.IsNullOrWhiteSpace(tuKhoa))
            {
                return khachHangDAL.LayTatCa();
            }
            return khachHangDAL.TimKiem(tuKhoa);
        }

        private void ValidateThongTinChung(string hoTen, string cccd, string soDienThoai, string? email)
        {
            if (string.IsNullOrWhiteSpace(hoTen))
            {
                throw new Exception("Vui lòng nhập họ tên khách hàng.");
            }

            if (string.IsNullOrWhiteSpace(cccd))
            {
                throw new Exception("Vui lòng nhập số CCCD.");
            }

            string cccdTrim = cccd.Trim();
            if (!cccdTrim.All(char.IsDigit) || (cccdTrim.Length != 9 && cccdTrim.Length != 12))
            {
                throw new Exception("Số CCCD phải là chữ số và có độ dài 9 hoặc 12 ký tự.");
            }

            if (string.IsNullOrWhiteSpace(soDienThoai))
            {
                throw new Exception("Vui lòng nhập số điện thoại.");
            }

            string sdtTrim = soDienThoai.Trim();
            if (!sdtTrim.All(char.IsDigit) || sdtTrim.Length != 10)
            {
                throw new Exception("Số điện thoại chỉ chứa chữ số và phải đủ 10 số.");
            }

            if (!string.IsNullOrWhiteSpace(email))
            {
                string emailTrim = email.Trim();
                if (!emailTrim.Contains("@") || !emailTrim.Contains("."))
                {
                    throw new Exception("Địa chỉ Email không đúng định dạng.");
                }
            }
        }

        public void Them(string maKH, string hoTen, string cccd, string soDienThoai, string? email, string? diaChi)
        {
            if (string.IsNullOrWhiteSpace(maKH))
            {
                throw new Exception("Vui lòng nhập mã khách hàng.");
            }

            string maTrim = maKH.Trim().ToUpper();
            ValidateThongTinChung(hoTen, cccd, soDienThoai, email);

            if (khachHangDAL.KiemTraTrungMa(maTrim))
            {
                throw new Exception($"Mã khách hàng \"{maTrim}\" đã tồn tại.");
            }

            string cccdTrim = cccd.Trim();
            if (khachHangDAL.KiemTraTrungCCCD(cccdTrim))
            {
                throw new Exception($"Số CCCD \"{cccdTrim}\" đã tồn tại trong hệ thống.");
            }

            KhachHang kh = new KhachHang
            {
                MaKH = maTrim,
                HoTen = hoTen.Trim(),
                CCCD = cccdTrim,
                SoDienThoai = soDienThoai.Trim(),
                Email = email?.Trim() ?? "",
                DiaChi = diaChi?.Trim() ?? ""
            };

            khachHangDAL.Them(kh);
        }

        public void CapNhat(int id, string hoTen, string cccd, string soDienThoai, string? email, string? diaChi)
        {
            if (id <= 0)
            {
                throw new Exception("Vui lòng chọn khách hàng cần cập nhật.");
            }

            ValidateThongTinChung(hoTen, cccd, soDienThoai, email);

            string cccdTrim = cccd.Trim();
            if (khachHangDAL.KiemTraTrungCCCD(cccdTrim, id))
            {
                throw new Exception($"Số CCCD \"{cccdTrim}\" đã thuộc về khách hàng khác.");
            }

            KhachHang kh = new KhachHang
            {
                Id = id,
                HoTen = hoTen.Trim(),
                CCCD = cccdTrim,
                SoDienThoai = soDienThoai.Trim(),
                Email = email?.Trim() ?? "",
                DiaChi = diaChi?.Trim() ?? ""
            };

            khachHangDAL.CapNhat(kh);
        }

        public void Xoa(int id)
        {
            if (id <= 0)
            {
                throw new Exception("Vui lòng chọn khách hàng cần xóa.");
            }

            int soPhieu = khachHangDAL.DemPhieuDatPhong(id);
            if (soPhieu > 0)
            {
                throw new Exception($"Không thể xóa khách hàng này vì đã có {soPhieu} phiếu đặt phòng.");
            }

            khachHangDAL.Xoa(id);
        }
    }
}