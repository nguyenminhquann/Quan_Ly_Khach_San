using QuanLyKhachSan.BLL;
using QuanLyKhachSan.DAL.Models;

namespace QuanLyKhachSan.UI.Forms
{
    public partial class FrmPhong : Form
    {
        private readonly PhongBLL phongBLL = new PhongBLL();
        private readonly LoaiPhongBLL loaiPhongBLL = new LoaiPhongBLL();
        private int idDangChon = 0;
        private bool dangTai = false;

        public FrmPhong()
        {
            InitializeComponent();
        }

        private void FrmPhong_Load(object sender, EventArgs e)
        {
            dangTai = true;
            KhoiTaoComboBox();
            dangTai = false;
            TaiDanhSach();
        }

        private void KhoiTaoComboBox()
        {
            var dsLoai = loaiPhongBLL.LayTatCa()
                .Select(lp => new { lp.Id, lp.TenLoai })
                .ToList();
            cboLoaiPhong.DisplayMember = "TenLoai";
            cboLoaiPhong.ValueMember = "Id";
            cboLoaiPhong.DataSource = dsLoai;

            string[] trangThais = { "Trống", "Đang ở", "Đã đặt", "Đang dọn", "Bảo trì" };
            cboTrangThai.Items.Clear();
            cboTrangThai.Items.AddRange(trangThais);
            cboTrangThai.SelectedIndex = 0;

            cboLocTrangThai.Items.Clear();
            cboLocTrangThai.Items.Add("Tất cả");
            cboLocTrangThai.Items.AddRange(trangThais);
            cboLocTrangThai.SelectedIndex = 0;
        }

        private void TaiDanhSach()
        {
            try
            {
                string tuKhoa = txtTimKiem.Text;
                string trangThaiLoc = cboLocTrangThai.SelectedItem?.ToString() ?? "Tất cả";

                var ds = phongBLL.TimKiem(tuKhoa, 0, trangThaiLoc);

                dgvPhong.DataSource = ds.Select(p => new
                {
                    p.Id,
                    p.LoaiPhongId,
                    p.SoPhong,
                    p.Tang,
                    TenLoai = p.LoaiPhong?.TenLoai ?? "",
                    DonGiaNgay = p.LoaiPhong?.DonGiaNgay ?? 0,
                    DonGiaGio = p.LoaiPhong?.DonGiaGio ?? 0,
                    p.TrangThai
                }).ToList();

                DinhDangBang();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách phòng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DinhDangBang()
        {
            if (dgvPhong.Columns.Count == 0) return;

            dgvPhong.Columns["Id"]!.Visible = false;
            dgvPhong.Columns["LoaiPhongId"]!.Visible = false;
            dgvPhong.Columns["SoPhong"]!.HeaderText = "Số phòng";
            dgvPhong.Columns["Tang"]!.HeaderText = "Tầng";
            dgvPhong.Columns["TenLoai"]!.HeaderText = "Loại phòng";
            dgvPhong.Columns["DonGiaNgay"]!.HeaderText = "Đơn giá ngày";
            dgvPhong.Columns["DonGiaNgay"]!.DefaultCellStyle.Format = "N0";
            dgvPhong.Columns["DonGiaGio"]!.HeaderText = "Đơn giá giờ";
            dgvPhong.Columns["DonGiaGio"]!.DefaultCellStyle.Format = "N0";
            dgvPhong.Columns["TrangThai"]!.HeaderText = "Trạng thái";

            dgvPhong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPhong.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPhong.ReadOnly = true;
            dgvPhong.AllowUserToAddRows = false;
        }

        private void LamMoiForm()
        {
            idDangChon = 0;
            txtSoPhong.Clear();
            numTang.Value = 1;
            if (cboLoaiPhong.Items.Count > 0) cboLoaiPhong.SelectedIndex = 0;
            if (cboTrangThai.Items.Count > 0) cboTrangThai.SelectedIndex = 0;
            txtSoPhong.Focus();
        }

        private void dgvPhong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvPhong.Rows[e.RowIndex];
            idDangChon = Convert.ToInt32(row.Cells["Id"].Value);
            txtSoPhong.Text = row.Cells["SoPhong"].Value?.ToString();
            int tang = Convert.ToInt32(row.Cells["Tang"].Value);
            numTang.Value = Math.Clamp(tang, (int)numTang.Minimum, (int)numTang.Maximum);
            cboLoaiPhong.SelectedValue = Convert.ToInt32(row.Cells["LoaiPhongId"].Value);
            cboTrangThai.SelectedItem = row.Cells["TrangThai"].Value?.ToString();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                var phong = new Phong
                {
                    SoPhong = txtSoPhong.Text,
                    Tang = (int)numTang.Value,
                    LoaiPhongId = cboLoaiPhong.SelectedValue != null ? Convert.ToInt32(cboLoaiPhong.SelectedValue) : 0,
                    TrangThai = cboTrangThai.SelectedItem?.ToString() ?? "Trống"
                };

                phongBLL.Them(phong);
                MessageBox.Show("Thêm phòng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                var phong = new Phong
                {
                    Id = idDangChon,
                    SoPhong = txtSoPhong.Text,
                    Tang = (int)numTang.Value,
                    LoaiPhongId = cboLoaiPhong.SelectedValue != null ? Convert.ToInt32(cboLoaiPhong.SelectedValue) : 0,
                    TrangThai = cboTrangThai.SelectedItem?.ToString() ?? "Trống"
                };

                phongBLL.CapNhat(phong);
                MessageBox.Show("Cập nhật phòng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                    MessageBox.Show("Vui lòng chọn phòng cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var xacNhan = MessageBox.Show(
                    $"Bạn có chắc chắn muốn xóa phòng \"{txtSoPhong.Text}\" không?",
                    "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (xacNhan == DialogResult.Yes)
                {
                    phongBLL.Xoa(idDangChon);
                    MessageBox.Show("Xóa phòng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            dangTai = true;
            txtTimKiem.Clear();
            cboLocTrangThai.SelectedIndex = 0;
            dangTai = false;
            LamMoiForm();
            TaiDanhSach();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            TaiDanhSach();
        }

        private void cboLocTrangThai_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangTai) return;
            TaiDanhSach();
        }
    }
}