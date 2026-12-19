using QuanLyKhachSan.BLL;
using QuanLyKhachSan.DAL.Models;

namespace QuanLyKhachSan.UI.Forms
{
    public partial class FrmLoaiPhong : Form
    {
        private readonly LoaiPhongBLL loaiPhongBLL = new LoaiPhongBLL();
        private int idDangChon = 0;

        public FrmLoaiPhong()
        {
            InitializeComponent();
        }

        private void FrmLoaiPhong_Load(object sender, EventArgs e)
        {
            TaiDanhSach();
        }

        private void TaiDanhSach(string? tuKhoa = null)
        {
            try
            {
                var ds = string.IsNullOrWhiteSpace(tuKhoa)
                    ? loaiPhongBLL.LayTatCa()
                    : loaiPhongBLL.TimKiem(tuKhoa);

                dgvLoaiPhong.DataSource = ds.Select(lp => new
                {
                    lp.Id,
                    lp.MaLoai,
                    lp.TenLoai,
                    lp.DonGiaNgay,
                    lp.DonGiaGio,
                    lp.MoTa,
                    TongSoPhong = lp.Phongs.Count,
                    SoPhongTrong = lp.Phongs.Count(p => p.TrangThai == "Trống")
                }).ToList();

                DinhDangBang();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DinhDangBang()
        {
            if (dgvLoaiPhong.Columns.Count == 0) return;

            dgvLoaiPhong.Columns["Id"]!.Visible = false;
            dgvLoaiPhong.Columns["MaLoai"]!.HeaderText = "Mã loại";
            dgvLoaiPhong.Columns["TenLoai"]!.HeaderText = "Tên loại phòng";
            dgvLoaiPhong.Columns["DonGiaNgay"]!.HeaderText = "Đơn giá ngày";
            dgvLoaiPhong.Columns["DonGiaNgay"]!.DefaultCellStyle.Format = "N0";
            dgvLoaiPhong.Columns["DonGiaGio"]!.HeaderText = "Đơn giá giờ";
            dgvLoaiPhong.Columns["DonGiaGio"]!.DefaultCellStyle.Format = "N0";
            dgvLoaiPhong.Columns["MoTa"]!.HeaderText = "Mô tả";
            dgvLoaiPhong.Columns["TongSoPhong"]!.HeaderText = "Tổng số phòng";
            dgvLoaiPhong.Columns["SoPhongTrong"]!.HeaderText = "Số phòng trống";

            dgvLoaiPhong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLoaiPhong.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLoaiPhong.ReadOnly = true;
            dgvLoaiPhong.AllowUserToAddRows = false;
        }

        private void LamMoiForm()
        {
            idDangChon = 0;
            txtMaLoai.Clear();
            txtTenLoai.Clear();
            txtGiaNgay.Clear();
            txtGiaGio.Clear();
            txtMoTa.Clear();
            txtTimKiem.Clear();
            txtMaLoai.Focus();
        }

        private decimal DocSoTien(string text, string tenTruong)
        {
            if (string.IsNullOrWhiteSpace(text)) return 0;
            string sach = text.Trim().Replace(",", "").Replace(".", "");
            if (!decimal.TryParse(sach, out decimal ketQua))
                throw new Exception($"{tenTruong} phải là số hợp lệ!");
            return ketQua;
        }

        private void dgvLoaiPhong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvLoaiPhong.Rows[e.RowIndex];
            idDangChon = Convert.ToInt32(row.Cells["Id"].Value);
            txtMaLoai.Text = row.Cells["MaLoai"].Value?.ToString();
            txtTenLoai.Text = row.Cells["TenLoai"].Value?.ToString();
            txtGiaNgay.Text = Convert.ToDecimal(row.Cells["DonGiaNgay"].Value).ToString("0");
            txtGiaGio.Text = Convert.ToDecimal(row.Cells["DonGiaGio"].Value).ToString("0");
            txtMoTa.Text = row.Cells["MoTa"].Value?.ToString();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                var lp = new LoaiPhong
                {
                    MaLoai = txtMaLoai.Text,
                    TenLoai = txtTenLoai.Text,
                    DonGiaNgay = DocSoTien(txtGiaNgay.Text, "Đơn giá ngày"),
                    DonGiaGio = DocSoTien(txtGiaGio.Text, "Đơn giá giờ"),
                    MoTa = txtMoTa.Text
                };

                loaiPhongBLL.Them(lp);
                MessageBox.Show("Thêm loại phòng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                var lp = new LoaiPhong
                {
                    Id = idDangChon,
                    MaLoai = txtMaLoai.Text,
                    TenLoai = txtTenLoai.Text,
                    DonGiaNgay = DocSoTien(txtGiaNgay.Text, "Đơn giá ngày"),
                    DonGiaGio = DocSoTien(txtGiaGio.Text, "Đơn giá giờ"),
                    MoTa = txtMoTa.Text
                };

                loaiPhongBLL.CapNhat(lp);
                MessageBox.Show("Cập nhật loại phòng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                    MessageBox.Show("Vui lòng chọn loại phòng cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var xacNhan = MessageBox.Show(
                    $"Bạn có chắc chắn muốn xóa loại phòng \"{txtTenLoai.Text}\" không?",
                    "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (xacNhan == DialogResult.Yes)
                {
                    loaiPhongBLL.Xoa(idDangChon);
                    MessageBox.Show("Xóa loại phòng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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