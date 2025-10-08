CREATE DATABASE QLSinhVien;
GO

USE QLSinhVien;
GO
-- Điểm
IF OBJECT_ID('Diem', 'U') IS NOT NULL
    DROP TABLE Diem;
-- Đăng ký học phần
IF OBJECT_ID('DangKyHocPhan', 'U') IS NOT NULL
    DROP TABLE DangKyHocPhan;
-- Học phần
IF OBJECT_ID('HocPhan', 'U') IS NOT NULL
    DROP TABLE HocPhan;
-- Học kỳ
IF OBJECT_ID('HocKy', 'U') IS NOT NULL
    DROP TABLE HocKy;
-- Môn học
IF OBJECT_ID('MonHoc', 'U') IS NOT NULL
    DROP TABLE MonHoc;
-- Giảng viên
IF OBJECT_ID('GiangVien', 'U') IS NOT NULL
    DROP TABLE GiangVien;
-- Sinh viên
IF OBJECT_ID('SinhVien', 'U') IS NOT NULL
    DROP TABLE SinhVien;
-- Lớp
IF OBJECT_ID('Lop', 'U') IS NOT NULL
   DROP TABLE Lop;
-- Ngành
IF OBJECT_ID('Nganh', 'U') IS NOT NULL
    DROP TABLE Nganh;
-- Khoa
IF OBJECT_ID('Khoa', 'U') IS NOT NULL
    DROP TABLE Khoa;
-- Người dùng
IF OBJECT_ID('NguoiDung', 'U') IS NOT NULL
    DROP TABLE NguoiDung;
-- Loại người dùng
IF OBJECT_ID('LoaiNguoiDung', 'U') IS NOT NULL
    DROP TABLE LoaiNguoiDung;





-- Loại người dùng
CREATE TABLE LoaiNguoiDung (
    maLoai INT PRIMARY KEY IDENTITY(1,1),
    tenLoai NVARCHAR(100) NOT NULL UNIQUE
);

-- Người dùng
CREATE TABLE NguoiDung (
    maNguoiDung INT PRIMARY KEY IDENTITY(1,1),
    maLoai INT NOT NULL,
    tenNguoiDung NVARCHAR(255) NOT NULL,
    tenDangNhap VARCHAR(100) NOT NULL UNIQUE,
    matKhau VARCHAR(255) NOT NULL,
    FOREIGN KEY (maLoai) REFERENCES LoaiNguoiDung(maLoai)
);

-- Khoa
CREATE TABLE Khoa (
    maKhoa NVARCHAR(20) PRIMARY KEY,
    tenKhoa NVARCHAR(100) NOT NULL UNIQUE
);

-- Ngành
CREATE TABLE Nganh (
    maNganh NVARCHAR(20) PRIMARY KEY,
    tenNganh NVARCHAR(100) NOT NULL,
    maKhoa NVARCHAR(20) NOT NULL,
    FOREIGN KEY (maKhoa) REFERENCES Khoa(maKhoa)
);

-- Lớp
CREATE TABLE Lop (
    maLop NVARCHAR(20) PRIMARY KEY,
    tenLop NVARCHAR(50) NOT NULL,
    maNganh NVARCHAR(20) NOT NULL,
    FOREIGN KEY (maNganh) REFERENCES Nganh(maNganh)
);

-- Sinh viên
CREATE TABLE SinhVien (
    maSinhVien NVARCHAR(50) PRIMARY KEY,
    hoTen NVARCHAR(100) NOT NULL,
    ngaySinh DATE,
    gioiTinh NVARCHAR(10),
    email NVARCHAR(200),
    maLop NVARCHAR(20) NOT NULL,
    maNguoiDung INT UNIQUE,
    FOREIGN KEY (maNguoiDung) REFERENCES NguoiDung(maNguoiDung),
    FOREIGN KEY (maLop) REFERENCES Lop(maLop)
);

-- Giảng viên
CREATE TABLE GiangVien (
    maGiangVien INT PRIMARY KEY IDENTITY(1,1),
    hoTen NVARCHAR(100) NOT NULL,
    gioiTinh NVARCHAR(10),
    dienThoai NVARCHAR(20),
    email NVARCHAR(100),
    maKhoa NVARCHAR(20) NOT NULL,
    maNguoiDung INT UNIQUE,
    FOREIGN KEY (maNguoiDung) REFERENCES NguoiDung(maNguoiDung),
    FOREIGN KEY (maKhoa) REFERENCES Khoa(maKhoa)
);

-- Môn học
CREATE TABLE MonHoc (
    maMonHoc NVARCHAR(20) PRIMARY KEY,
    tenMonHoc NVARCHAR(100) NOT NULL,
    soTinChi INT NOT NULL CHECK (soTinChi > 0)
);

-- Học kỳ
CREATE TABLE HocKy (
    maHocKy INT PRIMARY KEY IDENTITY(1,1),
    tenHocKy NVARCHAR(50) NOT NULL,
    tenNamHoc NVARCHAR(50) NOT NULL
);

-- Học phần (môn + giảng viên + thời khóa biểu)
CREATE TABLE HocPhan (
    maHocPhan INT PRIMARY KEY IDENTITY(1,1),
    maMonHoc NVARCHAR(20) NOT NULL,
    maGiangVien INT NOT NULL,
	maHocKy INT NOT NULL,
    phongHoc NVARCHAR(50),
    thoiGian NVARCHAR(100), -- ví dụ: "Thứ 2, tiết 1-3"
    FOREIGN KEY (maMonHoc) REFERENCES MonHoc(maMonHoc),
	FOREIGN KEY (maHocKy) REFERENCES HocKy(maHocKy),
    FOREIGN KEY (maGiangVien) REFERENCES GiangVien(maGiangVien)
);

-- Đăng ký học phần
CREATE TABLE DangKyHocPhan (
    maDangKy INT PRIMARY KEY IDENTITY(1,1),
    maSinhVien NVARCHAR(50) NOT NULL,
    maHocPhan INT NOT NULL,
    FOREIGN KEY (maSinhVien) REFERENCES SinhVien(maSinhVien),
    FOREIGN KEY (maHocPhan) REFERENCES HocPhan(maHocPhan),
    UNIQUE (maSinhVien, maHocPhan) -- tránh đăng ký trùng
);

-- Điểm
CREATE TABLE Diem (
    maDiem INT PRIMARY KEY IDENTITY(1,1),
    maDangKy INT NOT NULL,
    diemQT DECIMAL(4,2) NULL,
    diemThi DECIMAL(4,2) NULL,
    diemTong AS ( (ISNULL(diemQT,0)*0.4 + ISNULL(diemThi,0)*0.6) ), -- auto tính
    diemRenLuyen INT NULL,
    FOREIGN KEY (maDangKy) REFERENCES DangKyHocPhan(maDangKy)
);
CREATE TABLE ThanhToanHocPhi (
    maThanhToan INT PRIMARY KEY IDENTITY(1,1),
    maSinhVien NVARCHAR(50) NOT NULL,
    maHocKy INT NOT NULL,
    ngayThanhToan DATETIME DEFAULT GETDATE(),
    UNIQUE(maSinhVien, maHocKy),
    FOREIGN KEY (maSinhVien) REFERENCES SinhVien(maSinhVien),
    FOREIGN KEY (maHocKy) REFERENCES HocKy(maHocKy)
	)

-- Loại người dùng
INSERT INTO LoaiNguoiDung (tenLoai) VALUES 
(N'Giáo vụ'), 
(N'Giảng viên'),
(N'Sinh viên');


-- Người dùng
INSERT INTO NguoiDung (maLoai, tenNguoiDung, tenDangNhap, matKhau) VALUES
(1, N'Lê Văn Đê', 'admin', '123'),
(2, N'Trần Thị B', 'gv01', '123'),
(2, N'Trần Văn C', 'gv02', '123'),
(3, N'Nguyễn Văn An', 'sv01', '123'),
(3, N'Lê Văn Lém', 'sv02', '123');



-- Khoa
INSERT INTO Khoa (maKhoa, tenKhoa) VALUES
('CNTT', N'Công nghệ thông tin'),
('KT', N'Kinh tế');

-- Ngành
INSERT INTO Nganh (maNganh, tenNganh, maKhoa) VALUES
('IT', N'CNTT', 'CNTT'),
('QTKD', N'QTKD', 'KT');

-- Lớp
INSERT INTO Lop (maLop, tenLop, maNganh) VALUES
('IT01', N'IT01', 'IT');

-- Sinh viên
INSERT INTO SinhVien (maSinhVien,hoTen, ngaySinh, gioiTinh, email, maLop, maNguoiDung) VALUES
('2251001',N'Nguyễn Văn An', '2003-05-20', N'Nam', '2251001an@gmail.com', 'IT01', 4),
('2251002',N'Lê Văn Lém', '2004-05-21', N'Nam', '2251002lem@gmail.com', 'IT01', 5);


-- Giảng viên
INSERT INTO GiangVien (hoTen, gioiTinh, dienThoai, email, maKhoa, maNguoiDung) VALUES
(N'Trần Thị B', N'Nữ', '0912345678', 'gvb@gmail.com', 'CNTT', 2),
(N'Trần Văn C', N'Nam', '0912345678', 'gvc@gmail.com', 'KT', 3);

-- Môn học
INSERT INTO MonHoc (maMonHoc, tenMonHoc, soTinChi) VALUES
('CSDL', N'Cơ sở dữ liệu', 3),
('LTW', N'Lập trình web', 4);

-- Học kỳ
INSERT INTO HocKy (tenHocKy, tenNamHoc) VALUES
(N'Học kỳ 1', N'2025-2026'),
(N'Học kỳ 2', N'2025-2026');


-- Học phần
INSERT INTO HocPhan (maMonHoc, maGiangVien,maHocKy, phongHoc, thoiGian) VALUES
('CSDL', 1,1, N'NB201', N'sáng thứ 2'),
('LTW', 1,1, N'NB202', N'chiều thứ 3');

-- Đăng ký học phần
INSERT INTO DangKyHocPhan (maSinhVien, maHocPhan) VALUES
('2251007', 1),
('2251007', 2);

-- Điểm
INSERT INTO Diem (maDangKy, diemQT, diemThi) VALUES
(9, 1, 2),
(10, 3, 4);

select * from DangKyHocPhan

