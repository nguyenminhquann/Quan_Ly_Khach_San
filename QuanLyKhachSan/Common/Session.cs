namespace QuanLyKhachSan.Common
{
    public static class Session
    {
        public static string MaNV { get; set; } = "";
        public static string HoTen { get; set; } = "";
        public static string VaiTro { get; set; } = "";

        public static void Clear()
        {
            MaNV = "";
            HoTen = "";
            VaiTro = "";
        }
    }
}