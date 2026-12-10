-- =====================================================================
-- ĐỒ ÁN WINFORMS (.NET) + SQL SERVER - QUẢN LÝ KHÁCH SẠN (NHÓM 4 NGƯỜI)
-- Gồm 17 bảng + Dữ liệu mẫu tiếng Việt chuẩn NVARCHAR
-- =====================================================================

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'QuanLyKhachSan')
BEGIN
    CREATE DATABASE QuanLyKhachSan;
END
GO

USE QuanLyKhachSan;
GO

-- Xóa bảng cũ theo thứ tự ngược khóa ngoại (giúp chạy lại script không bị lỗi)
IF OBJECT_ID(N'dbo.HoaDon', N'U') IS NOT NULL DROP TABLE dbo.HoaDon;
IF OBJECT_ID(N'dbo.ChiTietPhuThu', N'U') IS NOT NULL DROP TABLE dbo.ChiTietPhuThu;
IF OBJECT_ID(N'dbo.ChiTietDichVu', N'U') IS NOT NULL DROP TABLE dbo.ChiTietDichVu;
IF OBJECT_ID(N'dbo.ChiTietKhachO', N'U') IS NOT NULL DROP TABLE dbo.ChiTietKhachO;
IF OBJECT_ID(N'dbo.ChiTietDatPhong', N'U') IS NOT NULL DROP TABLE dbo.ChiTietDatPhong;
IF OBJECT_ID(N'dbo.PhieuDatPhong', N'U') IS NOT NULL DROP TABLE dbo.PhieuDatPhong;
IF OBJECT_ID(N'dbo.ChiTietPhieuNhap', N'U') IS NOT NULL DROP TABLE dbo.ChiTietPhieuNhap;
IF OBJECT_ID(N'dbo.PhieuNhap', N'U') IS NOT NULL DROP TABLE dbo.PhieuNhap;
IF OBJECT_ID(N'dbo.NhaCungCap', N'U') IS NOT NULL DROP TABLE dbo.NhaCungCap;
IF OBJECT_ID(N'dbo.KhuyenMai', N'U') IS NOT NULL DROP TABLE dbo.KhuyenMai;
IF OBJECT_ID(N'dbo.SanPham', N'U') IS NOT NULL DROP TABLE dbo.SanPham;
IF OBJECT_ID(N'dbo.DichVu', N'U') IS NOT NULL DROP TABLE dbo.DichVu;
IF OBJECT_ID(N'dbo.Phong', N'U') IS NOT NULL DROP TABLE dbo.Phong;
IF OBJECT_ID(N'dbo.LoaiPhong', N'U') IS NOT NULL DROP TABLE dbo.LoaiPhong;
IF OBJECT_ID(N'dbo.KhachHang', N'U') IS NOT NULL DROP TABLE dbo.KhachHang;
IF OBJECT_ID(N'dbo.NhanVien', N'U') IS NOT NULL DROP TABLE dbo.NhanVien;
IF OBJECT_ID(N'dbo.ThamSo', N'U') IS NOT NULL DROP TABLE dbo.ThamSo;
GO

-- =====================================================================
-- CỤM TV1: HỆ THỐNG, ĐĂNG NHẬP & NHÂN VIÊN (2 bảng)
-- =====================================================================
CREATE TABLE ThamSo (
    TenThamSo VARCHAR(50)   NOT NULL PRIMARY KEY,
    GiaTri    NVARCHAR(255) NOT NULL,
    MoTa      NVARCHAR(255) NULL
);

CREATE TABLE NhanVien (
    MaNV        VARCHAR(10)   NOT NULL PRIMARY KEY,
    HoTen       NVARCHAR(100) NOT NULL,
    ChucVu      NVARCHAR(50)  NOT NULL,
    SoDienThoai VARCHAR(15)   NOT NULL UNIQUE,
    TenDangNhap VARCHAR(50)   NOT NULL UNIQUE,
    MatKhau     NVARCHAR(255) NOT NULL,
    VaiTro      NVARCHAR(30)  NOT NULL CHECK (VaiTro IN (N'Quản lý', N'Lễ tân', N'Thủ kho', N'Kế toán')),
    TrangThai   BIT           NOT NULL DEFAULT 1 -- 1: Đang làm, 0: Đã khóa
);

-- =====================================================================
-- CỤM TV2: PHÒNG & KHÁCH HÀNG (3 bảng)
-- =====================================================================
CREATE TABLE LoaiPhong (
    MaLoai     VARCHAR(10)   NOT NULL PRIMARY KEY,
    TenLoai    NVARCHAR(50)  NOT NULL,
    DonGiaNgay DECIMAL(18,0) NOT NULL CHECK (DonGiaNgay > 0),
    DonGiaGio  DECIMAL(18,0) NOT NULL CHECK (DonGiaGio > 0),
    MoTa       NVARCHAR(255) NULL
);

CREATE TABLE Phong (
    MaPhong      VARCHAR(10)  NOT NULL PRIMARY KEY,
    TenPhong     NVARCHAR(50) NOT NULL,
    Tang         INT          NOT NULL DEFAULT 1,
    MaLoai       VARCHAR(10)  NOT NULL,
    SoNguoiToiDa INT          NOT NULL DEFAULT 2 CHECK (SoNguoiToiDa > 0),
    TrangThai    NVARCHAR(20) NOT NULL DEFAULT N'Trống'
                 CONSTRAINT CK_Phong_TrangThai
                 CHECK (TrangThai IN (N'Trống', N'Đã đặt', N'Đang ở', N'Đang dọn', N'Bảo trì')),
    CONSTRAINT FK_Phong_LoaiPhong FOREIGN KEY (MaLoai) REFERENCES LoaiPhong(MaLoai)
);

CREATE TABLE KhachHang (
    MaKH        VARCHAR(10)   NOT NULL PRIMARY KEY,
    HoTen       NVARCHAR(100) NOT NULL,
    CCCD        CHAR(12)      NOT NULL UNIQUE,
    GioiTinh    NVARCHAR(10)  NOT NULL CHECK (GioiTinh IN (N'Nam', N'Nữ', N'Khác')),
    SoDienThoai VARCHAR(15)   NULL,
    DiaChi      NVARCHAR(255) NULL
);

-- =====================================================================
-- CỤM TV4: DỊCH VỤ, KHO SẢN PHẨM, NHẬP HÀNG & KHUYẾN MÃI (6 bảng)
-- =====================================================================
CREATE TABLE DichVu (
    MaDV      VARCHAR(10)   NOT NULL PRIMARY KEY,
    TenDV     NVARCHAR(100) NOT NULL,
    DonViTinh NVARCHAR(20)  NOT NULL,
    DonGia    DECIMAL(18,0) NOT NULL CHECK (DonGia >= 0)
);

CREATE TABLE SanPham (
    MaSP        VARCHAR(10)   NOT NULL PRIMARY KEY,
    TenSP       NVARCHAR(100) NOT NULL,
    LoaiSanPham NVARCHAR(50)  NOT NULL, -- Đồ uống, Đồ ăn, Thiết bị phòng...
    DonViTinh   NVARCHAR(20)  NOT NULL,
    GiaBan      DECIMAL(18,0) NOT NULL CHECK (GiaBan >= 0), -- Giá bán minibar hoặc giá đền bù
    SoLuongTon  INT           NOT NULL DEFAULT 0 CHECK (SoLuongTon >= 0)
);

CREATE TABLE KhuyenMai (
    MaKM             VARCHAR(10)   NOT NULL PRIMARY KEY,
    TenKM            NVARCHAR(150) NOT NULL,
    LoaiGiam         NVARCHAR(20)  NOT NULL CHECK (LoaiGiam IN (N'Phần trăm', N'Số tiền')),
    GiaTriGiam       DECIMAL(18,2) NOT NULL CHECK (GiaTriGiam > 0),
    NgayBatDau       DATE          NOT NULL,
    NgayKetThuc      DATE          NOT NULL,
    DieuKienTongTien DECIMAL(18,0) NOT NULL DEFAULT 0,
    CONSTRAINT CK_KM_Ngay CHECK (NgayKetThuc >= NgayBatDau)
);

CREATE TABLE NhaCungCap (
    MaNCC       VARCHAR(10)   NOT NULL PRIMARY KEY,
    TenNCC      NVARCHAR(150) NOT NULL,
    SoDienThoai VARCHAR(15)   NOT NULL,
    DiaChi      NVARCHAR(255) NULL
);

CREATE TABLE PhieuNhap (
    MaPhieuNhap  VARCHAR(10)   NOT NULL PRIMARY KEY,
    MaNCC        VARCHAR(10)   NOT NULL,
    MaNV         VARCHAR(10)   NOT NULL,
    NgayNhap     DATETIME      NOT NULL DEFAULT GETDATE(),
    TongTienNhap DECIMAL(18,0) NOT NULL DEFAULT 0,
    CONSTRAINT FK_PN_NCC FOREIGN KEY (MaNCC) REFERENCES NhaCungCap(MaNCC),
    CONSTRAINT FK_PN_NV  FOREIGN KEY (MaNV)  REFERENCES NhanVien(MaNV)
);

CREATE TABLE ChiTietPhieuNhap (
    MaPhieuNhap VARCHAR(10)   NOT NULL,
    MaSP        VARCHAR(10)   NOT NULL,
    SoLuongNhap INT           NOT NULL CHECK (SoLuongNhap > 0),
    DonGiaNhap  DECIMAL(18,0) NOT NULL CHECK (DonGiaNhap >= 0),
    ThanhTien   DECIMAL(18,0) NOT NULL DEFAULT 0,
    PRIMARY KEY (MaPhieuNhap, MaSP),
    CONSTRAINT FK_CTPN_PN FOREIGN KEY (MaPhieuNhap) REFERENCES PhieuNhap(MaPhieuNhap) ON DELETE CASCADE,
    CONSTRAINT FK_CTPN_SP FOREIGN KEY (MaSP)        REFERENCES SanPham(MaSP)
);

-- =====================================================================
-- CỤM TV3: ĐẶT PHÒNG, DỊCH VỤ PHÒNG, PHỤ THU & HÓA ĐƠN (6 bảng)
-- =====================================================================
CREATE TABLE PhieuDatPhong (
    MaPhieu            VARCHAR(10)   NOT NULL PRIMARY KEY,
    MaKH               VARCHAR(10)   NOT NULL,
    MaNV               VARCHAR(10)   NOT NULL,
    NgayTao            DATETIME      NOT NULL DEFAULT GETDATE(),
    NgayCheckIn        DATETIME      NOT NULL,
    NgayCheckOutDuKien DATETIME      NOT NULL,
    NgayCheckOutThucTe DATETIME      NULL,
    TienCoc            DECIMAL(18,0) NOT NULL DEFAULT 0 CHECK (TienCoc >= 0),
    OTheoGio           BIT           NOT NULL DEFAULT 0, -- 0: Theo ngày, 1: Theo giờ
    TrangThai          NVARCHAR(20)  NOT NULL DEFAULT N'Đang ở'
                       CHECK (TrangThai IN (N'Đã đặt', N'Đang ở', N'Đã thanh toán', N'Đã hủy')),
    GhiChu             NVARCHAR(255) NULL,
    CONSTRAINT FK_PDP_KH FOREIGN KEY (MaKH) REFERENCES KhachHang(MaKH),
    CONSTRAINT FK_PDP_NV FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV)
);

CREATE TABLE ChiTietDatPhong (
    MaPhieu   VARCHAR(10)   NOT NULL,
    MaPhong   VARCHAR(10)   NOT NULL,
    SoKhach   INT           NOT NULL DEFAULT 1 CHECK (SoKhach > 0),
    GiaPhong  DECIMAL(18,0) NOT NULL, -- Lưu đơn giá lúc đặt (ngày hoặc giờ)
    TrangThai NVARCHAR(20)  NOT NULL DEFAULT N'Đang ở'
              CHECK (TrangThai IN (N'Đã đặt', N'Đang ở', N'Đã trả phòng')),
    ThanhTien DECIMAL(18,0) NOT NULL DEFAULT 0,
    PRIMARY KEY (MaPhieu, MaPhong),
    CONSTRAINT FK_CTDP_Phieu FOREIGN KEY (MaPhieu) REFERENCES PhieuDatPhong(MaPhieu) ON DELETE CASCADE,
    CONSTRAINT FK_CTDP_Phong FOREIGN KEY (MaPhong) REFERENCES Phong(MaPhong)
);

CREATE TABLE ChiTietKhachO (
    MaKhachO INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    MaPhieu  VARCHAR(10)       NOT NULL,
    MaPhong  VARCHAR(10)       NOT NULL,
    HoTen    NVARCHAR(100)     NOT NULL,
    CCCD     CHAR(12)          NOT NULL,
    CONSTRAINT UQ_KhachO_Phieu_CCCD UNIQUE (MaPhieu, CCCD),
    CONSTRAINT FK_CTKO_CTDP FOREIGN KEY (MaPhieu, MaPhong)
        REFERENCES ChiTietDatPhong(MaPhieu, MaPhong) ON DELETE CASCADE
);

CREATE TABLE ChiTietDichVu (
    MaCTDV       INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    MaPhieu      VARCHAR(10)       NOT NULL,
    MaPhong      VARCHAR(10)       NOT NULL,
    MaDV         VARCHAR(10)       NOT NULL,
    SoLuong      INT               NOT NULL CHECK (SoLuong > 0),
    DonGiaLucBan DECIMAL(18,0)     NOT NULL,
    ThoiGianGoi  DATETIME          NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_CTDV_CTDP FOREIGN KEY (MaPhieu, MaPhong)
        REFERENCES ChiTietDatPhong(MaPhieu, MaPhong) ON DELETE CASCADE,
    CONSTRAINT FK_CTDV_DV FOREIGN KEY (MaDV) REFERENCES DichVu(MaDV)
);

CREATE TABLE ChiTietPhuThu (
    MaCTPT          INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    MaPhieu         VARCHAR(10)       NOT NULL,
    MaPhong         VARCHAR(10)       NOT NULL,
    MaSP            VARCHAR(10)       NOT NULL,
    LyDo            NVARCHAR(150)     NULL, -- VD: Dùng minibar / Làm vỡ ly
    SoLuong         INT               NOT NULL CHECK (SoLuong > 0),
    DonGia          DECIMAL(18,0)     NOT NULL,
    ThoiGianGhiNhan DATETIME          NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_CTPT_CTDP FOREIGN KEY (MaPhieu, MaPhong)
        REFERENCES ChiTietDatPhong(MaPhieu, MaPhong) ON DELETE CASCADE,
    CONSTRAINT FK_CTPT_SP FOREIGN KEY (MaSP) REFERENCES SanPham(MaSP)
);

CREATE TABLE HoaDon (
    MaHD             VARCHAR(10)   NOT NULL PRIMARY KEY,
    MaPhieu          VARCHAR(10)   NOT NULL UNIQUE,
    MaKH             VARCHAR(10)   NOT NULL,
    MaNV             VARCHAR(10)   NOT NULL,
    MaKM             VARCHAR(10)   NULL,
    NgayThanhToan    DATETIME      NOT NULL DEFAULT GETDATE(),
    TienPhong        DECIMAL(18,0) NOT NULL DEFAULT 0,
    TienDichVu       DECIMAL(18,0) NOT NULL DEFAULT 0,
    TienPhuThu       DECIMAL(18,0) NOT NULL DEFAULT 0,
    TienGiam         DECIMAL(18,0) NOT NULL DEFAULT 0,
    TienDaCoc        DECIMAL(18,0) NOT NULL DEFAULT 0,
    TongTien         DECIMAL(18,0) NOT NULL DEFAULT 0, -- Phòng + DV + Phụ thu - Giảm
    ConPhaiThanhToan DECIMAL(18,0) NOT NULL DEFAULT 0, -- TongTien - TienDaCoc
    CONSTRAINT FK_HD_Phieu FOREIGN KEY (MaPhieu) REFERENCES PhieuDatPhong(MaPhieu),
    CONSTRAINT FK_HD_KH    FOREIGN KEY (MaKH)    REFERENCES KhachHang(MaKH),
    CONSTRAINT FK_HD_NV    FOREIGN KEY (MaNV)    REFERENCES NhanVien(MaNV),
    CONSTRAINT FK_HD_KM    FOREIGN KEY (MaKM)    REFERENCES KhuyenMai(MaKM)
);
GO

-- =====================================================================
-- DỮ LIỆU MẪU ĐỂ CẢ NHÓM TEST NGAY
-- =====================================================================
INSERT INTO ThamSo (TenThamSo, GiaTri, MoTa) VALUES
('GioNhanPhong',     N'14:00', N'Giờ nhận phòng tiêu chuẩn'),
('GioTraPhong',      N'12:00', N'Giờ trả phòng tiêu chuẩn'),
('TyLeCocToiThieu',  N'30',    N'Tỷ lệ đặt cọc tối thiểu (%)'),
('TonKhoCanhBao',    N'5',     N'Cảnh báo khi tồn kho <= giá trị này'),
('TenKhachSan',      N'Khách sạn Hoàng Gia', N'Tên hiển thị trên hóa đơn'),
('DiaChiKhachSan',   N'123 Lê Lợi, Quận 1, TP. HCM', N'Địa chỉ khách sạn'),
('SdtKhachSan',      N'02838123456', N'Hotline khách sạn');

-- Tài khoản test đăng nhập (mật khẩu mặc định: 123456)
INSERT INTO NhanVien (MaNV, HoTen, ChucVu, SoDienThoai, TenDangNhap, MatKhau, VaiTro, TrangThai) VALUES
('NV001', N'Nguyễn Văn An',  N'Quản lý',  '0901000001', 'admin',  N'123456', N'Quản lý', 1),
('NV002', N'Trần Thị Bình',  N'Lễ tân',   '0901000002', 'letan',  N'123456', N'Lễ tân',  1),
('NV003', N'Lê Hoàng Cường', N'Thủ kho',  '0901000003', 'thukho', N'123456', N'Thủ kho', 1),
('NV004', N'Phạm Thu Dung',  N'Kế toán',  '0901000004', 'ketoan', N'123456', N'Kế toán', 1);

INSERT INTO LoaiPhong (MaLoai, TenLoai, DonGiaNgay, DonGiaGio, MoTa) VALUES
('LP001', N'Standard', 400000,  80000,  N'Phòng tiêu chuẩn 1 giường đôi'),
('LP002', N'Deluxe',   650000,  120000, N'Phòng cao cấp view thành phố'),
('LP003', N'Family',   950000,  170000, N'Phòng gia đình 2 giường lớn'),
('LP004', N'VIP Suite',1500000, 250000, N'Phòng hạng sang có phòng khách riêng');

INSERT INTO Phong (MaPhong, TenPhong, Tang, MaLoai, SoNguoiToiDa, TrangThai) VALUES
('P101', N'Phòng 101', 1, 'LP001', 2, N'Trống'),
('P102', N'Phòng 102', 1, 'LP001', 2, N'Trống'),
('P103', N'Phòng 103', 1, 'LP001', 2, N'Đang dọn'),
('P201', N'Phòng 201', 2, 'LP002', 3, N'Trống'),
('P202', N'Phòng 202', 2, 'LP002', 3, N'Đang ở'),
('P301', N'Phòng 301', 3, 'LP003', 4, N'Trống'),
('P302', N'Phòng 302', 3, 'LP003', 4, N'Đã đặt'),
('P401', N'Phòng 401', 4, 'LP004', 4, N'Trống');

INSERT INTO KhachHang (MaKH, HoTen, CCCD, GioiTinh, SoDienThoai, DiaChi) VALUES
('KH001', N'Nguyễn Minh Khôi', '079200000001', N'Nam', '0912000001', N'TP. Hồ Chí Minh'),
('KH002', N'Trần Thanh Hà',    '079200000002', N'Nữ',  '0912000002', N'Hà Nội'),
('KH003', N'Lê Quốc Huy',      '079200000003', N'Nam', '0912000003', N'Đà Nẵng');

INSERT INTO DichVu (MaDV, TenDV, DonViTinh, DonGia) VALUES
('DV001', N'Ăn sáng buffet', N'Suất', 80000),
('DV002', N'Giặt ủi',        N'Kg',   35000),
('DV003', N'Massage thư giãn',N'Giờ', 300000),
('DV004', N'Đưa đón sân bay',N'Lượt', 250000);

INSERT INTO SanPham (MaSP, TenSP, LoaiSanPham, DonViTinh, GiaBan, SoLuongTon) VALUES
('SP001', N'Nước suối Lavie', N'Đồ uống',  N'Chai', 15000,  100),
('SP002', N'Coca-Cola',       N'Đồ uống',  N'Lon',  25000,  80),
('SP003', N'Bia Tiger',       N'Đồ uống',  N'Lon',  35000,  60),
('SP004', N'Snack khoai tây', N'Đồ ăn',    N'Gói',  25000,  50),
('SP005', N'Ly thủy tinh',    N'Đồ phòng', N'Cái',  50000,  40),
('SP006', N'Ga giường',       N'Đồ vải',   N'Bộ',   450000, 20);

INSERT INTO KhuyenMai (MaKM, TenKM, LoaiGiam, GiaTriGiam, NgayBatDau, NgayKetThuc, DieuKienTongTien) VALUES
('KM001', N'Ưu đãi cuối năm 10%', N'Phần trăm', 10,     '2026-01-01', '2026-12-31', 1000000),
('KM002', N'Giảm trực tiếp 100K', N'Số tiền',   100000, '2026-01-01', '2026-12-31', 800000);

INSERT INTO NhaCungCap (MaNCC, TenNCC, SoDienThoai, DiaChi) VALUES
('NCC001', N'Công ty Thực phẩm Sài Gòn',  '0281112233', N'Quận 1, TP. HCM'),
('NCC002', N'Công ty Thiết bị Khách sạn', '0284445566', N'Quận 5, TP. HCM');

-- 1 phiếu đang ở mẫu (Phòng 202) để TV3 & TV2 có dữ liệu test ngay
INSERT INTO PhieuDatPhong (MaPhieu, MaKH, MaNV, NgayTao, NgayCheckIn, NgayCheckOutDuKien, TienCoc, OTheoGio, TrangThai)
VALUES ('DP001', 'KH001', 'NV002', GETDATE(), GETDATE(), DATEADD(DAY, 2, GETDATE()), 300000, 0, N'Đang ở');

INSERT INTO ChiTietDatPhong (MaPhieu, MaPhong, SoKhach, GiaPhong, TrangThai, ThanhTien)
VALUES ('DP001', 'P202', 2, 650000, N'Đang ở', 1300000);

INSERT INTO ChiTietDichVu (MaPhieu, MaPhong, MaDV, SoLuong, DonGiaLucBan)
VALUES ('DP001', 'P202', 'DV001', 2, 80000);

INSERT INTO ChiTietPhuThu (MaPhieu, MaPhong, MaSP, LyDo, SoLuong, DonGia)
VALUES ('DP001', 'P202', 'SP002', N'Dùng Coca trong minibar', 2, 25000);
GO