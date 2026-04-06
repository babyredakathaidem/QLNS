-- Tạo cơ sở dữ liệu QUANLYNS
CREATE DATABASE QUANLYNS;
GO

USE QUANLYNS;
GO

-- Tạo bảng ChucVu
CREATE TABLE ChucVu (
    MaChucVu NVARCHAR(5) PRIMARY KEY,
    TenChucVu NVARCHAR(100) NOT NULL CHECK (TenChucVu IN ( N'Nhân Viên', N'Quản Lý')),
    LuongCoBan DECIMAL(18, 2) NOT NULL
);
GO
-- Tạo bảng NhanVien
CREATE TABLE NhanVien (
    MaNhanVien NVARCHAR(6) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    GioiTinh NVARCHAR(10) CHECK (GioiTinh IN (N'Nam', N'Nữ', N'Khác')),
    NgaySinh DATE NOT NULL,
    SoDienThoai NVARCHAR(15),
    Email NVARCHAR(100),
    DiaChi NVARCHAR(255),
    MaChucVu NVARCHAR(5) NOT NULL,
    NgayVaoLam DATE NOT NULL,
    --TrangThai NVARCHAR(50) DEFAULT N'Đang Làm Việc' 
      --  CHECK (TrangThai IN (N'Đang Làm Việc', N'Vắng', N'Nghỉ Phép')),
   -- CONSTRAINT FK_MaChucVu FOREIGN KEY (MaChucVu) REFERENCES ChucVu(MaChucVu)
);
GO
CREATE TABLE ChamCong (
    MaChamCong NVARCHAR(6) PRIMARY KEY,
    MaNhanVien NVARCHAR(6),
    NgayLam DATE,
    DiemDanh BIT,
    FOREIGN KEY (MaNhanVien) REFERENCES NhanVien(MaNhanVien)
);
GO

CREATE TABLE Luong (
    MaLuong NVARCHAR(20) PRIMARY KEY,        -- Mã lương, khóa chính
    MaNhanVien NVARCHAR(6) NOT NULL ,         -- Mã nhân viên, khóa ngoại
    LuongCoBan DECIMAL(18, 2) NOT NULL,      -- Lương cơ bản (lấy từ bảng ChucVu)
    SoNgayLam INT DEFAULT 0,                 -- Số ngày làm
    SoNgayNghi INT DEFAULT 0,                -- Số ngày nghỉ
    Thuong DECIMAL(18, 2) DEFAULT 0,         -- Thưởng
	TuNgay Date,
	DenNgay Date,
    KhauTru DECIMAL(18, 2) DEFAULT 0,        -- Khấu trừ
    LuongThucNhan  DECIMAL(18, 2),                       -- Lương nhận thực tế (cột tính toán)               
    FOREIGN KEY (MaNhanVien) REFERENCES NhanVien(MaNhanVien) -- Ràng buộc khóa ngoại
);

-- Tạo bảng TaiKhoan
CREATE TABLE TaiKhoan (
    MaNhanVien NVARCHAR(6) PRIMARY KEY,
    TenDangNhap NVARCHAR(50) NOT NULL UNIQUE,
    MatKhau NVARCHAR(255) NOT NULL,
    Quyen NVARCHAR(50) CHECK (Quyen IN (N'Admin', N'Quản Lý', N'Nhân Viên')) NOT NULL,
    CONSTRAINT FK_TaiKhoan_NhanVien FOREIGN KEY (MaNhanVien) REFERENCES NhanVien(MaNhanVien) ON DELETE CASCADE
);
GO

-- Tạo bảng ThongBao
CREATE TABLE ThongBao (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    NoiDung NVARCHAR(500),
    ThoiGian DATETIME,
    Anh VARBINARY(MAX) 
);
GO

-- Dữ liệu cho bảng ChucVu
INSERT INTO ChucVu (MaChucVu, TenChucVu, LuongCoBan) VALUES
('QL000', N'Quản Lý', 15000000),
('NV000', N'Nhân Viên', 8000000);

-- Dữ liệu cho bảng NhanVien sau khi loại bỏ mã TP
INSERT INTO NhanVien (MaNhanVien, HoTen, GioiTinh, NgaySinh, SoDienThoai, Email, DiaChi, MaChucVu, NgayVaoLam) VALUES
('AD0001', N'Stewie', N'Nam', '1990-04-15', '0987654321', 'thaidem57@gmail.com', N'Hà Nội', 'AD001', '2019-06-10');,


-- Dữ liệu cho bảng ChamCong
INSERT INTO ChamCong (MaChamCong, MaNhanVien, NgayLam, DiemDanh) VALUES
('CC0000', 'AD0001','1992-02-02' , 1);


-- Dữ liệu cho bảng TaiKhoan
INSERT INTO TaiKhoan (MaNhanVien, TenDangNhap, MatKhau, Quyen) VALUES
('AD0001', N'admin', N'123', N'Admin');,


-- Dữ liệu cho bảng ThongBao
INSERT INTO ThongBao (NoiDung, ThoiGian, Anh) VALUES
(N'Chào mừng bạn đến với hệ thống quản lý nhân sự!', GETDATE(), NULL),
(N'Đăng nhập thành công với tài khoản Nhân Viên', GETDATE(), NULL),
(N'Đăng nhập thành công với tài khoản Quản Lý', GETDATE(), NULL),
(N'Chúc mừng bạn đã được cấp quyền Admin trong hệ thống', GETDATE(), NULL),
(N'Nhân viên Nguyễn Văn An vừa hoàn thành báo cáo tháng 12', GETDATE(), NULL),
(N'Lịch họp tổng kết cuối năm sẽ diễn ra vào ngày 28/12/2023', GETDATE(), NULL),
(N'Trưởng phòng Hoàng Minh Tuấn vừa cập nhật kế hoạch mới', GETDATE(), NULL),
(N'Hệ thống sẽ bảo trì từ 23:00 ngày 20/12/2023 đến 02:00 ngày 21/12/2023', GETDATE(), NULL);,


-- Dữ liệu cho bảng Luong
INSERT INTO Luong (MaLuong, MaNhanVien, LuongCoBan, SoNgayLam, SoNgayNghi, Thuong, KhauTru) VALUES
('L00000', 'AD0001', 0, 0, 0, 0, 0);



-- Kiểm tra dữ liệu trong bảng ChucVu
SELECT * FROM ChucVu;

-- Kiểm tra dữ liệu trong bảng NhanVien
SELECT * FROM NhanVien;

-- Kiểm tra sự liên kết giữa nhân viên và chức vụ
SELECT nv.MaNhanVien, nv.HoTen, nv.MaChucVu, cv.TenChucVu
FROM NhanVien nv
INNER JOIN ChucVu cv ON nv.MaChucVu = cv.MaChucVu;

-- Kiểm tra dữ liệu trong bảng ChamCong
SELECT * FROM ChamCong;

-- Kiểm tra dữ liệu trong bảng Luong
SELECT * FROM Luong;

-- Kiểm tra dữ liệu trong bảng TaiKhoan
SELECT * FROM TaiKhoan;

-- Kiểm tra dữ liệu trong bảng ThongBao
SELECT * FROM ThongBao;


delete from Luong
delete from ChamCong
drop table Luong

SELECT * FROM TaiKhoan
