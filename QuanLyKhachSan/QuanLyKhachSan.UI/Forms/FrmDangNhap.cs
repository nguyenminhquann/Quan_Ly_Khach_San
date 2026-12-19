using QuanLyKhachSan.BLL;
using QuanLyKhachSan.UI.Common;

namespace QuanLyKhachSan.UI.Forms
{
    public partial class FrmDangNhap : Form
    {
        private readonly NhanVienBLL nhanVienBLL = new NhanVienBLL();

        public FrmDangNhap()
        {
            InitializeComponent();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            try
            {
                var nv = nhanVienBLL.DangNhap(txtTenDangNhap.Text, txtMatKhau.Text);
                Session.NguoiDungHienTai = nv;

                this.Hide();
                FrmMain f = new FrmMain();
                if (f.ShowDialog() == DialogResult.Retry)
                {
                    txtMatKhau.Clear();
                    txtTenDangNhap.Focus();
                    this.Show();
                }
                else
                {
                    Application.Exit();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}