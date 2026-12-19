using Microsoft.EntityFrameworkCore;
using QuanLyKhachSan.DAL.Models;

namespace QuanLyKhachSan.DAL
{
    public class QuanLyKhachSanDbContext : DbContext
    {
        public DbSet<NhanVien> NhanViens { get; set; }
        public DbSet<LoaiPhong> LoaiPhongs { get; set; }
        public DbSet<Phong> Phongs { get; set; }
        public DbSet<KhachHang> KhachHangs { get; set; }
        public DbSet<PhieuDatPhong> PhieuDatPhongs { get; set; }
        public DbSet<ChiTietDatPhong> ChiTietDatPhongs { get; set; }
        public DbSet<DichVu> DichVus { get; set; }
        public DbSet<NhaCungCap> NhaCungCaps { get; set; }
        public DbSet<PhieuNhap> PhieuNhaps { get; set; }
        public DbSet<ChiTietPhieuNhap> ChiTietPhieuNhaps { get; set; }
        public DbSet<KhuyenMai> KhuyenMais { get; set; }
        public DbSet<HoaDon> HoaDons { get; set; }
        public DbSet<ChiTietDichVu> ChiTietDichVus { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    @"Server=.\SQLEXPRESS;Database=QuanLyKhachSanDB;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Chặn xóa dây chuyền để SQL Server không báo lỗi xung đột khóa ngoại
            foreach (var fk in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            {
                fk.DeleteBehavior = DeleteBehavior.Restrict;
            }

            // Các cột không được trùng nhau
            modelBuilder.Entity<NhanVien>().HasIndex(x => x.MaNV).IsUnique();
            modelBuilder.Entity<NhanVien>().HasIndex(x => x.TenDangNhap).IsUnique();
            modelBuilder.Entity<LoaiPhong>().HasIndex(x => x.MaLoai).IsUnique();
            modelBuilder.Entity<Phong>().HasIndex(x => x.SoPhong).IsUnique();
            modelBuilder.Entity<KhachHang>().HasIndex(x => x.MaKH).IsUnique();
            modelBuilder.Entity<DichVu>().HasIndex(x => x.MaDV).IsUnique();

            // Dữ liệu mẫu ban đầu: 4 thành viên nhóm
            modelBuilder.Entity<NhanVien>().HasData(
                new NhanVien { Id = 1, MaNV = "NV001", HoTen = "Nguyễn Thanh Luân", SoDienThoai = "0901000001", ChucVu = "Quản lý", TenDangNhap = "admin", MatKhau = "123456", TrangThai = true },
                new NhanVien { Id = 2, MaNV = "NV002", HoTen = "Nguyễn Xuân Nam", SoDienThoai = "0901000002", ChucVu = "Lễ tân", TenDangNhap = "letan", MatKhau = "123456", TrangThai = true },
                new NhanVien { Id = 3, MaNV = "NV003", HoTen = "Nguyễn Minh Phúc", SoDienThoai = "0901000003", ChucVu = "Thủ kho", TenDangNhap = "thukho", MatKhau = "123456", TrangThai = true },
                new NhanVien { Id = 4, MaNV = "NV004", HoTen = "Nguyễn Minh Quân", SoDienThoai = "0901000004", ChucVu = "Kế toán", TenDangNhap = "ketoan", MatKhau = "123456", TrangThai = true }
            );

            // Dữ liệu mẫu: 4 loại phòng
            modelBuilder.Entity<LoaiPhong>().HasData(
                new LoaiPhong { Id = 1, MaLoai = "LP001", TenLoai = "Standard", DonGiaNgay = 400000, DonGiaGio = 80000, MoTa = "Phòng tiêu chuẩn 1 giường đôi" },
                new LoaiPhong { Id = 2, MaLoai = "LP002", TenLoai = "Deluxe", DonGiaNgay = 650000, DonGiaGio = 120000, MoTa = "Phòng cao cấp view thành phố" },
                new LoaiPhong { Id = 3, MaLoai = "LP003", TenLoai = "Family", DonGiaNgay = 950000, DonGiaGio = 170000, MoTa = "Phòng gia đình 2 giường lớn" },
                new LoaiPhong { Id = 4, MaLoai = "LP004", TenLoai = "VIP Suite", DonGiaNgay = 1500000, DonGiaGio = 250000, MoTa = "Phòng hạng sang đầy đủ tiện nghi" }
            );

            // Dữ liệu mẫu: 8 phòng
            modelBuilder.Entity<Phong>().HasData(
                new Phong { Id = 1, SoPhong = "101", Tang = 1, TrangThai = "Trống", LoaiPhongId = 1 },
                new Phong { Id = 2, SoPhong = "102", Tang = 1, TrangThai = "Trống", LoaiPhongId = 1 },
                new Phong { Id = 3, SoPhong = "103", Tang = 1, TrangThai = "Trống", LoaiPhongId = 1 },
                new Phong { Id = 4, SoPhong = "201", Tang = 2, TrangThai = "Trống", LoaiPhongId = 2 },
                new Phong { Id = 5, SoPhong = "202", Tang = 2, TrangThai = "Trống", LoaiPhongId = 2 },
                new Phong { Id = 6, SoPhong = "301", Tang = 3, TrangThai = "Trống", LoaiPhongId = 3 },
                new Phong { Id = 7, SoPhong = "302", Tang = 3, TrangThai = "Trống", LoaiPhongId = 3 },
                new Phong { Id = 8, SoPhong = "401", Tang = 4, TrangThai = "Trống", LoaiPhongId = 4 }
            );

            // Dữ liệu mẫu: 4 dịch vụ / hàng hóa
            modelBuilder.Entity<DichVu>().HasData(
                new DichVu { Id = 1, MaDV = "DV001", TenDV = "Nước suối Aquafina", LoaiDV = "Đồ uống", DonViTinh = "Chai", DonGia = 15000, SoLuongTon = 100, LaHangHoa = true },
                new DichVu { Id = 2, MaDV = "DV002", TenDV = "Coca Cola", LoaiDV = "Đồ uống", DonViTinh = "Lon", DonGia = 25000, SoLuongTon = 80, LaHangHoa = true },
                new DichVu { Id = 3, MaDV = "DV003", TenDV = "Mì ly ăn liền", LoaiDV = "Thức ăn", DonViTinh = "Ly", DonGia = 30000, SoLuongTon = 50, LaHangHoa = true },
                new DichVu { Id = 4, MaDV = "DV004", TenDV = "Giặt ủi quần áo", LoaiDV = "Dịch vụ", DonViTinh = "Lần", DonGia = 50000, SoLuongTon = 0, LaHangHoa = false }
            );

            // Dữ liệu mẫu: 1 khuyến mãi
            modelBuilder.Entity<KhuyenMai>().HasData(
                new KhuyenMai { Id = 1, MaKM = "KM001", TenKM = "Khách hàng thân thiết", PhanTramGiam = 10, NgayBatDau = new DateTime(2026, 1, 1), NgayKetThuc = new DateTime(2026, 12, 31), TrangThai = true }
            );
        }
    }
}