using QuanLyKhachSan.DAL;

namespace QuanLyKhachSan.Forms
{
    public partial class FrmPhong : Form
    {
        public FrmPhong()
        {
            InitializeComponent();
        }

        private void FrmPhong_Load(object sender, EventArgs e)
        {
            cboTrangThai.SelectedIndex = 0;
        }

        private void cboTrangThai_SelectedIndexChanged(object sender, EventArgs e)
        {
            string? trangThai = cboTrangThai.SelectedItem switch
            {
                "Phòng trống" => "Trống",
                "Đang có khách" => "Đang ở",
                "Bảo trì" => "Bảo trì",
                _ => null
            };

            try
            {
                var danhSach = PhongDAL.LayDanhSach(trangThai);
                dgvPhong.DataSource = danhSach;
                dgvPhong.Columns["MaPhong"]!.HeaderText = "Mã phòng";
                dgvPhong.Columns["TenPhong"]!.HeaderText = "Tên phòng";
                dgvPhong.Columns["TenLoai"]!.HeaderText = "Loại phòng";
                dgvPhong.Columns["Tang"]!.HeaderText = "Tầng";
                dgvPhong.Columns["SoNguoiToiDa"]!.HeaderText = "Số người tối đa";
                dgvPhong.Columns["TrangThai"]!.HeaderText = "Trạng thái";
                lblKetQua.Text = danhSach.Rows.Count == 0
                    ? "Không có phòng phù hợp."
                    : $"Số phòng: {danhSach.Rows.Count}";
            }
            catch (Exception ex)
            {
                dgvPhong.DataSource = null;
                lblKetQua.Text = "Không thể tải danh sách phòng.";
                MessageBox.Show("Lỗi khi tải danh sách phòng: " + ex.Message);
            }
        }
    }
}
