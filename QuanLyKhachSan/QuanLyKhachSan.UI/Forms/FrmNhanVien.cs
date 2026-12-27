using QuanLyKhachSan.BLL;
using QuanLyKhachSan.DAL.Models;
using QuanLyKhachSan.UI.Common;

namespace QuanLyKhachSan.UI.Forms
{
    public partial class FrmNhanVien : Form
    {
        private readonly NhanVienBLL nhanVienBLL = new NhanVienBLL();
        private int idDangChon = 0;

        public FrmNhanVien()
        {
            InitializeComponent();
        }

        private void FrmNhanVien_Load(object sender, EventArgs e)
        {
            cboChucVu.Items.Clear();
            cboChucVu.Items.AddRange(new object[] { "Quản lý", "Lễ tân", "Thủ kho", "Kế toán" });
            cboChucVu.SelectedIndex = 0;

            TaiDanhSach();
        }

        private void TaiDanhSach(string? tuKhoa = null)
        {
            try
            {
                var ds = nhanVienBLL.TimKiem(tuKhoa);

                dgvNhanVien.DataSource = ds.Select(nv => new
                {
                    nv.Id,
                    nv.MaNV,
                    nv.HoTen,
                    nv.SoDienThoai,
                    nv.ChucVu,
                    nv.TenDangNhap,
                    nv.TrangThai
                }).ToList();

                DinhDangBang();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách nhân viên: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DinhDangBang()
        {
            if (dgvNhanVien.Columns.Count == 0) return;

            dgvNhanVien.Columns["Id"]!.Visible = false;
            dgvNhanVien.Columns["MaNV"]!.HeaderText = "Mã NV";
            dgvNhanVien.Columns["HoTen"]!.HeaderText = "Họ tên";
            dgvNhanVien.Columns["SoDienThoai"]!.HeaderText = "Số điện thoại";
            dgvNhanVien.Columns["ChucVu"]!.HeaderText = "Chức vụ";
            dgvNhanVien.Columns["TenDangNhap"]!.HeaderText = "Tên đăng nhập";
            dgvNhanVien.Columns["TrangThai"]!.HeaderText = "Đang làm việc";

            dgvNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNhanVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNhanVien.ReadOnly = true;
            dgvNhanVien.AllowUserToAddRows = false;
        }

        private void LamMoiForm()
        {
            idDangChon = 0;
            txtMaNV.Clear();
            txtHoTen.Clear();
            txtSoDienThoai.Clear();
            if (cboChucVu.Items.Count > 0) cboChucVu.SelectedIndex = 0;
            txtTenDangNhap.Clear();
            txtMatKhau.Clear();
            chkTrangThai.Checked = true;
            txtTimKiem.Clear();
            txtMaNV.Focus();
        }

        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvNhanVien.Rows[e.RowIndex];
            idDangChon = Convert.ToInt32(row.Cells["Id"].Value);
            txtMaNV.Text = row.Cells["MaNV"].Value?.ToString();
            txtHoTen.Text = row.Cells["HoTen"].Value?.ToString();
            txtSoDienThoai.Text = row.Cells["SoDienThoai"].Value?.ToString();
            cboChucVu.SelectedItem = row.Cells["ChucVu"].Value?.ToString();
            txtTenDangNhap.Text = row.Cells["TenDangNhap"].Value?.ToString();
            txtMatKhau.Clear();
            chkTrangThai.Checked = Convert.ToBoolean(row.Cells["TrangThai"].Value);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                var nv = new NhanVien
                {
                    MaNV = txtMaNV.Text,
                    HoTen = txtHoTen.Text,
                    SoDienThoai = txtSoDienThoai.Text,
                    ChucVu = cboChucVu.SelectedItem?.ToString() ?? "",
                    TenDangNhap = txtTenDangNhap.Text,
                    MatKhau = txtMatKhau.Text,
                    TrangThai = chkTrangThai.Checked
                };

                nhanVienBLL.Them(nv);
                MessageBox.Show("Thêm nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDanhSach();
                LamMoiForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                var nv = new NhanVien
                {
                    Id = idDangChon,
                    MaNV = txtMaNV.Text,
                    HoTen = txtHoTen.Text,
                    SoDienThoai = txtSoDienThoai.Text,
                    ChucVu = cboChucVu.SelectedItem?.ToString() ?? "",
                    TenDangNhap = txtTenDangNhap.Text,
                    MatKhau = txtMatKhau.Text,
                    TrangThai = chkTrangThai.Checked
                };

                nhanVienBLL.CapNhat(nv);
                MessageBox.Show("Cập nhật nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDanhSach();
                LamMoiForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (idDangChon <= 0)
                {
                    MessageBox.Show("Vui lòng chọn nhân viên cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var xacNhan = MessageBox.Show(
                    $"Bạn có chắc chắn muốn xóa nhân viên \"{txtHoTen.Text}\" không?",
                    "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (xacNhan == DialogResult.Yes)
                {
                    int idHienTai = Session.NguoiDungHienTai?.Id ?? 0;
                    nhanVienBLL.Xoa(idDangChon, idHienTai);
                    MessageBox.Show("Xóa nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    TaiDanhSach();
                    LamMoiForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiForm();
            TaiDanhSach();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            TaiDanhSach(txtTimKiem.Text);
        }
    }
}