using QuanLyKhachSan.BLL;

namespace QuanLyKhachSan.UI
{
    public partial class FrmKhachHang : Form
    {
        private readonly KhachHangBLL khachHangBLL = new KhachHangBLL();
        private int selectedId = 0;

        public FrmKhachHang()
        {
            InitializeComponent();
        }

        private void FrmKhachHang_Load(object sender, EventArgs e)
        {
            TaiDanhSach();
            LamMoiForm();
        }

        private void TaiDanhSach(string? tuKhoa = null)
        {
            try
            {
                var danhSach = khachHangBLL.TimKiem(tuKhoa);

                dgvKhachHang.DataSource = danhSach.Select(kh => new
                {
                    kh.Id,
                    kh.MaKH,
                    kh.HoTen,
                    kh.CCCD,
                    kh.SoDienThoai,
                    kh.Email,
                    kh.DiaChi
                }).ToList();

                DinhDangCotBang();
                dgvKhachHang.ClearSelection();
                lblTongSo.Text = $"Tổng số khách hàng: {danhSach.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách khách hàng: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DinhDangCotBang()
        {
            if (dgvKhachHang.Columns.Contains("Id"))
                dgvKhachHang.Columns["Id"].Visible = false;

            if (dgvKhachHang.Columns.Contains("MaKH"))
                dgvKhachHang.Columns["MaKH"].HeaderText = "Mã KH";

            if (dgvKhachHang.Columns.Contains("HoTen"))
                dgvKhachHang.Columns["HoTen"].HeaderText = "Họ và tên";

            if (dgvKhachHang.Columns.Contains("CCCD"))
                dgvKhachHang.Columns["CCCD"].HeaderText = "CCCD";

            if (dgvKhachHang.Columns.Contains("SoDienThoai"))
                dgvKhachHang.Columns["SoDienThoai"].HeaderText = "Số điện thoại";

            if (dgvKhachHang.Columns.Contains("Email"))
                dgvKhachHang.Columns["Email"].HeaderText = "Email";

            if (dgvKhachHang.Columns.Contains("DiaChi"))
                dgvKhachHang.Columns["DiaChi"].HeaderText = "Địa chỉ";
        }

        private void LamMoiForm()
        {
            selectedId = 0;
            txtMaKH.Clear();
            txtHoTen.Clear();
            txtCCCD.Clear();
            txtSoDienThoai.Clear();
            txtEmail.Clear();
            txtDiaChi.Clear();

            txtMaKH.ReadOnly = false;
            dgvKhachHang.ClearSelection();
            txtMaKH.Focus();
        }

        private void dgvKhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvKhachHang.Rows[e.RowIndex];
            selectedId = Convert.ToInt32(row.Cells["Id"].Value);

            txtMaKH.Text = row.Cells["MaKH"].Value?.ToString() ?? "";
            txtHoTen.Text = row.Cells["HoTen"].Value?.ToString() ?? "";
            txtCCCD.Text = row.Cells["CCCD"].Value?.ToString() ?? "";
            txtSoDienThoai.Text = row.Cells["SoDienThoai"].Value?.ToString() ?? "";
            txtEmail.Text = row.Cells["Email"].Value?.ToString() ?? "";
            txtDiaChi.Text = row.Cells["DiaChi"].Value?.ToString() ?? "";

            txtMaKH.ReadOnly = true;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                khachHangBLL.Them(
                    txtMaKH.Text,
                    txtHoTen.Text,
                    txtCCCD.Text,
                    txtSoDienThoai.Text,
                    txtEmail.Text,
                    txtDiaChi.Text
                );

                MessageBox.Show("Thêm khách hàng thành công!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                TaiDanhSach();
                LamMoiForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedId <= 0)
                {
                    MessageBox.Show("Vui lòng chọn một khách hàng trong bảng để sửa.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                khachHangBLL.CapNhat(
                    selectedId,
                    txtHoTen.Text,
                    txtCCCD.Text,
                    txtSoDienThoai.Text,
                    txtEmail.Text,
                    txtDiaChi.Text
                );

                MessageBox.Show("Cập nhật thông tin khách hàng thành công!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                TaiDanhSach(txtTimKiem.Text);
                LamMoiForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedId <= 0)
                {
                    MessageBox.Show("Vui lòng chọn một khách hàng trong bảng để xóa.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult xacNhan = MessageBox.Show(
                    $"Bạn có chắc chắn muốn xóa khách hàng \"{txtHoTen.Text}\" không?",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (xacNhan != DialogResult.Yes) return;

                khachHangBLL.Xoa(selectedId);

                MessageBox.Show("Xóa khách hàng thành công!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                TaiDanhSach(txtTimKiem.Text);
                LamMoiForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                    "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            TaiDanhSach();
            LamMoiForm();
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            TaiDanhSach(txtTimKiem.Text);
        }
    }
}