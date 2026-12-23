using QuanLyKhachSan.BLL;

namespace QuanLyKhachSan.UI
{
    public partial class FrmDatPhong : Form
    {
        private readonly DatPhongBLL datPhongBLL = new DatPhongBLL();
        private readonly KhachHangBLL khachHangBLL = new KhachHangBLL();
        private int idPhieuDangChon = 0;

        public FrmDatPhong()
        {
            InitializeComponent();
        }

        private void FrmDatPhong_Load(object sender, EventArgs e)
        {
            LoadComboBox();
            LoadDanhSachPhieu();
            LamMoi();
        }

        private void LoadComboBox()
        {
            cboKhachHang.DisplayMember = "HoTen";
            cboKhachHang.ValueMember = "Id";
            cboKhachHang.DataSource = khachHangBLL.LayTatCa()
                .Select(kh => new { kh.Id, kh.HoTen })
                .ToList();

            cboNhanVien.DisplayMember = "HoTen";
            cboNhanVien.ValueMember = "Id";
            cboNhanVien.DataSource = datPhongBLL.LayDanhSachNhanVien()
                .Select(nv => new { nv.Id, nv.HoTen })
                .ToList();

            cboPhong.DisplayMember = "SoPhong"; 
            cboPhong.ValueMember = "Id";
            cboPhong.DataSource = datPhongBLL.LayDanhSachPhong()
                .Select(p => new { p.Id, p.SoPhong }) 
                .ToList();
        }

        private void LoadDanhSachPhieu()
        {
            var ds = datPhongBLL.LayDanhSachPhieu()
                .Select(p => new
                {
                    p.Id,
                    p.MaPhieu,
                    KhachHang = p.KhachHang != null ? p.KhachHang.HoTen : "",
                    NhanVien = p.NhanVien != null ? p.NhanVien.HoTen : "",
                    Phong = string.Join(", ", p.ChiTietDatPhongs
                        .Where(ct => ct.Phong != null)
                        .Select(ct => ct.Phong!.SoPhong)), 
                    p.NgayDat,
                    p.NgayNhanDuKien,
                    p.NgayTraDuKien,
                    p.TienCoc,
                    p.TrangThai,
                    p.GhiChu
                })
                .ToList();

            dgvPhieuDatPhong.DataSource = ds;

            if (dgvPhieuDatPhong.Columns["Id"] != null)
                dgvPhieuDatPhong.Columns["Id"].Visible = false;
            if (dgvPhieuDatPhong.Columns["MaPhieu"] != null)
                dgvPhieuDatPhong.Columns["MaPhieu"].HeaderText = "Mã phiếu";
            if (dgvPhieuDatPhong.Columns["KhachHang"] != null)
                dgvPhieuDatPhong.Columns["KhachHang"].HeaderText = "Khách hàng";
            if (dgvPhieuDatPhong.Columns["NhanVien"] != null)
                dgvPhieuDatPhong.Columns["NhanVien"].HeaderText = "Nhân viên";
            if (dgvPhieuDatPhong.Columns["Phong"] != null)
                dgvPhieuDatPhong.Columns["Phong"].HeaderText = "Phòng";
            if (dgvPhieuDatPhong.Columns["NgayDat"] != null)
                dgvPhieuDatPhong.Columns["NgayDat"].HeaderText = "Ngày đặt";
            if (dgvPhieuDatPhong.Columns["NgayNhanDuKien"] != null)
                dgvPhieuDatPhong.Columns["NgayNhanDuKien"].HeaderText = "Ngày nhận";
            if (dgvPhieuDatPhong.Columns["NgayTraDuKien"] != null)
                dgvPhieuDatPhong.Columns["NgayTraDuKien"].HeaderText = "Ngày trả";
            if (dgvPhieuDatPhong.Columns["TienCoc"] != null)
                dgvPhieuDatPhong.Columns["TienCoc"].HeaderText = "Tiền cọc";
            if (dgvPhieuDatPhong.Columns["TrangThai"] != null)
                dgvPhieuDatPhong.Columns["TrangThai"].HeaderText = "Trạng thái";
            if (dgvPhieuDatPhong.Columns["GhiChu"] != null)
                dgvPhieuDatPhong.Columns["GhiChu"].HeaderText = "Ghi chú";
        }

        private void LamMoi()
        {
            idPhieuDangChon = 0;
            txtMaPhieu.Clear();
            txtTienCoc.Clear();
            txtGhiChu.Clear();
            dtpNgayNhan.Value = DateTime.Today;
            dtpNgayTra.Value = DateTime.Today.AddDays(1);
            dgvPhieuDatPhong.ClearSelection();
        }

        private void btnDatPhong_Click(object sender, EventArgs e)
        {
            try
            {
                int khId = cboKhachHang.SelectedValue is int k ? k : 0;
                int nvId = cboNhanVien.SelectedValue is int n ? n : 0;
                int phongId = cboPhong.SelectedValue is int p ? p : 0;

                datPhongBLL.LapPhieuDat(
                    txtMaPhieu.Text,
                    khId,
                    nvId,
                    phongId,
                    dtpNgayNhan.Value,
                    dtpNgayTra.Value,
                    txtTienCoc.Text,
                    txtGhiChu.Text);

                MessageBox.Show("Lập phiếu đặt phòng thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSachPhieu();
                LoadComboBox();
                LamMoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi đặt phòng",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dgvPhieuDatPhong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var cellId = dgvPhieuDatPhong.Rows[e.RowIndex].Cells["Id"].Value;
            if (cellId != null)
                idPhieuDangChon = Convert.ToInt32(cellId);
        }

        private void btnNhanPhong_Click(object sender, EventArgs e)
        {
            try
            {
                datPhongBLL.NhanPhong(idPhieuDangChon);
                MessageBox.Show("Nhận phòng (Check-in) thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSachPhieu();
                LoadComboBox();
                LamMoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể nhận phòng",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnHuyDat_Click(object sender, EventArgs e)
        {
            if (idPhieuDangChon <= 0)
            {
                MessageBox.Show("Vui lòng chọn phiếu đặt phòng cần hủy.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn hủy phiếu đặt phòng này?", "Xác nhận hủy",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                datPhongBLL.HuyDat(idPhieuDangChon);
                MessageBox.Show("Đã hủy phiếu đặt phòng!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSachPhieu();
                LoadComboBox();
                LamMoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể hủy",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoi();
        }
    }
}