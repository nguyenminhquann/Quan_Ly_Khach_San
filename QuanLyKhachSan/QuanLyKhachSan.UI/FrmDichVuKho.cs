using QuanLyKhachSan.UI.Common;
using QuanLyKhachSan.DAL.Models;
using QuanLyKhachSan.BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QuanLyKhachSan.UI
{
    public partial class FrmDichVuKho : Form
    {
        private readonly NhaCungCapBLL nhaCungCapBLL = new NhaCungCapBLL();
        private readonly DichVuBLL dichVuBLL = new DichVuBLL();
        private readonly PhieuNhapBLL phieuNhapBLL = new PhieuNhapBLL();
        private readonly List<ChiTietPhieuNhap> chiTietNhapTam = new List<ChiTietPhieuNhap>();
        private int idNhaCungCapDangChon = 0;
        private int idDichVuDangChon = 0;
        public FrmDichVuKho()
        {
            InitializeComponent();
        }
        private void TaiDanhSachNhaCungCap(string tuKhoa = "")
        {
            try
            {
                // Cột đã được tạo thủ công trong Designer
                dgvNhaCungCap.AutoGenerateColumns = false;

                if (string.IsNullOrWhiteSpace(tuKhoa))
                    dgvNhaCungCap.DataSource = nhaCungCapBLL.LayTatCa();
                else
                    dgvNhaCungCap.DataSource = nhaCungCapBLL.TimKiem(tuKhoa);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Lỗi tải nhà cung cấp",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void TaiDanhSachDichVu(string tuKhoa = "")
        {
            try
            {
                dgvDichVu.AutoGenerateColumns = false;

                if (string.IsNullOrWhiteSpace(tuKhoa))
                    dgvDichVu.DataSource = dichVuBLL.LayTatCa();
                else
                    dgvDichVu.DataSource = dichVuBLL.TimKiem(tuKhoa);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Lỗi tải dịch vụ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void TaiDuLieuPhieuNhap()
        {
            try
            {
                cboNhaCungCap.DisplayMember = "TenNCC";
                cboNhaCungCap.ValueMember = "Id";
                cboNhaCungCap.DataSource = nhaCungCapBLL.LayTatCa();

                var danhSachHangHoa = dichVuBLL.LayTatCa()
                    .Where(dv => dv.LaHangHoa)
                    .ToList();

                cboDichVuNhap.DisplayMember = "TenDV";
                cboDichVuNhap.ValueMember = "Id";
                cboDichVuNhap.DataSource = danhSachHangHoa;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Lỗi tải dữ liệu phiếu nhập",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void FrmDichVuKho_Load(object sender, EventArgs e)
        {
            TaiDanhSachNhaCungCap();
            TaiDanhSachDichVu();
            TaiDuLieuPhieuNhap();
            cboPhongDangO.DisplayMember = "Phong.SoPhong";
            cboPhongDangO.ValueMember = "Id";
            cboPhongDangO.DataSource = dichVuBLL.LayPhongDangO();
            cboPhongDangO.SelectedIndex = -1;

            cboDichVuGoi.DisplayMember = "TenDV";
            cboDichVuGoi.ValueMember = "Id";
            cboDichVuGoi.DataSource = dichVuBLL.LayTatCa();
            cboDichVuGoi.SelectedIndex = -1;
        }

        private void dgvNhaCungCap_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var ncc = dgvNhaCungCap.Rows[e.RowIndex].DataBoundItem as NhaCungCap;
            if (ncc == null) return;

            idNhaCungCapDangChon = ncc.Id;
            txtMaNCC.Text = ncc.MaNCC;
            txtTenNCC.Text = ncc.TenNCC;
            txtSoDienThoaiNCC.Text = ncc.SoDienThoai ?? "";
            txtDiaChiNCC.Text = ncc.DiaChi ?? "";
        }

        private void btnThemNCC_Click(object sender, EventArgs e)
        {
            try
            {
                var ncc = new NhaCungCap
                {
                    MaNCC = txtMaNCC.Text,
                    TenNCC = txtTenNCC.Text,
                    SoDienThoai = txtSoDienThoaiNCC.Text,
                    DiaChi = txtDiaChiNCC.Text
                };

                nhaCungCapBLL.Them(ncc);

                MessageBox.Show(
                    "Thêm nhà cung cấp thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                TaiDanhSachNhaCungCap();

                idNhaCungCapDangChon = 0;
                txtMaNCC.Clear();
                txtTenNCC.Clear();
                txtSoDienThoaiNCC.Clear();
                txtDiaChiNCC.Clear();
                txtTimKiemNCC.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnSuaNCC_Click(object sender, EventArgs e)
        {
            if (idNhaCungCapDangChon <= 0)
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp cần sửa!");
                return;
            }

            try
            {
                var ncc = new NhaCungCap
                {
                    Id = idNhaCungCapDangChon,
                    MaNCC = txtMaNCC.Text,
                    TenNCC = txtTenNCC.Text,
                    SoDienThoai = txtSoDienThoaiNCC.Text,
                    DiaChi = txtDiaChiNCC.Text
                };

                nhaCungCapBLL.CapNhat(ncc);
                MessageBox.Show("Cập nhật nhà cung cấp thành công!");

                TaiDanhSachNhaCungCap();

                idNhaCungCapDangChon = 0;
                txtMaNCC.Clear();
                txtTenNCC.Clear();
                txtSoDienThoaiNCC.Clear();
                txtDiaChiNCC.Clear();
                txtTimKiemNCC.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi");
            }
        }

        private void btnXoaNCC_Click(object sender, EventArgs e)
        {
            if (idNhaCungCapDangChon <= 0)
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp cần xóa!");
                return;
            }

            var xacNhan = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa nhà cung cấp này không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (xacNhan != DialogResult.Yes)
                return;

            try
            {
                nhaCungCapBLL.Xoa(idNhaCungCapDangChon);
                MessageBox.Show("Xóa nhà cung cấp thành công!");

                TaiDanhSachNhaCungCap();

                idNhaCungCapDangChon = 0;
                txtMaNCC.Clear();
                txtTenNCC.Clear();
                txtSoDienThoaiNCC.Clear();
                txtDiaChiNCC.Clear();
                txtTimKiemNCC.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi");
            }
        }

        private void btnTimKiemNCC_Click(object sender, EventArgs e)
        {
            TaiDanhSachNhaCungCap(txtTimKiemNCC.Text);
        }

        private void btnLamMoiNCC_Click(object sender, EventArgs e)
        {
            idNhaCungCapDangChon = 0;
            txtMaNCC.Clear();
            txtTenNCC.Clear();
            txtSoDienThoaiNCC.Clear();
            txtDiaChiNCC.Clear();
            txtTimKiemNCC.Clear();

            TaiDanhSachNhaCungCap();
        }

        private void dgvDichVu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var dv = dgvDichVu.Rows[e.RowIndex].DataBoundItem as DichVu;
            if (dv == null) return;

            idDichVuDangChon = dv.Id;
            txtMaDV.Text = dv.MaDV;
            txtTenDV.Text = dv.TenDV;
            txtLoaiDV.Text = dv.LoaiDV;
            txtDonViTinh.Text = dv.DonViTinh;
            txtDonGia.Text = dv.DonGia.ToString("0");
            txtSoLuongTon.Text = dv.SoLuongTon.ToString();
            chkLaHangHoa.Checked = dv.LaHangHoa;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtDonGia.Text.Trim(), out decimal donGia))
            {
                MessageBox.Show("Đơn giá phải là số hợp lệ!");
                return;
            }

            try
            {
                var dv = new DichVu
                {
                    MaDV = txtMaDV.Text,
                    TenDV = txtTenDV.Text,
                    LoaiDV = txtLoaiDV.Text,
                    DonViTinh = txtDonViTinh.Text,
                    DonGia = donGia,
                    LaHangHoa = chkLaHangHoa.Checked
                };

                dichVuBLL.Them(dv);
                MessageBox.Show("Thêm dịch vụ thành công!");

                TaiDanhSachDichVu();

                idDichVuDangChon = 0;
                txtMaDV.Clear();
                txtTenDV.Clear();
                txtLoaiDV.Clear();
                txtDonViTinh.Clear();
                txtDonGia.Clear();
                txtSoLuongTon.Clear();
                txtTimKiemDichVu.Clear();
                chkLaHangHoa.Checked = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi");
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (idDichVuDangChon <= 0)
            {
                MessageBox.Show("Vui lòng chọn dịch vụ cần sửa!");
                return;
            }

            if (!decimal.TryParse(txtDonGia.Text.Trim(), out decimal donGia))
            {
                MessageBox.Show("Đơn giá phải là số hợp lệ!");
                return;
            }

            try
            {
                var dv = new DichVu
                {
                    Id = idDichVuDangChon,
                    MaDV = txtMaDV.Text,
                    TenDV = txtTenDV.Text,
                    LoaiDV = txtLoaiDV.Text,
                    DonViTinh = txtDonViTinh.Text,
                    DonGia = donGia,
                    LaHangHoa = chkLaHangHoa.Checked
                };

                dichVuBLL.CapNhat(dv);
                MessageBox.Show("Cập nhật dịch vụ thành công!");

                TaiDanhSachDichVu();

                idDichVuDangChon = 0;
                txtMaDV.Clear();
                txtTenDV.Clear();
                txtLoaiDV.Clear();
                txtDonViTinh.Clear();
                txtDonGia.Clear();
                txtSoLuongTon.Clear();
                txtTimKiemDichVu.Clear();
                chkLaHangHoa.Checked = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (idDichVuDangChon <= 0)
            {
                MessageBox.Show("Vui lòng chọn dịch vụ cần xóa!");
                return;
            }

            var xacNhan = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa dịch vụ này không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (xacNhan != DialogResult.Yes)
                return;

            try
            {
                dichVuBLL.Xoa(idDichVuDangChon);
                MessageBox.Show("Xóa dịch vụ thành công!");

                TaiDanhSachDichVu();

                idDichVuDangChon = 0;
                txtMaDV.Clear();
                txtTenDV.Clear();
                txtLoaiDV.Clear();
                txtDonViTinh.Clear();
                txtDonGia.Clear();
                txtSoLuongTon.Clear();
                txtTimKiemDichVu.Clear();
                chkLaHangHoa.Checked = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi");
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            TaiDanhSachDichVu(txtTimKiemDichVu.Text);
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            idDichVuDangChon = 0;
            txtMaDV.Clear();
            txtTenDV.Clear();
            txtLoaiDV.Clear();
            txtDonViTinh.Clear();
            txtDonGia.Clear();
            txtSoLuongTon.Clear();
            txtTimKiemDichVu.Clear();
            chkLaHangHoa.Checked = false;

            TaiDanhSachDichVu();
        }

        private void btnThemChiTietPN_Click(object sender, EventArgs e)
        {
            if (cboDichVuNhap.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn hàng hóa cần nhập!");
                return;
            }

            if (!decimal.TryParse(txtDonGiaNhap.Text.Trim(), out decimal donGiaNhap)
                || donGiaNhap <= 0)
            {
                MessageBox.Show("Đơn giá nhập phải là số lớn hơn 0!");
                return;
            }

            int dichVuId = Convert.ToInt32(cboDichVuNhap.SelectedValue);
            int soLuong = Convert.ToInt32(nudSoLuongNhap.Value);

            var chiTiet = new ChiTietPhieuNhap
            {
                DichVuId = dichVuId,
                SoLuong = soLuong,
                DonGiaNhap = donGiaNhap
            };

            chiTietNhapTam.Add(chiTiet);

            decimal thanhTien = soLuong * donGiaNhap;
            dgvChiTietPhieuNhap.Rows.Add(
                cboDichVuNhap.Text,
                soLuong,
                donGiaNhap.ToString("0"),
                thanhTien.ToString("0"));

            txtTongTienNhap.Text = chiTietNhapTam
                .Sum(ct => ct.SoLuong * ct.DonGiaNhap)
                .ToString("0");

            nudSoLuongNhap.Value = 1;
            txtDonGiaNhap.Clear();
        }

        private void btnLapPhieuNhap_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboNhaCungCap.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn nhà cung cấp!");
                    return;
                }

                var pn = new PhieuNhap
                {
                    MaPN = txtMaPN.Text,
                    NhaCungCapId = Convert.ToInt32(cboNhaCungCap.SelectedValue),
                    NhanVienId = Session.NguoiDungHienTai?.Id ?? 0,
                    NgayNhap = dtpNgayNhap.Value,
                    GhiChu = txtGhiChu.Text,
                    ChiTietPhieuNhaps = chiTietNhapTam.ToList()
                };

                phieuNhapBLL.Them(pn);

                MessageBox.Show("Lưu phiếu nhập thành công!");

                chiTietNhapTam.Clear();
                dgvChiTietPhieuNhap.Rows.Clear();
                txtTongTienNhap.Clear();
                txtMaPN.Clear();
                txtGhiChu.Clear();
                txtDonGiaNhap.Clear();
                nudSoLuongNhap.Value = 1;

                TaiDanhSachDichVu();
                TaiDuLieuPhieuNhap();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi");
            }
        }

        private void btnLamMoiPhieuNhap_Click(object sender, EventArgs e)
        {
            chiTietNhapTam.Clear();
            dgvChiTietPhieuNhap.Rows.Clear();

            txtMaPN.Clear();
            txtGhiChu.Clear();
            txtDonGiaNhap.Clear();
            txtTongTienNhap.Clear();

            nudSoLuongNhap.Value = 1;
            cboNhaCungCap.SelectedIndex = -1;
            dtpNgayNhap.Value = DateTime.Today;
        }

        private void btnGoiDichVu_Click(object sender, EventArgs e)
        {
            if (cboPhongDangO.SelectedItem is not ChiTietDatPhong phongDangO)
            {
                MessageBox.Show("Vui lòng chọn phòng đang ở!");
                return;
            }

            if (cboDichVuGoi.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn dịch vụ!");
                return;
            }

            try
            {
                int dichVuId = Convert.ToInt32(cboDichVuGoi.SelectedValue);
                int soLuong = Convert.ToInt32(nudSoLuongGoi.Value);

                dichVuBLL.GoiDichVu(phongDangO.Id, dichVuId, soLuong);

                MessageBox.Show("Gọi dịch vụ thành công!");
                TaiDanhSachDichVu();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi");
            }
        }
    }
}
