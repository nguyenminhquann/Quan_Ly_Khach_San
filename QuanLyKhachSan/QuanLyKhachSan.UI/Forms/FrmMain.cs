
using QuanLyKhachSan.UI.Common;

namespace QuanLyKhachSan.UI.Forms
{
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            var nv = Session.NguoiDungHienTai;
            if (nv != null)
            {
                lblNguoiDung.Text = $"{nv.HoTen}\n({nv.ChucVu})";
                PhanQuyen(nv.ChucVu);
            }
        }

        private void PhanQuyen(string chucVu)
        {
            foreach (Control ctrl in pnlMenu.Controls)
            {
                if (ctrl is Button btn)
                {
                    if (chucVu == "Quản lý")
                    {
                        btn.Visible = true;
                    }
                    else if (chucVu == "Kế toán")
                    {
                        btn.Visible = btn.Text != "Đặt / Nhận phòng" && btn.Text != "Nhân viên";
                    }
                    else if (chucVu == "Lễ tân")
                    {
                        btn.Visible = btn.Text != "Thống kê" && btn.Text != "Nhân viên";
                    }
                    else if (chucVu == "Thủ kho")
                    {
                        btn.Visible = btn.Text == "Dịch vụ / Kho" || btn.Text == "Đăng xuất";
                    }
                }
            }
        }

        private void MoFormCon(Form formCon)
        {
            pnlContent.Controls.Clear();
            formCon.TopLevel = false;
            formCon.FormBorderStyle = FormBorderStyle.None;
            formCon.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(formCon);
            formCon.Show();
        }

        private void btnLoaiPhong_Click(object sender, EventArgs e)
        {
            MoFormCon(new FrmLoaiPhong());
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Session.DangXuat();
            this.DialogResult = DialogResult.Retry;
            this.Close();
        }

        private void btnHoaDon_Click(object sender, EventArgs e)
        {
            MoFormCon(new FrmHoaDon());
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            MoFormCon(new FrmThongKe());
        }

        private void btnDichVu_Click(object sender, EventArgs e)
        {
            MoFormCon(new QuanLyKhachSan.UI.FrmDichVuKho());
        }
        private void btnKhachHang_Click(object sender, EventArgs e)
        {
            MoFormCon(new FrmKhachHang());
        }

        private void btnDatPhong_Click(object sender, EventArgs e)
        {
            MoFormCon(new FrmDatPhong());
        }

        private void btnPhong_Click(object sender, EventArgs e)
        {
            MoFormCon(new FrmPhong());
        }

        private void btnNhanVien_Click(object sender, EventArgs e)
        {
            MoFormCon(new FrmNhanVien());
        }

        private void btnSoDoPhong_Click(object sender, EventArgs e)
        {
            MoFormCon(new FrmSoDoPhong());
        }
    }
}