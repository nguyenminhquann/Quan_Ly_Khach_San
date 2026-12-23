using QuanLyKhachSan.DAL;
using QuanLyKhachSan.DAL.Models;

namespace QuanLyKhachSan.BLL
{
    public class PhieuNhapBLL
    {
        private readonly PhieuNhapDAL phieuNhapDAL = new PhieuNhapDAL();
        private readonly DichVuBLL dichVuBLL = new DichVuBLL();

        public void Them(PhieuNhap pn)
        {
            pn.MaPN = pn.MaPN?.Trim() ?? "";
            pn.GhiChu = pn.GhiChu?.Trim();

            if (string.IsNullOrWhiteSpace(pn.MaPN))
                throw new Exception("Vui lòng nhập mã phiếu nhập!");

            if (pn.MaPN.Length > 20)
                throw new Exception("Mã phiếu nhập không được quá 20 ký tự!");

            if (pn.NhaCungCapId <= 0)
                throw new Exception("Vui lòng chọn nhà cung cấp!");

            if (pn.NhanVienId <= 0)
                throw new Exception("Không xác định được nhân viên lập phiếu!");

            if (pn.ChiTietPhieuNhaps == null || pn.ChiTietPhieuNhaps.Count == 0)
                throw new Exception("Phiếu nhập phải có ít nhất một mặt hàng!");

            if (phieuNhapDAL.KiemTraTrungMa(pn.MaPN))
                throw new Exception("Mã phiếu nhập đã tồn tại!");

            decimal tongTien = 0;

            foreach (var ct in pn.ChiTietPhieuNhaps)
            {
                if (ct.DichVuId <= 0)
                    throw new Exception("Có mặt hàng chưa hợp lệ!");
                dichVuBLL.KiemTraDuocNhapKho(ct.DichVuId);

                if (ct.SoLuong <= 0)
                    throw new Exception("Số lượng nhập phải lớn hơn 0!");

                if (ct.DonGiaNhap <= 0)
                    throw new Exception("Đơn giá nhập phải lớn hơn 0!");

                tongTien += ct.SoLuong * ct.DonGiaNhap;
            }

            pn.TongTien = tongTien;
            phieuNhapDAL.Them(pn);

        }
    }
}