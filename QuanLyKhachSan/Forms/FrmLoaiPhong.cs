using QuanLyKhachSan.DAL;

namespace QuanLyKhachSan.Forms
{
    public partial class FrmLoaiPhong : Form
    {
        public FrmLoaiPhong()
        {
            InitializeComponent();
        }

        private void TaiDuLieu(string tuKhoa = "")
        {
            dgvLoaiPhong.DataSource = string.IsNullOrWhiteSpace(tuKhoa)
                ? LoaiPhongDAL.LayTatCa()
                : LoaiPhongDAL.TimKiem(tuKhoa);

            if (dgvLoaiPhong.Columns.Count > 0)
            {
                dgvLoaiPhong.Columns["MaLoai"]!.HeaderText = "Mã loại";
                dgvLoaiPhong.Columns["TenLoai"]!.HeaderText = "Tên loại phòng";
                dgvLoaiPhong.Columns["DonGiaNgay"]!.HeaderText = "Đơn giá ngày";
                dgvLoaiPhong.Columns["DonGiaGio"]!.HeaderText = "Đơn giá giờ";
                dgvLoaiPhong.Columns["MoTa"]!.HeaderText = "Mô tả";
                dgvLoaiPhong.Columns["TongSoPhong"]!.HeaderText = "Tổng số phòng";
                dgvLoaiPhong.Columns["SoPhongTrong"]!.HeaderText = "Số phòng trống";

                dgvLoaiPhong.Columns["DonGiaNgay"]!.DefaultCellStyle.Format = "N0";
                dgvLoaiPhong.Columns["DonGiaGio"]!.DefaultCellStyle.Format = "N0";
            }
        }

        private void LamMoi()
        {
            txtMaLoai.Clear();
            txtTenLoai.Clear();
            txtGiaNgay.Clear();
            txtGiaGio.Clear();
            txtMoTa.Clear();
            txtTimKiem.Clear();
            txtMaLoai.Enabled = true;
            txtMaLoai.Focus();
            TaiDuLieu();
        }

        private bool KiemTraNhapLieu(out decimal giaNgay, out decimal giaGio)
        {
            giaNgay = 0;
            giaGio = 0;

            if (string.IsNullOrWhiteSpace(txtMaLoai.Text) || string.IsNullOrWhiteSpace(txtTenLoai.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã loại và Tên loại phòng!");
                return false;
            }
            if (!decimal.TryParse(txtGiaNgay.Text.Trim(), out giaNgay) || giaNgay <= 0)
            {
                MessageBox.Show("Đơn giá ngày phải là số lớn hơn 0!");
                return false;
            }
            if (!decimal.TryParse(txtGiaGio.Text.Trim(), out giaGio) || giaGio <= 0)
            {
                MessageBox.Show("Đơn giá giờ phải là số lớn hơn 0!");
                return false;
            }
            return true;
        }

        private void FrmLoaiPhong_Load(object sender, EventArgs e)
        {
            TaiDuLieu();
        }

        private void dgvLoaiPhong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvLoaiPhong.Rows[e.RowIndex];
            txtMaLoai.Text = row.Cells["MaLoai"].Value?.ToString() ?? "";
            txtTenLoai.Text = row.Cells["TenLoai"].Value?.ToString() ?? "";
            txtGiaNgay.Text = row.Cells["DonGiaNgay"].Value?.ToString() ?? "";
            txtGiaGio.Text = row.Cells["DonGiaGio"].Value?.ToString() ?? "";
            txtMoTa.Text = row.Cells["MoTa"].Value?.ToString() ?? "";
            txtMaLoai.Enabled = false;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraNhapLieu(out decimal giaNgay, out decimal giaGio)) return;

            try
            {
                LoaiPhongDAL.Them(
                    txtMaLoai.Text.Trim(),
                    txtTenLoai.Text.Trim(),
                    giaNgay,
                    giaGio,
                    txtMoTa.Text.Trim());

                MessageBox.Show("Thêm loại phòng thành công!");
                LamMoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể thêm (có thể bị trùng Mã loại): " + ex.Message);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtMaLoai.Enabled)
            {
                MessageBox.Show("Vui lòng bấm chọn 1 dòng trong bảng để sửa!");
                return;
            }
            if (!KiemTraNhapLieu(out decimal giaNgay, out decimal giaGio)) return;

            try
            {
                LoaiPhongDAL.Sua(
                    txtMaLoai.Text.Trim(),
                    txtTenLoai.Text.Trim(),
                    giaNgay,
                    giaGio,
                    txtMoTa.Text.Trim());

                MessageBox.Show("Cập nhật loại phòng thành công!");
                LamMoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa: " + ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaLoai.Text))
            {
                MessageBox.Show("Vui lòng chọn 1 dòng trong bảng để xóa!");
                return;
            }

            var xacNhan = MessageBox.Show(
                $"Bạn có chắc muốn xóa loại phòng '{txtMaLoai.Text}' không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (xacNhan != DialogResult.Yes) return;

            try
            {
                LoaiPhongDAL.Xoa(txtMaLoai.Text.Trim());
                MessageBox.Show("Xóa loại phòng thành công!");
                LamMoi();
            }
            catch (Exception)
            {
                MessageBox.Show("Không thể xóa vì đang có phòng thuộc loại phòng này!");
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoi();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            TaiDuLieu(txtTimKiem.Text.Trim());
        }
    }
}