using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using QuanLyKhachSan.BLL;
using QuanLyKhachSan.DAL.Models;

namespace QuanLyKhachSan.UI
{
    public partial class FrmSoDoPhong : Form
    {
        private readonly PhongBLL phongBLL = new PhongBLL();
        private Phong? phongDangChon = null;
        private bool dangTai = false;

        public FrmSoDoPhong()
        {
            InitializeComponent();
        }

        private void FrmSoDoPhong_Load(object? sender, EventArgs e)
        {
            dangTai = true;
            KhoiTaoComboBox();
            dangTai = false;
            TaiSoDoPhong();
        }

        private void KhoiTaoComboBox()
        {
            string[] trangThais = { "Trống", "Đang ở", "Đã đặt", "Đang dọn", "Bảo trì" };

            cboLocTrangThai.Items.Clear();
            cboLocTrangThai.Items.Add("Tất cả");
            cboLocTrangThai.Items.AddRange(trangThais);
            cboLocTrangThai.SelectedIndex = 0;

            cboTrangThaiMoi.Items.Clear();
            cboTrangThaiMoi.Items.AddRange(trangThais);
            cboTrangThaiMoi.SelectedIndex = 0;

            NapDanhSachTang();
        }

        private void NapDanhSachTang()
        {
            var tatCa = phongBLL.LayTatCa();
            var cacTang = tatCa.Select(p => p.Tang).Distinct().OrderBy(t => t).ToList();

            cboLocTang.Items.Clear();
            cboLocTang.Items.Add("Tất cả");
            foreach (int tang in cacTang)
            {
                cboLocTang.Items.Add($"Tầng {tang}");
            }
            cboLocTang.SelectedIndex = 0;
        }

        private void TaiSoDoPhong()
        {
            try
            {
                var tatCaPhong = phongBLL.LayTatCa();

                int trong = tatCaPhong.Count(p => p.TrangThai == "Trống");
                int dangO = tatCaPhong.Count(p => p.TrangThai == "Đang ở");
                int daDat = tatCaPhong.Count(p => p.TrangThai == "Đã đặt");
                int dangDon = tatCaPhong.Count(p => p.TrangThai == "Đang dọn");
                int baoTri = tatCaPhong.Count(p => p.TrangThai == "Bảo trì");

                lblDemTrong.Text = $"Trống: {trong}";
                lblDemDangO.Text = $"Đang ở: {dangO}";
                lblDemDaDat.Text = $"Đã đặt: {daDat}";
                lblDemDangDon.Text = $"Đang dọn: {dangDon}";
                lblDemBaoTri.Text = $"BT: {baoTri}";

                string tangChon = cboLocTang.SelectedItem?.ToString() ?? "Tất cả";
                string trangThaiChon = cboLocTrangThai.SelectedItem?.ToString() ?? "Tất cả";

                var dsLoc = tatCaPhong.AsEnumerable();
                if (tangChon != "Tất cả" && int.TryParse(tangChon.Replace("Tầng ", ""), out int tang))
                    dsLoc = dsLoc.Where(p => p.Tang == tang);
                if (trangThaiChon != "Tất cả")
                    dsLoc = dsLoc.Where(p => p.TrangThai == trangThaiChon);

                if (phongDangChon != null)
                    phongDangChon = tatCaPhong.FirstOrDefault(p => p.Id == phongDangChon.Id);

                flpSoDoPhong.SuspendLayout();
                while (flpSoDoPhong.Controls.Count > 0)
                {
                    flpSoDoPhong.Controls[0].Dispose();
                }

                foreach (var phong in dsLoc)
                {
                    string giaNgayText = (phong.LoaiPhong?.DonGiaNgay ?? 0).ToString("N0", CultureInfo.InvariantCulture);

                    Button btn = new Button
                    {
                        Width = 148,
                        Height = 112,
                        Margin = new Padding(8),
                        FlatStyle = FlatStyle.Flat,
                        ForeColor = Color.White,
                        BackColor = LayMauTrangThai(phong.TrangThai),
                        Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                        Cursor = Cursors.Hand,
                        Tag = phong,
                        Text = $"PHÒNG {phong.SoPhong}\n" +
                               $"{phong.LoaiPhong?.TenLoai ?? ""}\n" +
                               $"{giaNgayText}đ\n" +
                               $"[{phong.TrangThai}]"
                    };
                    btn.FlatAppearance.BorderSize = 0;
                    btn.Click += BtnPhong_Click;
                    flpSoDoPhong.Controls.Add(btn);
                }

                flpSoDoPhong.ResumeLayout();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải sơ đồ phòng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Color LayMauTrangThai(string trangThai)
        {
            return trangThai switch
            {
                "Trống" => Color.FromArgb(30, 132, 73),
                "Đang ở" => Color.FromArgb(192, 57, 43),
                "Đã đặt" => Color.FromArgb(214, 137, 16),
                "Đang dọn" => Color.FromArgb(108, 117, 125),
                "Bảo trì" => Color.FromArgb(108, 52, 131),
                _ => Color.FromArgb(41, 128, 185)
            };
        }

        private void BtnPhong_Click(object? sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is Phong phong)
            {
                phongDangChon = phong;
                lblSoPhong.Text = $"Phòng: {phong.SoPhong}";
                lblTang.Text = $"Tầng: {phong.Tang}";
                lblLoaiPhong.Text = $"Loại phòng: {phong.LoaiPhong?.TenLoai ?? ""}";
                lblGiaNgay.Text = $"Giá ngày: {(phong.LoaiPhong?.DonGiaNgay ?? 0).ToString("N0", CultureInfo.InvariantCulture)} đ";
                lblGiaGio.Text = $"Giá giờ: {(phong.LoaiPhong?.DonGiaGio ?? 0).ToString("N0", CultureInfo.InvariantCulture)} đ";
                if (cboTrangThaiMoi.Items.Contains(phong.TrangThai))
                    cboTrangThaiMoi.SelectedItem = phong.TrangThai;
            }
        }

        private void btnCapNhatTrangThai_Click(object? sender, EventArgs e)
        {
            if (phongDangChon == null)
            {
                MessageBox.Show("Vui lòng bấm chọn một phòng trên sơ đồ trước!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string trangThaiCu = phongDangChon.TrangThai;
            string trangThaiMoi = cboTrangThaiMoi.SelectedItem?.ToString() ?? "Trống";

            try
            {
                phongDangChon.TrangThai = trangThaiMoi;
                phongBLL.CapNhat(phongDangChon);
                MessageBox.Show($"Đã đổi trạng thái phòng {phongDangChon.SoPhong} sang \"{phongDangChon.TrangThai}\"!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiSoDoPhong();
            }
            catch (Exception ex)
            {
                phongDangChon.TrangThai = trangThaiCu;
                MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLamMoi_Click(object? sender, EventArgs e)
        {
            dangTai = true;
            NapDanhSachTang();
            cboLocTrangThai.SelectedIndex = 0;
            dangTai = false;
            TaiSoDoPhong();
        }

        private void cboLocTang_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (dangTai) return;
            TaiSoDoPhong();
        }

        private void cboLocTrangThai_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (dangTai) return;
            TaiSoDoPhong();
        }
    }
}