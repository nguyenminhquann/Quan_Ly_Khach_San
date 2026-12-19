using QuanLyKhachSan.UI.Forms;

namespace QuanLyKhachSan.UI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new FrmDangNhap());
        }
    }
}