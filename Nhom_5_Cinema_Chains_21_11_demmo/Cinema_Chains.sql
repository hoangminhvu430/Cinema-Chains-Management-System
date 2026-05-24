CREATE DATABASE Cinema_Chains
go
use Cinema_Chains
go
set dateformat dmy


go

-- =======================
-- BẢNG NHÀ PHÂN PHỐI
-- =======================
CREATE TABLE NhaPhanPhoi (
    MaNPP INT PRIMARY KEY IDENTITY(1,1),
    PPID NVARCHAR(10) NOT NULL,  -- ID phân phối (ví dụ: PP001)
    TenNPP NVARCHAR(200) NOT NULL,
    DiaChi NVARCHAR(200),
    DienThoai NVARCHAR(20)
)
GO

-- =======================
-- BẢNG NHÀ CUNG CẤP
-- =======================
CREATE TABLE NhaCungCap (
    MaNCC INT PRIMARY KEY IDENTITY(1,1),
    CCID NVARCHAR(10) NOT NULL,  -- ID nhà cung cấp (ví dụ: CC001)
    TenNCC NVARCHAR(100) NOT NULL,
    DiaChi NVARCHAR(200),
    DienThoai NVARCHAR(20),
    Email NVARCHAR(100)
)
GO

-- =======================
-- BẢNG THỂ LOẠI
-- =======================
CREATE TABLE TheLoai (
    MaTheLoai INT PRIMARY KEY IDENTITY(1,1),
    TLID NVARCHAR(10) NOT NULL,  
    TenTheLoai NVARCHAR(100) NOT NULL
)
GO

-- =======================
-- BẢNG PHIM
-- =======================
CREATE TABLE Phim (
    MaPhim INT PRIMARY KEY IDENTITY(1,1),
    PMID NVARCHAR(10) NOT NULL,  -- ID phim (ví dụ: PM001)
    TenPhim NVARCHAR(200) NOT NULL,
    ThoiLuong INT, -- phút
    TrangThai NVARCHAR(50),
    HinhAnh NVARCHAR(100),
	DaoDien NVARCHAR(100),
	DienVien NVARCHAR(255)
)
GO

-- =======================
-- BẢNG LIÊN KẾT PHIM - THỂ LOẠI (N-N)
-- =======================
CREATE TABLE Phim_TheLoai (
    MaPhim INT NOT NULL FOREIGN KEY REFERENCES Phim(MaPhim),
    MaTheLoai INT NOT NULL FOREIGN KEY REFERENCES TheLoai(MaTheLoai),
    PRIMARY KEY (MaPhim, MaTheLoai)
)
go

-- =======================
-- BẢNG GIẤY PHÉP PHÁT HÀNH
-- =======================
CREATE TABLE GiayPhepPhatHanh (
    MaGiayPhep INT PRIMARY KEY IDENTITY(1,1),
    SoGiayPhep NVARCHAR(50) NOT NULL,
    NgayCap DATE,
    HanSuDung DATE,
    CoQuanCap NVARCHAR(100),
    MaPhim INT UNIQUE FOREIGN KEY REFERENCES Phim(MaPhim),
    MaNPP INT FOREIGN KEY REFERENCES NhaPhanPhoi(MaNPP)
)
GO

-- =======================
-- BẢNG RẠP
-- =======================
CREATE TABLE Rap (
    MaRap INT PRIMARY KEY IDENTITY(1,1),
    RPID NVARCHAR(10) NOT NULL, -- ID rạp
    TenRap NVARCHAR(200) NOT NULL,
    DiaChi NVARCHAR(200),
    DienThoai NVARCHAR(20)
)
GO

-- =======================
-- BẢNG PHÂN PHỐI PHIM CHO RẠP
-- =======================
CREATE TABLE PhanPhoiPhim (
    MaPhanPhoi INT PRIMARY KEY IDENTITY(1,1),
    MaPhim INT NOT NULL FOREIGN KEY REFERENCES Phim(MaPhim),
    MaRap INT NOT NULL FOREIGN KEY REFERENCES Rap(MaRap),
    NgayBatDau DATE NOT NULL,
    NgayKetThuc DATE NULL
)
GO

-- =======================
-- BẢNG NHÂN VIÊN
-- =======================
CREATE TABLE NhanVien (
    MaNV INT PRIMARY KEY IDENTITY(1,1),
    NVID NVARCHAR(10) NOT NULL, -- ID nhân viên
    HoTen NVARCHAR(100) NOT NULL,
    ChucVu NVARCHAR(50),
    DienThoai NVARCHAR(20),
	DiaChi NVARCHAR(200),
	CCCD NVARCHAR(20),
    Email NVARCHAR(100),
    MatKhau NVARCHAR(100),
    TrangThai NVARCHAR(50), ---- đang làm hoặc đã nghỉ việc
    MaRap INT FOREIGN KEY REFERENCES Rap(MaRap)
)


go
-- =======================
-- HỢP ĐỒNG LAO ĐỘNG
-- =======================
CREATE TABLE HopDong (
    MaHDLD INT PRIMARY KEY IDENTITY(1,1),
    HDID NVARCHAR(10) NOT NULL, -- ID hợp đồng
    MaNV INT NOT NULL FOREIGN KEY REFERENCES NhanVien(MaNV),
    LoaiHopDong NVARCHAR(100),
    NgayKy DATE NOT NULL,
    NgayHetHan DATE NULL,
    LuongCoBan DECIMAL(18,0) NOT NULL CHECK (LuongCoBan >= 0),
    PhuCap DECIMAL(18,0) DEFAULT 0,
    GhiChu NVARCHAR(255)
)
GO

-- =======================
-- BẢNG LƯƠNG NHÂN VIÊN
-- =======================
CREATE TABLE BangLuong (
    MaLuong INT PRIMARY KEY IDENTITY(1,1),
    BLID NVARCHAR(10) NOT NULL, -- ID bảng lương
    MaNV INT NOT NULL FOREIGN KEY REFERENCES NhanVien(MaNV),
	TongGioTangCa FLOAT,
	TongPhutTre INT,
	SoNgayCong INT NOT NULL,
    Thang INT NOT NULL CHECK (Thang BETWEEN 1 AND 12),
    Nam INT NOT NULL,
	TongSoGioLam FLOAT NOT NULL,
	LuongTong FLOAT NOT NULL
)
GO

-- =======================
-- BẢNG CHẤM CÔNG
-- =======================
CREATE TABLE ChamCong (
    MaCC INT PRIMARY KEY IDENTITY(1,1),
    CCID NVARCHAR(10) NOT NULL, -- ID chấm công
    MaNV INT NOT NULL FOREIGN KEY REFERENCES NhanVien(MaNV),
    Ngay DATE NOT NULL,
    TrangThai NVARCHAR(50) NOT NULL,
	CaLam NVARCHAR(50) NOT NULL,
	TongGioTangCa FLOAT,
	TongPhutTre INT
)
GO

-- =======================
-- BẢNG PHÒNG CHIẾU
-- =======================
CREATE TABLE PhongChieu (
    MaPhong INT PRIMARY KEY IDENTITY(1,1),
    PCID NVARCHAR(10) NOT NULL, -- ID phòng chiếu
    TenPhong NVARCHAR(50),
    SucChua INT,
    MaRap INT FOREIGN KEY REFERENCES Rap(MaRap)
)
GO

-- =======================
-- BẢNG GHẾ
-- =======================
CREATE TABLE Ghe (
    MaGhe INT PRIMARY KEY IDENTITY(1,1),
    GID NVARCHAR(10) NOT NULL, -- ID ghế
    MaPhong INT FOREIGN KEY REFERENCES PhongChieu(MaPhong),
    SoGhe NVARCHAR(10),
    TrangThai NVARCHAR(50)
)
GO

-- =======================
-- BẢNG LỊCH CHIẾU
-- =======================
CREATE TABLE LichChieu (
    MaLichChieu INT PRIMARY KEY IDENTITY(1,1),
    LCID NVARCHAR(10) NOT NULL, -- ID lịch chiếu
    MaPhim INT FOREIGN KEY REFERENCES Phim(MaPhim),
    MaPhong INT FOREIGN KEY REFERENCES PhongChieu(MaPhong),
    NgayChieu DATETIME,
    GioBatDau DATETIME,
    GioKetThuc DATETIME,
    TrangThai NVARCHAR(50),
    GiaVe DECIMAL(18,0)
)
GO

-- =======================
-- BẢNG MẶT HÀNG
-- =======================
CREATE TABLE MatHang (
    MaHang INT PRIMARY KEY IDENTITY(1,1),
    MHID NVARCHAR(10) NOT NULL, -- ID mặt hàng	
    TenHang NVARCHAR(100) NOT NULL,
    LoaiHang NVARCHAR(50) NOT NULL,
    DonVi NVARCHAR(50) NOT NULL,
    GiaNhap DECIMAL(18,0) NOT NULL CHECK (GiaNhap >= 0),
    GiaBan DECIMAL(18,0) NOT NULL CHECK (GiaBan >= 0),
    GhiChu NVARCHAR(200),
    HinhAnh NVARCHAR(100)
)
GO
ALTER TABLE MatHang
ADD TrangThai INT NOT NULL DEFAULT 1;
go
-- =======================
-- BẢNG COMBO
-- =======================
CREATE TABLE Combo (
    MaCombo INT PRIMARY KEY IDENTITY(1,1),
    CBID NVARCHAR(10) NOT NULL, -- ID combo
    TenCombo NVARCHAR(100) NOT NULL,
    Gia DECIMAL(18,0) NOT NULL CHECK (Gia >= 0),
    MoTa NVARCHAR(255) NULL,
    HinhAnh NVARCHAR(100),
    TrangThai BIT NOT NULL DEFAULT 1
)
GO


-- =======================
-- CHI TIẾT COMBO
-- =======================
CREATE TABLE ChiTietCombo (
    MaChiTietCombo INT PRIMARY KEY IDENTITY(1,1),
    MaCombo INT NOT NULL FOREIGN KEY REFERENCES Combo(MaCombo),
    MaHang INT NOT NULL FOREIGN KEY REFERENCES MatHang(MaHang),
    SoLuong INT NOT NULL CHECK (SoLuong >= 0),
    HinhAnh NVARCHAR(100)
)
GO

-- =======================
-- BẢNG KHO
-- =======================
CREATE TABLE Kho (
    MaKho INT PRIMARY KEY IDENTITY(1,1),
    KID NVARCHAR(10) NOT NULL, -- ID kho
	MaRap INT NOT NULL FOREIGN KEY REFERENCES Rap(MaRap),
    MaHang INT NOT NULL FOREIGN KEY REFERENCES MatHang(MaHang),
    SoLuongTon INT NOT NULL CHECK (SoLuongTon >= 0)
)
GO

-- =======================
-- BẢNG KHÁCH HÀNG
-- =======================
CREATE TABLE KhachHang (
    MaKH INT PRIMARY KEY IDENTITY(1,1),
    KHID NVARCHAR(10) NOT NULL, -- ID khách hàng
    HoTen NVARCHAR(100),
    GioiTinh NVARCHAR(10),
    DienThoai NVARCHAR(20),
    Email NVARCHAR(100),
	TRANGTHAI NVARCHAR(10),--0: là bình thường; 1: đã xóa
    DiemTichLuy INT DEFAULT 0
)
GO

-- =======================
-- HÓA ĐƠN VÉ
-- =======================
CREATE TABLE HoaDonVe (
    MaHDVe INT PRIMARY KEY IDENTITY(1,1),
    HDVID NVARCHAR(10) NOT NULL,
	MaLichChieu INT FOREIGN KEY REFERENCES LichChieu(MaLichChieu),
    MaKH INT FOREIGN KEY REFERENCES KhachHang(MaKH),
    MaNV INT FOREIGN KEY REFERENCES NhanVien(MaNV),
    NgayLap DATETIME DEFAULT GETDATE(),
    PhuongThucThanhToan NVARCHAR(50)
)
GO
ALTER TABLE HoaDonVe
ADD MaCombo INT NULL FOREIGN KEY REFERENCES Combo(MaCombo);
GO



-- =======================
-- CHI TIẾT HÓA ĐƠN VÉ
-- =======================
CREATE TABLE ChiTietHoaDonVe (
    MaCTVe INT PRIMARY KEY IDENTITY(1,1),
    CTVID NVARCHAR(10) NOT NULL, -- ID chi tiết vé
    MaHDVe INT FOREIGN KEY REFERENCES HoaDonVe(MaHDVe),
	Ghe NVARCHAR(10) NOT NULL,
)
GO

-- =======================
-- HÓA ĐƠN ĐỒ ĂN
-- =======================
CREATE TABLE HoaDonDoAn (
    MaHDDoAn INT PRIMARY KEY IDENTITY(1,1),
    HDDAID NVARCHAR(10) NOT NULL, -- ID hóa đơn đồ ăn
    MaKH INT FOREIGN KEY REFERENCES KhachHang(MaKH),
    MaNV INT FOREIGN KEY REFERENCES NhanVien(MaNV),
    NgayLap DATETIME DEFAULT GETDATE(),
    PhuongThucThanhToan NVARCHAR(50)
)
GO

-- =======================
-- CHI TIẾT HÓA ĐƠN MÓN ĂN LẺ
-- =======================
CREATE TABLE ChiTietHoaDonDoAn (
    MaCTDoAn INT PRIMARY KEY IDENTITY(1,1),
    CTDAID NVARCHAR(10) NOT NULL, -- ID chi tiết đồ ăn
    MaHDDoAn INT FOREIGN KEY REFERENCES HoaDonDoAn(MaHDDoAn),
    MaHang INT FOREIGN KEY REFERENCES MatHang(MaHang),
    SoLuong INT CHECK (SoLuong > 0)
)
GO

-- =======================
-- CHI TIẾT HÓA ĐƠN Combo
-- =======================

CREATE TABLE ChiTietHoaDonCombo (
    MaCTCombo INT PRIMARY KEY IDENTITY(1,1),
    CTCBID NVARCHAR(10) NOT NULL,
    MaHDDoAn INT NOT NULL FOREIGN KEY REFERENCES HoaDonDoAn(MaHDDoAn),
    MaCombo INT NOT NULL FOREIGN KEY REFERENCES Combo(MaCombo),
    SoLuong INT NOT NULL CHECK (SoLuong > 0)
)
GO

-- =======================
-- PHIẾU NHẬP HÀNG
-- =======================
CREATE TABLE PhieuNhap (
    MaPhieuNhap INT PRIMARY KEY IDENTITY(1,1),
    PNID NVARCHAR(10) NOT NULL, -- ID phiếu nhập
    NgayNhap DATETIME NOT NULL DEFAULT GETDATE(),
    MaNCC INT NOT NULL FOREIGN KEY REFERENCES NhaCungCap(MaNCC),
    MaNV INT NULL FOREIGN KEY REFERENCES NhanVien(MaNV),
	TrangThai NVARCHAR(10)-- 0 = Chưa nhập, 1 = Đã nhập
)
GO

-- =======================
-- CHI TIẾT PHIẾU NHẬP
-- =======================
CREATE TABLE ChiTietPhieuNhap (
    MaChiTietNhap INT PRIMARY KEY IDENTITY(1,1),
    CTPNID NVARCHAR(10) NOT NULL, -- ID chi tiết phiếu nhập
    MaPhieuNhap INT NOT NULL FOREIGN KEY REFERENCES PhieuNhap(MaPhieuNhap),
    MaHang INT NOT NULL FOREIGN KEY REFERENCES MatHang(MaHang),
    SoLuongNhap INT NOT NULL CHECK (SoLuongNhap > 0)
)
GO

-- =======================
-- KHUYẾN MÃI
-- =======================
CREATE TABLE KhuyenMai (
    MaKM INT PRIMARY KEY IDENTITY(1,1),
    KMID NVARCHAR(10) NOT NULL, -- ID khuyến mãi
    TieuDe NVARCHAR(200),
    MoTa NVARCHAR(500),
    PhanTramGiam DECIMAL(5,2),
    NgayBatDau DATE,
    NgayKetThuc DATE
)
GO


-- =======================
-- BẢNG ÁP DỤNG KHUYỂN MÃI CHO PHIM
-- =======================

CREATE TABLE KhuyenMai_Phim (
    MaKM INT NOT NULL FOREIGN KEY REFERENCES KhuyenMai(MaKM),
    MaPhim INT NOT NULL FOREIGN KEY REFERENCES Phim(MaPhim),
    PRIMARY KEY (MaKM, MaPhim)
)
go

-- =======================
-- DỮ LIỆU RẠP
-- =======================
INSERT INTO Rap (RPID, TenRap, DiaChi, DienThoai)
VALUES
('RP1', N'CGV Aeon Tân Phú Celadon', N'30 Bờ Bao Tân Thắng, P. Sơn Kỳ, Q. Tân Phú, TP. Hồ Chí Minh', N'02836202566'),
('RP2', N'CGV Vincom Đồng Khởi', N'70 Lê Thánh Tôn, P. Bến Nghé, Q.1, TP. Hồ Chí Minh', N'02838220333'),
('RP3', N'CGV Crescent Mall', N'Lầu 5, Crescent Mall, 101 Tôn Dật Tiên, Q.7, TP. Hồ Chí Minh', N'02854133333'),
('RP4', N'CGV Giga Mall Thủ Đức', N'Lầu 6, Giga Mall, 240-242 Phạm Văn Đồng, Thủ Đức, TP. Hồ Chí Minh', N'02837227999'),
('RP5', N'CGV Aeon Bình Tân', N'Lầu 3, Aeon Mall Bình Tân, 01 Đường số 17A, P. Bình Trị Đông B, Q. Bình Tân, TP. Hồ Chí Minh', N'02836201888'),
('RP6', N'CGV Vincom Nguyễn Chí Thanh', N'54A Nguyễn Chí Thanh, Q. Đống Đa, Hà Nội', N'02432066888'),
('RP7', N'CGV Tràng Tiền Plaza', N'24 Hai Bà Trưng, Q. Hoàn Kiếm, Hà Nội', N'02439383030'),
('RP8', N'CGV Times City', N'458 Minh Khai, Q. Hai Bà Trưng, Hà Nội', N'02432059999'),
('RP9', N'CGV Vincom Bắc Từ Liêm', N'234 Phạm Văn Đồng, Q. Bắc Từ Liêm, Hà Nội', N'02437678899'),
('RP10', N'CGV Vincom Đà Nẵng', N'910A Ngô Quyền, Q. Sơn Trà, Đà Nẵng', N'02363556789'),
('RP11', N'CGV Vincom Hạ Long', N'50 Hạ Long, P. Bãi Cháy, TP. Hạ Long, Quảng Ninh', N'02033829999'),
('RP12', N'CGV Vincom Huế', N'50A Hùng Vương, TP. Huế', N'02343939888'),
('RP13', N'CGV Lotte Nha Trang', N'58 Trần Phú, TP. Nha Trang, Khánh Hòa', N'02583821888'),
('RP14', N'CGV Vincom Cần Thơ', N'209 Đường 30/4, P. Xuân Khánh, Q. Ninh Kiều, TP. Cần Thơ', N'02923789999'),
('RP15', N'CGV Vincom Biên Hòa', N'1096 Phạm Văn Thuận, TP. Biên Hòa, Đồng Nai', N'02513911888');
GO


-- =======================
-- DỮ LIỆU MẪU PHÒNG CHIẾU
-- =======================

-- Rạp 1
INSERT INTO PhongChieu (PCID, TenPhong, SucChua, MaRap)
VALUES
('PC01', N'Phòng 1', 85, 1),
('PC02', N'Phòng 2', 90, 1),
('PC03', N'Phòng 3', 80, 1),
('PC04', N'Phòng 4', 95, 1),
('PC05', N'Phòng 5', 88, 1);

-- Rạp 2
INSERT INTO PhongChieu (PCID, TenPhong, SucChua, MaRap)
VALUES
('PC06', N'Phòng 1', 82, 2),
('PC07', N'Phòng 2', 91, 2),
('PC08', N'Phòng 3', 87, 2),
('PC09', N'Phòng 4', 100, 2),
('PC10', N'Phòng 5', 89, 2);

-- Rạp 3
INSERT INTO PhongChieu (PCID, TenPhong, SucChua, MaRap)
VALUES
('PC11', N'Phòng 1', 80, 3),
('PC12', N'Phòng 2', 93, 3),
('PC13', N'Phòng 3', 86, 3),
('PC14', N'Phòng 4', 90, 3),
('PC15', N'Phòng 5', 97, 3);
GO


-- =======================
-- DỮ LIỆU BẢNG NHÂN VIÊN
-- =======================
INSERT INTO NhanVien 
    (NVID, HoTen, ChucVu, DienThoai, DiaChi, CCCD, Email, MatKhau, TrangThai, MaRap)
VALUES
-- Rạp 1: CGV Vincom Đồng Khởi
('NV01', N'Nguyễn Thị Lan', N'Nhân viên bán vé', '0901000001', N'12 Lý Tự Trọng, Q.1, TP.HCM', '079123456001', 'nguyenthilan@gmail.com', '@Cgv1234', N'Đang làm', 1),
('NV02', N'Phạm Văn Quốc', N'Nhân viên bán vé', '0901000002', N'45 Nguyễn Huệ, Q.1, TP.HCM', '079123456002', 'phamvanquoc@gmail.com', '@Cgv1234', N'Đang làm', 1),
('NV03', N'Trần Văn Nam', N'Nhân viên bán đồ ăn', '0901000003', N'22 Pasteur, Q.1, TP.HCM', '079123456003', 'tranvannam@gmail.com', '@Cgv1234', N'Đang làm', 1),
('NV04', N'Lê Thị Mỹ Dung', N'Nhân viên bán đồ ăn', '0901000004', N'37 Nguyễn Thái Học, Q.1, TP.HCM', '079123456004', 'lethimydung@gmail.com', '@Cgv1234', N'Đang làm', 1),
('NV05', N'Lê Hồng Phúc', N'Nhân viên kho', '0901000005', N'89 Cách Mạng Tháng 8, Q.3, TP.HCM', '079123456005', 'lehongphuc@gmail.com', '@Cgv1234', N'Đang làm', 1),
('NV06', N'Nguyễn Tuấn Anh', N'Nhân viên kho', '0901000006', N'14 Hai Bà Trưng, Q.1, TP.HCM', '079123456006', 'nguyentuananh@gmail.com', '@Cgv1234', N'Đang làm', 1),
('NV07', N'Phạm Thu Hà', N'Kế toán', '0901000007', N'78 Lê Lợi, Q.1, TP.HCM', '079123456007', 'phamthuha@gmail.com', '@Cgv1234', N'Đang làm', 1),
('NV08', N'Bùi Minh Châu', N'Kế toán', '0901000008', N'23 Trương Định, Q.3, TP.HCM', '079123456008', 'buiminhchau@gmail.com', '@Cgv1234', N'Đang làm', 1),

-- Rạp 2: CGV Aeon Tân Phú
('NV09', N'Ngô Minh Tâm', N'Nhân viên bán vé', '0902000001', N'30 Độc Lập, Q.Tân Phú, TP.HCM', '079223456001', 'ngominhtam@gmail.com', '@Cgv1234', N'Đang làm', 2),
('NV10', N'Đặng Thị Cẩm Tú', N'Nhân viên bán vé', '0902000002', N'14 Lũy Bán Bích, Q.Tân Phú, TP.HCM', '079223456002', 'dangthicamtu@gmail.com', '@Cgv1234', N'Đang làm', 2),
('NV11', N'Đặng Quốc Huy', N'Nhân viên bán đồ ăn', '0902000003', N'77 Thoại Ngọc Hầu, Q.Tân Phú, TP.HCM', '079223456003', 'dangquochuy@gmail.com', '@Cgv1234', N'Đang làm', 2),
('NV12', N'Trịnh Mỹ Hạnh', N'Nhân viên bán đồ ăn', '0902000004', N'9 Âu Cơ, Q.Tân Phú, TP.HCM', '079223456004', 'trinhmyhanh@gmail.com', '@Cgv1234', N'Đang làm', 2),
('NV13', N'Lý Thị Hoa', N'Nhân viên kho', '0902000005', N'115 Hòa Bình, Q.Tân Phú, TP.HCM', '079223456005', 'lythihoa@gmail.com', '@Cgv1234', N'Đang làm', 2),
('NV14', N'Võ Đức Thịnh', N'Nhân viên kho', '0902000006', N'42 Lê Trọng Tấn, Q.Tân Phú, TP.HCM', '079223456006', 'voducthinh@gmail.com', '@Cgv1234', N'Đang làm', 2),
('NV15', N'Phan Anh Tuấn', N'Kế toán', '0902000007', N'71 Tây Thạnh, Q.Tân Phú, TP.HCM', '079223456007', 'phananhtuan@gmail.com', '@Cgv1234', N'Đang làm', 2),
('NV16', N'Lê Bảo Nhi', N'Kế toán', '0902000008', N'56 Trường Chinh, Q.Tân Phú, TP.HCM', '079223456008', 'lebaonhi@gmail.com', '@Cgv1234', N'Đang làm', 2),

-- Rạp 3: CGV Crescent Mall
('NV17', N'Võ Nhật Quang', N'Nhân viên bán vé', '0903000001', N'101 Nguyễn Văn Linh, Q.7, TP.HCM', '079323456001', 'vonhatquang@gmail.com', '@Cgv1234', N'Đang làm', 3),
('NV18', N'Nguyễn Thị Kim Oanh', N'Nhân viên bán vé', '0903000002', N'12 Tôn Dật Tiên, Q.7, TP.HCM', '079323456002', 'nguyenthikimoanh@gmail.com', '@Cgv1234', N'Đang làm', 3),
('NV19', N'Trần Thị Diễm', N'Nhân viên bán đồ ăn', '0903000003', N'25 Nguyễn Lương Bằng, Q.7, TP.HCM', '079323456003', 'tranthidiem@gmail.com', '@Cgv1234', N'Đang làm', 3),
('NV20', N'Lê Trung Tín', N'Nhân viên bán đồ ăn', '0903000004', N'88 Nguyễn Thị Thập, Q.7, TP.HCM', '079323456004', 'letrungtin@gmail.com', '@Cgv1234', N'Đang làm', 3),
('NV21', N'Nguyễn Hoàng Hải', N'Nhân viên kho', '0903000005', N'15 Huỳnh Tấn Phát, Q.7, TP.HCM', '079323456005', 'nguyenhoanghai@gmail.com', '@Cgv1234', N'Đang làm', 3),
('NV22', N'Phạm Gia Lộc', N'Nhân viên kho', '0903000006', N'6 Lê Văn Lương, Q.7, TP.HCM', '079323456006', 'phamgialoc@gmail.com', '@Cgv1234', N'Đang làm', 3),
('NV23', N'Đoàn Mỹ Linh', N'Kế toán', '0903000007', N'99 Trần Trọng Cung, Q.7, TP.HCM', '079323456007', 'doanmylinh@gmail.com', '@Cgv1234', N'Đang làm', 3),
('NV24', N'Nguyễn Bảo Trân', N'Kế toán', '0903000008', N'8 Nguyễn Văn Linh, Q.7, TP.HCM', '079323456008', 'nguyenbaotran@gmail.com', '@Cgv1234', N'Đang làm', 3);
GO




-- ===========================================
-- Dữ liệu cho bảng NhaPhanPhoi
-- ===========================================
INSERT INTO NhaPhanPhoi (PPID, TenNPP, DiaChi, DienThoai)
VALUES
('PP01', N'CJ Entertainment', N'Quận 1, TP.HCM', N'0901123456'),
('PP02', N'Galaxy Distribution', N'Quận 3, TP.HCM', N'0902456789'),
('PP03', N'BHD Distribution', N'Quận Bình Thạnh, TP.HCM', N'0903344556'),
('PP04', N'CGV Pictures', N'Quận 1, TP.HCM', N'0905566778'),
('PP05', N'Lotte Entertainment', N'Quận 7, TP.HCM', N'0906677889'),
('PP06', N'Sony Pictures Vietnam', N'Quận 3, TP.HCM', N'0907788990'),
('PP07', N'Universal VN', N'Hà Nội', N'0911223344'),
('PP08', N'Warner Bros VN', N'Hà Nội', N'0912333445'),
('PP09', N'Netflix VN', N'TP.Thủ Đức', N'0909998888'),
('PP10', N'Toei Animation VN', N'Hà Nội', N'0914666777');
GO


-- ===========================================
-- DỮ LIỆU MẪU BẢNG PHIM
-- ===========================================

INSERT INTO Phim (PMID, TenPhim, ThoiLuong, TrangThai, HinhAnh, DaoDien, DienVien)
VALUES
-- ====== 1–10 ======
('PM001', N'Inception', 148, NULL, N'inception.jpg', N'Christopher Nolan', N'Leonardo DiCaprio, Joseph Gordon-Levitt'),
('PM002', N'Titanic', 195, NULL, N'titanic.jpg', N'James Cameron', N'Leonardo DiCaprio, Kate Winslet'),
('PM003', N'The Matrix', 136, NULL, N'matrix.jpg', N'Lana Wachowski', N'Keanu Reeves, Carrie-Anne Moss'),
('PM004', N'Avatar', 162, NULL, N'avatar.jpg', N'James Cameron', N'Sam Worthington, Zoe Saldana'),
('PM005', N'The Dark Knight', 152, NULL, N'darkknight.jpg', N'Christopher Nolan', N'Christian Bale, Heath Ledger'),
('PM006', N'Interstellar', 169, NULL, N'interstellar.jpg', N'Christopher Nolan', N'Matthew McConaughey, Anne Hathaway'),
('PM007', N'Parasite', 132, NULL, N'parasite.jpg', N'Bong Joon-ho', N'Song Kang-ho, Choi Woo-shik'),
('PM008', N'Joker', 122, NULL, N'joker.jpg', N'Todd Phillips', N'Joaquin Phoenix, Robert De Niro'),
('PM009', N'Dune', 155, NULL, N'dune.jpg', N'Denis Villeneuve', N'Timothée Chalamet, Zendaya'),
('PM010', N'Oppenheimer', 180, NULL, N'oppenheimer.jpg', N'Christopher Nolan', N'Cillian Murphy, Emily Blunt'),

-- ====== 11–20 ======
('PM011', N'Spider-Man: No Way Home', 148, NULL, N'spiderman.jpg', N'Jon Watts', N'Tom Holland, Zendaya'),
('PM012', N'Frozen II', 103, NULL, N'frozen2.jpg', N'Chris Buck', N'Idina Menzel, Kristen Bell'),
('PM013', N'Minions: The Rise of Gru', 87, NULL, N'minions2.jpg', N'Kyle Balda', N'Steve Carell, Pierre Coffin'),
('PM014', N'Inside Out', 95, NULL, N'insideout.jpg', N'Pete Docter', N'Amy Poehler, Phyllis Smith'),
('PM015', N'The Lion King', 118, NULL, N'lionking.jpg', N'Jon Favreau', N'Donald Glover, Beyoncé'),
('PM016', N'Train to Busan', 118, NULL, N'traintobusan.jpg', N'Yeon Sang-ho', N'Gong Yoo, Ma Dong-seok'),
('PM017', N'Your Name', 112, NULL, N'yourname.jpg', N'Makoto Shinkai', N'Ryunosuke Kamiki, Mone Kamishiraishi'),
('PM018', N'Spirited Away', 125, NULL, N'spiritedaway.jpg', N'Hayao Miyazaki', N'Rumi Hiiragi, Miyu Irino'),
('PM019', N'Detective Conan: The Movie', 110, NULL, N'conan.jpg', N'Yuzuru Tachikawa', N'Minami Takayama, Wakana Yamazaki'),
('PM020', N'Dragon Ball Super: Broly', 100, NULL, N'broly.jpg', N'Tatsuya Nagamine', N'Masako Nozawa, Ryō Horikawa'),

-- ====== 21–30 ======
('PM021', N'The Flash', 144, NULL, N'flash.jpg', N'Andy Muschietti', N'Ezra Miller, Michael Keaton'),
('PM022', N'Guardians of the Galaxy 3', 150, NULL, N'gotg3.jpg', N'James Gunn', N'Chris Pratt, Zoe Saldana'),
('PM023', N'Black Panther: Wakanda Forever', 161, NULL, N'wakanda.jpg', N'Ryan Coogler', N'Letitia Wright, Danai Gurira'),
('PM024', N'Sonic the Hedgehog 2', 122, NULL, N'sonic2.jpg', N'Jeff Fowler', N'Ben Schwartz, Idris Elba'),
('PM025', N'Toy Story 5', 105, NULL, N'toystory5.jpg', N'Josh Cooley', N'Tom Hanks, Tim Allen'),
('PM026', N'The Batman', 176, NULL, N'thebatman.jpg', N'Matt Reeves', N'Robert Pattinson, Zoë Kravitz'),
('PM027', N'Fast X', 142, NULL, N'fastx.jpg', N'Louis Leterrier', N'Vin Diesel, Jason Momoa'),
('PM028', N'Elemental', 110, NULL, N'elemental.jpg', N'Peter Sohn', N'Leah Lewis, Mamoudou Athie'),
('PM029', N'Suzume no Tojimari', 121, NULL, N'suzume.jpg', N'Makoto Shinkai', N'Nanoka Hara, Hokuto Matsumura'),
('PM030', N'Demons Slayer: Mugen Train', 117, NULL, N'mugentrain.jpg', N'Haruo Sotozaki', N'Natsuki Hanae, Akari Kito');
GO



-- ===========================================
-- Dữ liệu cho bảng GiayPhepPhatHanh
-- ===========================================

INSERT INTO GiayPhepPhatHanh (SoGiayPhep, NgayCap, HanSuDung, CoQuanCap, MaPhim, MaNPP)
VALUES
(N'GP001', '2023-01-10', '2028-01-10', N'Cục Điện Ảnh Việt Nam', 1, 1),
(N'GP002', '2023-02-15', '2028-02-15', N'Cục Điện Ảnh Việt Nam', 2, 2),
(N'GP003', '2023-03-12', '2028-03-12', N'Cục Điện Ảnh Việt Nam', 3, 3),
(N'GP004', '2023-04-05', '2028-04-05', N'Cục Điện Ảnh Việt Nam', 4, 4),
(N'GP005', '2023-05-22', '2028-05-22', N'Cục Điện Ảnh Việt Nam', 5, 5),
(N'GP006', '2023-06-18', '2028-06-18', N'Cục Điện Ảnh Việt Nam', 6, 1),
(N'GP007', '2023-07-01', '2028-07-01', N'Cục Điện Ảnh Việt Nam', 7, 2),
(N'GP008', '2023-07-15', '2028-07-15', N'Cục Điện Ảnh Việt Nam', 8, 3),
(N'GP009', '2023-08-05', '2028-08-05', N'Cục Điện Ảnh Việt Nam', 9, 4),
(N'GP010', '2023-08-25', '2028-08-25', N'Cục Điện Ảnh Việt Nam', 10, 5),

(N'GP011', '2023-09-10', '2028-09-10', N'Cục Điện Ảnh Việt Nam', 11, 6),
(N'GP012', '2023-09-20', '2028-09-20', N'Cục Điện Ảnh Việt Nam', 12, 7),
(N'GP013', '2023-10-05', '2028-10-05', N'Cục Điện Ảnh Việt Nam', 13, 8),
(N'GP014', '2023-10-18', '2028-10-18', N'Cục Điện Ảnh Việt Nam', 14, 9),
(N'GP015', '2023-11-02', '2028-11-02', N'Cục Điện Ảnh Việt Nam', 15, 10),

(N'GP016', '2023-11-25', '2028-11-25', N'Cục Điện Ảnh Việt Nam', 16, 1),
(N'GP017', '2023-12-10', '2028-12-10', N'Cục Điện Ảnh Việt Nam', 17, 10),
(N'GP018', '2023-12-20', '2028-12-20', N'Cục Điện Ảnh Việt Nam', 18, 10),
(N'GP019', '2024-01-05', '2029-01-05', N'Cục Điện Ảnh Việt Nam', 19, 10),
(N'GP020', '2024-01-25', '2029-01-25', N'Cục Điện Ảnh Việt Nam', 20, 10),

(N'GP021', '2024-02-10', '2029-02-10', N'Cục Điện Ảnh Việt Nam', 21, 8),
(N'GP022', '2024-03-01', '2029-03-01', N'Cục Điện Ảnh Việt Nam', 22, 6),
(N'GP023', '2024-03-20', '2029-03-20', N'Cục Điện Ảnh Việt Nam', 23, 5),
(N'GP024', '2024-04-10', '2029-04-10', N'Cục Điện Ảnh Việt Nam', 24, 7),
(N'GP025', '2024-05-01', '2029-05-01', N'Cục Điện Ảnh Việt Nam', 25, 9),

(N'GP026', '2024-05-25', '2029-05-25', N'Cục Điện Ảnh Việt Nam', 26, 4),
(N'GP027', '2024-06-10', '2029-06-10', N'Cục Điện Ảnh Việt Nam', 27, 3),
(N'GP028', '2024-06-25', '2029-06-25', N'Cục Điện Ảnh Việt Nam', 28, 9),
(N'GP029', '2024-07-10', '2029-07-10', N'Cục Điện Ảnh Việt Nam', 29, 10),
(N'GP030', '2024-07-25', '2029-07-25', N'Cục Điện Ảnh Việt Nam', 30, 10)
GO


-- ===============================
-- DỮ LIỆU CHO BẢNG MatHang
-- ===============================

INSERT INTO MatHang (MHID, TenHang, LoaiHang, DonVi, GiaNhap, GiaBan, GhiChu)
VALUES
-- BẮP RANG
('MH001', N'Bắp rang bơ', N'Bắp rang', N'Phần', 30000, 45000, N'Phần nhỏ, 1 người ăn'),
('MH002', N'Bắp rang matcha', N'Bắp rang', N'Phần', 50000, 60000, N'Phần lớn, 2 người ăn'),
('MH003', N'Bắp caramel', N'Bắp rang', N'Phần', 50000, 65000, N'Vị ngọt caramel'),
('MH004', N'Bắp phô mai', N'Bắp rang', N'Phần', 50000, 65000, N'Vị phô mai mặn mặn béo béo'),
('MH005', N'Bắp rang vị socola', N'Bắp rang', N'Phần', 50000, 65000, N'Vị mới đặc biệt'),

-- NƯỚC UỐNG
('MH006', N'Coca-Cola ly 500ml', N'Nước uống', N'Lon', 25000, 30000, N'Coca rót ly'),
('MH007', N'Pepsi ly 500ml', N'Nước uống', N'Lon', 25000, 30000, N'Pepsi rót ly'),
('MH008', N'Sprite ly 500ml', N'Nước uống', N'Lon', 25000, 30000, N'Sprite rót ly'),
('MH009', N'Nước suối Aquafina 500ml', N'Nước uống', N'Chai', 17000, 20000, N'Chai đóng sẵn'),
('MH010', N'Nước ép cam', N'Nước uống', N'Lon', 28000, 35000, N'Nước trái cây tự nhiên'),
('MH011', N'Nước trái cây tổng hợp', N'Nước uống', N'Lon', 28000, 35000, N'Nước trái cây mix nhiều vị'),

-- SNACK
('MH012', N'Khoai tây chiên', N'Snack', N'Phần', 30000, 40000, N'Chiên sẵn, ăn nóng'),
('MH013', N'Xúc xích nướng', N'Snack', N'Phần', 35000, 45000, N'Bán nóng'),
('MH014', N'Bánh ngọt mini', N'Snack', N'Phần', 20000, 35000, N'Dành cho trẻ nhỏ'),

-- TRÁI CÂY
('MH015', N'Trái cây cắt sẵn', N'Trái cây', N'Hộp', 30000, 40000, N'Gồm dưa hấu, táo, thơm'),
('MH016', N'Nho Mỹ hộp nhỏ', N'Trái cây', N'Hộp', 36000, 45000, N'Nho tươi'),
('MH017', N'Dưa lưới cắt lát', N'Trái cây', N'Hộp', 30000, 40000, N'Tráng miệng thanh mát'),

-- VẬT TƯ
('MH018', N'Hộp nhựa đựng đồ ăn', N'Vật tư', N'Cái', 2500, 0, N'Dụng cụ đóng gói'),
('MH019', N'Cốc giấy 500ml', N'Vật tư', N'Cái', 1200, 0, N'Dùng cho nước uống mang đi'),
('MH020', N'Ống hút', N'Vật tư', N'Cái', 200, 0, N'Phụ kiện nước uống')
GO


-- =======================
-- DỮ LIỆU CHO BẢNG Combo
-- =======================

INSERT INTO Combo (CBID, TenCombo, Gia, MoTa, HinhAnh)
VALUES
('CB01', N'Combo 1: Bắp rang bơ + Nước ngọt', 70000, N'Dành cho 1 người', '662666.png'),
('CB02', N'Combo 2: 2 Bắp matcha + 2 Nước ngọt', 110000, N'Dành cho 2 người', '662727.png'),
('CB03', N'Combo 3: Bắp matcha + Nước ép + Trái cây', 125000, N'Combo thêm nước ép và trái cây tươi', '662727.png'),
('CB04', N'Combo 4: Snack + Nước ngọt', 70000, N'Combo snack giòn rụm', '662727.png'),
('CB05', N'Combo 5: Bắp caramel + Nước ép + Snack', 140000, N'Dành cho nhóm bạn', '662666.png')
GO



-- =======================
-- DỮ LIỆU CHI TIẾT COMBO
-- =======================
INSERT INTO ChiTietCombo (MaCombo, MaHang, SoLuong)
VALUES
(1, 1, 1),   
(1, 6, 1),   

(2, 2, 2),   
(2, 7, 2),  

(3, 2, 1),  
(3, 10, 1),
(3, 14, 1), 

(4, 12, 1), 
(4, 6, 1), 

(5, 3, 1),  
(5, 10, 1), 
(5, 12, 1)
GO
select * from ChiTietCombo
-- =======================
-- DỮ LIỆU CHO BẢNG NhaCungCap
-- =======================

INSERT INTO NhaCungCap (CCID, TenNCC, DiaChi, DienThoai, Email)
VALUES
('CC01', N'Công ty TNHH Thực phẩm Ngô Vàng', N'123 Nguyễn Văn Cừ, Quận 5, TP.HCM', N'0908123456', N'ngovang@gmail.com'),
('CC02', N'Công ty Cổ phần Nước giải khát Sài Gòn Chill', N'45 Trần Hưng Đạo, Quận 1, TP.HCM', N'0909456789', N'chilldrinks@gmail.com'),
('CC03', N'Công ty TNHH Trái cây Miền Nhiệt Đới', N'89 Phạm Văn Đồng, TP. Thủ Đức, TP.HCM', N'0912345678', N'traicaymiennhietdoi@gmail.com'),
('CC04', N'Công ty TNHH Nhựa An Phát', N'15 Lý Thường Kiệt, Quận Tân Bình, TP.HCM', N'0934567890', N'anphatplastic@gmail.com'),
('CC05', N'Công ty Cổ phần Bao bì Giấy Việt Hưng', N'27 Lê Văn Quới, Quận Bình Tân, TP.HCM', N'0945678901', N'giayviethung@gmail.com'),
('CC06', N'Công ty TNHH Snack Việt', N'68 Nguyễn Thị Minh Khai, Quận 3, TP.HCM', N'0978123999', N'snackviet@gmail.com')
GO


INSERT INTO PhieuNhap (PNID, NgayNhap, MaNCC, MaNV, TrangThai)
VALUES
-- === NV05 - Lê Hồng Phúc (Rạp 1) ===
('PN001', '01/09/2025', 1, 5, N'0'),
('PN002', '03/09/2025', 2, 5, N'0'),
('PN003', '05/09/2025', 3, 5, N'0'),
('PN004', '07/09/2025', 4, 5, N'0'),
('PN005', '09/09/2025', 5, 5, N'0'),

-- === NV06 - Nguyễn Tuấn Anh (Rạp 1) ===
('PN006', '10/09/2025', 1, 6, N'0'),
('PN007', '12/09/2025', 2, 6, N'0'),
('PN008', '15/09/2025', 3, 6, N'0'),
('PN009', '18/09/2025', 4, 6, N'0'),
('PN010', '20/09/2025', 5, 6, N'0'),

-- === NV13 - Lý Thị Hoa (Rạp 2) ===
('PN011', '21/09/2025', 1, 13, N'0'),
('PN012', '23/09/2025', 2, 13, N'0'),
('PN013', '25/09/2025', 3, 13, N'0'),
('PN014', '27/09/2025', 4, 13, N'0'),
('PN015', '29/09/2025', 5, 13, N'0'),

-- === NV14 - Võ Đức Thịnh (Rạp 2) ===
('PN016', '30/09/2025', 1, 14, N'1'),
('PN017', '02/10/2025', 2, 14, N'1'),
('PN018', '04/10/2025', 3, 14, N'1'),
('PN019', '06/10/2025', 4, 14, N'1'),
('PN020', '08/10/2025', 5, 14, N'0'),

-- === NV21 - Nguyễn Hoàng Hải (Rạp 3) ===
('PN021', '09/10/2025', 1, 21, N'0'),
('PN022', '11/10/2025', 2, 21, N'0'),
('PN023', '13/10/2025', 3, 21, N'0'),
('PN024', '15/10/2025', 4, 21, N'0'),
('PN025', '17/10/2025', 5, 21, N'0'),

-- === NV22 - Phạm Gia Lộc (Rạp 3) ===
('PN026', '18/10/2025', 1, 22, N'0'),
('PN027', '20/10/2025', 2, 22, N'0'),
('PN028', '22/10/2025', 3, 22, N'0'),
('PN029', '24/10/2025', 4, 22, N'0'),
('PN030', '26/10/2025', 5, 22, N'0')
GO


-- =======================
-- DỮ LIỆU MẪU CHI TIẾT PHIẾU NHẬP
-- =======================
INSERT INTO ChiTietPhieuNhap (CTPNID, MaPhieuNhap, MaHang, SoLuongNhap)
VALUES
-- PN016 - Nhập hàng từ NCC1
('CTPN001', 16, 1, 50),
('CTPN002', 16, 2, 30),
('CTPN003', 16, 3, 20),

-- PN017 - Nhập hàng từ NCC2
('CTPN004', 17, 4, 40),
('CTPN005', 17, 5, 25),
('CTPN006', 17, 6, 60),

-- PN018 - Nhập hàng từ NCC3
('CTPN007', 18, 7, 10),
('CTPN008', 18, 8, 15),

-- PN019 - Nhập hàng từ NCC4
('CTPN009', 19, 2, 35),
('CTPN010', 19, 3, 45),
('CTPN011', 19, 5, 20),

-- PN020 - Nhập hàng từ NCC5
('CTPN012', 20, 1, 55),
('CTPN013', 20, 4, 30),
('CTPN014', 20, 6, 25);
GO

-- =======================
-- DỮ LIỆU MẪU BẢNG KHO 
-- =======================
INSERT INTO Kho (KID, MaRap, MaHang, SoLuongTon)
VALUES
('K001', 2, 1, 105),  
('K002', 2, 2, 65),   
('K003', 2, 3, 65),  
('K004', 2, 4, 70), 
('K005', 2, 5, 45),  
('K006', 2, 6, 85),  
('K007', 2, 7, 10),  
-- BẮP RANG
('K001', 1, 1, 120), -- Bắp rang bơ
('K002', 1, 2, 90),  -- Bắp rang matcha
('K003', 1, 3, 100), -- Bắp caramel
('K004', 1, 4, 80),  -- Bắp phô mai
('K005', 1, 5, 60),  -- Bắp rang vị socola

-- NƯỚC UỐNG
('K006', 1, 6, 200), -- Coca-Cola
('K007', 1, 7, 180), -- Pepsi
('K009', 1, 9, 220), -- Nước suối
('K010', 1, 10, 140),-- Nước ép cam
('K011', 1, 11, 130),-- Nước trái cây tổng hợp

-- SNACK
('K012', 1, 12, 90), -- Khoai tây chiên
('K013', 1, 13, 70), -- Xúc xích nướng
('K014', 1, 14, 100),-- Bánh ngọt mini

-- TRÁI CÂY
('K015', 1, 15, 50), -- Trái cây cắt sẵn
('K016', 1, 16, 40), -- Nho Mỹ hộp nhỏ
('K017', 1, 17, 45), -- Dưa lưới cắt lát

-- VẬT TƯ
('K018', 1, 18, 500), -- Hộp nhựa đựng đồ ăn
('K019', 1, 19, 1000),-- Cốc giấy
('K020', 1, 20, 1500) -- Ống hút
GO


INSERT INTO TheLoai (TLID, TenTheLoai) VALUES
('HĐ', N'Hành động'),
('HH', N'Hài hước'),
('TC', N'Tình cảm'),
('KD', N'Kinh dị'),
('VT', N'Viễn tưởng'),
('HHH', N'Hoạt hình'),
('TL', N'Tâm lý'),
('TP', N'Tội phạm'),
('PL', N'Phiêu lưu'),
('KHV', N'Khoa học viễn tưởng'),
('CT', N'Chiến tranh'),
('CTG', N'Cổ trang'),
('LR', N'Lãng mạn'),
('GD', N'Gia đình'),
('AN', N'Âm nhạc'),
('KA', N'Kỳ ảo'),
('TLU', N'Tài liệu'),
('TT', N'Trinh thám'),
('KT', N'Kịch tính'),
('GG', N'Giật gân'),
('GT', N'Giả tưởng'),
('TTT', N'Thần thoại'),
('TE', N'Trẻ em'),
('SAH', N'Siêu anh hùng'),
('VTU', N'Võ thuật'),
('KĐ', N'Kinh điển'),
('PN', N'Phim ngắn'),
('TS', N'Thể thao')
GO


-- ============================
-- DỮ LIỆU MẪU CHO BẢNG PHIM_THELOAI
-- ============================
INSERT INTO Phim_TheLoai (MaPhim, MaTheLoai)
VALUES
-- 1. Inception
(1, 1), (1, 5), (1, 10), (1, 7),
-- 2. Titanic
(2, 3), (2, 7), (2, 13),
-- 3. The Matrix
(3, 1), (3, 5), (3, 10),
-- 4. Avatar
(4, 1), (4, 5), (4, 9), (4, 16),
-- 5. The Dark Knight
(5, 1), (5, 8), (5, 24), (5, 19),
-- 6. Interstellar
(6, 5), (6, 7), (6, 10),
-- 7. Parasite
(7, 7), (7, 19), (7, 8),
-- 8. Joker
(8, 7), (8, 19), (8, 8),
-- 9. Dune
(9, 1), (9, 5), (9, 10), (9, 16),
-- 10. Oppenheimer
(10, 7), (10, 11), (10, 19),

-- 11. Spider-Man: No Way Home
(11, 1), (11, 5), (11, 10), (11, 24),
-- 12. Frozen II
(12, 6), (12, 9), (12, 14), (12, 16), (12, 23),
-- 13. Minions: The Rise of Gru
(13, 2), (13, 6), (13, 23),
-- 14. Inside Out
(14, 6), (14, 7), (14, 14),
-- 15. The Lion King
(15, 6), (15, 9), (15, 14),

-- 16. Train to Busan
(16, 1), (16, 4), (16, 19),
-- 17. Your Name
(17, 3), (17, 6), (17, 13), (17, 16),
-- 18. Spirited Away
(18, 6), (18, 9), (18, 16),
-- 19. Detective Conan: The Movie
(19, 1), (19, 6), (19, 18), (19, 8),
-- 20. Dragon Ball Super: Broly
(20, 1), (20, 6), (20, 24), (20, 25),

-- 21. The Flash
(21, 1), (21, 5), (21, 10), (21, 24),
-- 22. Guardians of the Galaxy 3
(22, 1), (22, 2), (22, 5), (22, 24),
-- 23. Black Panther: Wakanda Forever
(23, 1), (23, 5), (23, 24),
-- 24. Sonic the Hedgehog 2
(24, 1), (24, 6), (24, 9), (24, 23),
-- 25. Toy Story 5
(25, 2), (25, 6), (25, 14), (25, 23),

-- 26. The Batman
(26, 1), (26, 8), (26, 18), (26, 24),
-- 27. Fast X
(27, 1), (27, 9), (27, 19),
-- 28. Elemental
(28, 3), (28, 6), (28, 13), (28, 14),
-- 29. Suzume no Tojimari
(29, 3), (29, 6), (29, 13), (29, 16),
-- 30. Demons Slayer: Mugen Train
(30, 1), (30, 6), (30, 9), (30, 25), (30, 16)
GO

-- =======================
-- DỮ LIỆU PHÂN PHỐI PHIM 
-- Ngày bắt đầu sau ngày hiện tại
-- =======================

INSERT INTO PhanPhoiPhim (MaPhim, MaRap, NgayBatDau, NgayKetThuc)
VALUES
-- Inception
(1, 1, '2025-11-01', '2025-12-01'),
(1, 2, '2025-11-05', '2025-12-05'),
(1, 3, '2025-11-10', '2025-12-10'),

-- Titanic
(2, 1, '2025-12-05', '2026-01-05'),
(2, 4, '2025-12-10', '2026-01-10'),

-- The Matrix
(3, 2, '2026-01-10', '2026-02-10'),
(3, 5, '2026-01-15', '2026-02-15'),

-- Avatar
(4, 1, '2026-02-20', '2026-03-20'),
(4, 3, '2026-02-25', '2026-03-25'),

-- The Dark Knight
(5, 2, '2026-03-10', '2026-04-10'),
(5, 4, '2026-03-15', '2026-04-15'),

-- Interstellar
(6, 3, '2026-04-01', '2026-05-01'),
(6, 5, '2026-04-05', '2026-05-05'),

-- Parasite
(7, 1, '2026-05-10', '2026-06-10'),
(7, 2, '2026-05-12', '2026-06-12'),

-- Joker
(8, 4, '2026-06-01', '2026-07-01'),
(8, 5, '2026-06-05', '2026-07-05'),

-- Dune
(9, 2, '2026-07-10', '2026-08-10'),
(9, 3, '2026-07-12', '2026-08-12'),

-- Oppenheimer
(10, 1, '2026-08-15', '2026-09-15'),
(10, 4, '2026-08-20', '2026-09-20');
GO


-- =======================
-- DỮ LIỆU MẪU LỊCH CHIẾU	
-- =======================
SET DATEFORMAT DMY;

-- ===== Ngày 23/11/2025 =====
INSERT INTO LichChieu (LCID, MaPhim, MaPhong, NgayChieu, GioBatDau, GioKetThuc, TrangThai, GiaVe)
VALUES
('LC001', 1, 1, '23/11/2025', '23/11/2025 08:00:00', '23/11/2025 10:15:00', N'Còn vé', 90000),
('LC002', 1, 1, '23/11/2025', '23/11/2025 11:00:00', '23/11/2025 13:15:00', N'Còn vé', 90000),
('LC003', 1, 1, '23/11/2025', '23/11/2025 14:00:00', '23/11/2025 16:15:00', N'Còn vé', 90000),
('LC004', 1, 1, '23/11/2025', '23/11/2025 18:30:00', '23/11/2025 20:45:00', N'Còn vé', 90000),

('LC005', 2, 2, '23/11/2025', '23/11/2025 09:00:00', '23/11/2025 11:20:00', N'Còn vé', 95000),
('LC006', 2, 2, '23/11/2025', '23/11/2025 12:00:00', '23/11/2025 14:20:00', N'Còn vé', 95000),
('LC007', 2, 2, '23/11/2025', '23/11/2025 15:00:00', '23/11/2025 17:20:00', N'Còn vé', 95000),
('LC008', 2, 2, '23/11/2025', '23/11/2025 19:00:00', '23/11/2025 21:20:00', N'Còn vé', 95000),

('LC009', 3, 3, '23/11/2025', '23/11/2025 08:30:00', '23/11/2025 10:45:00', N'Còn vé', 100000),
('LC010', 3, 3, '23/11/2025', '23/11/2025 11:30:00', '23/11/2025 13:45:00', N'Còn vé', 100000),
('LC011', 3, 3, '23/11/2025', '23/11/2025 14:30:00', '23/11/2025 16:45:00', N'Còn vé', 100000),
('LC012', 3, 3, '23/11/2025', '23/11/2025 18:30:00', '23/11/2025 20:45:00', N'Còn vé', 100000),

('LC013', 4, 4, '23/11/2025', '23/11/2025 09:15:00', '23/11/2025 11:45:00', N'Còn vé', 110000),
('LC014', 4, 4, '23/11/2025', '23/11/2025 12:15:00', '23/11/2025 14:45:00', N'Còn vé', 110000),
('LC015', 4, 4, '23/11/2025', '23/11/2025 15:15:00', '23/11/2025 17:45:00', N'Còn vé', 110000),
('LC016', 4, 4, '23/11/2025', '23/11/2025 18:15:00', '23/11/2025 20:45:00', N'Còn vé', 110000),

('LC017', 5, 5, '23/11/2025', '23/11/2025 10:00:00', '23/11/2025 12:30:00', N'Còn vé', 120000),
('LC018', 5, 5, '23/11/2025', '23/11/2025 13:00:00', '23/11/2025 15:30:00', N'Còn vé', 120000),
('LC019', 5, 5, '23/11/2025', '23/11/2025 16:00:00', '23/11/2025 18:30:00', N'Còn vé', 120000),
('LC020', 5, 5, '23/11/2025', '23/11/2025 19:00:00', '23/11/2025 21:30:00', N'Còn vé', 120000);

-- ===== Ngày 24/11/2025 =====
INSERT INTO LichChieu (LCID, MaPhim, MaPhong, NgayChieu, GioBatDau, GioKetThuc, TrangThai, GiaVe)
VALUES
('LC021', 1, 1, '24/11/2025', '24/11/2025 08:00:00', '24/11/2025 10:15:00', N'Còn vé', 90000),
('LC022', 1, 1, '24/11/2025', '24/11/2025 11:00:00', '24/11/2025 13:15:00', N'Còn vé', 90000),
('LC023', 1, 1, '24/11/2025', '24/11/2025 14:00:00', '24/11/2025 16:15:00', N'Còn vé', 90000),
('LC024', 1, 1, '24/11/2025', '24/11/2025 18:30:00', '24/11/2025 20:45:00', N'Còn vé', 90000),

('LC025', 2, 2, '24/11/2025', '24/11/2025 09:00:00', '24/11/2025 11:20:00', N'Còn vé', 95000),
('LC026', 2, 2, '24/11/2025', '24/11/2025 12:00:00', '24/11/2025 14:20:00', N'Còn vé', 95000),
('LC027', 2, 2, '24/11/2025', '24/11/2025 15:00:00', '24/11/2025 17:20:00', N'Còn vé', 95000),
('LC028', 2, 2, '24/11/2025', '24/11/2025 19:00:00', '24/11/2025 21:20:00', N'Còn vé', 95000),

('LC029', 3, 3, '24/11/2025', '24/11/2025 08:30:00', '24/11/2025 10:45:00', N'Còn vé', 100000),
('LC030', 3, 3, '24/11/2025', '24/11/2025 11:30:00', '24/11/2025 13:45:00', N'Còn vé', 100000),
('LC031', 3, 3, '24/11/2025', '24/11/2025 14:30:00', '24/11/2025 16:45:00', N'Còn vé', 100000),
('LC032', 3, 3, '24/11/2025', '24/11/2025 18:30:00', '24/11/2025 20:45:00', N'Còn vé', 100000),

('LC033', 4, 4, '24/11/2025', '24/11/2025 09:15:00', '24/11/2025 11:45:00', N'Còn vé', 110000),
('LC034', 4, 4, '24/11/2025', '24/11/2025 12:15:00', '24/11/2025 14:45:00', N'Còn vé', 110000),
('LC035', 4, 4, '24/11/2025', '24/11/2025 15:15:00', '24/11/2025 17:45:00', N'Còn vé', 110000),
('LC036', 4, 4, '24/11/2025', '24/11/2025 18:15:00', '24/11/2025 20:45:00', N'Còn vé', 110000),

('LC037', 5, 5, '24/11/2025', '24/11/2025 10:00:00', '24/11/2025 12:30:00', N'Còn vé', 120000),
('LC038', 5, 5, '24/11/2025', '24/11/2025 13:00:00', '24/11/2025 15:30:00', N'Còn vé', 120000),
('LC039', 5, 5, '24/11/2025', '24/11/2025 16:00:00', '24/11/2025 18:30:00', N'Còn vé', 120000),
('LC040', 5, 5, '24/11/2025', '24/11/2025 19:00:00', '24/11/2025 21:30:00', N'Còn vé', 120000);

-- ===== Ngày 25/11/2025 =====
INSERT INTO LichChieu (LCID, MaPhim, MaPhong, NgayChieu, GioBatDau, GioKetThuc, TrangThai, GiaVe)
VALUES
('LC041', 1, 1, '25/11/2025', '25/11/2025 08:00:00', '25/11/2025 10:15:00', N'Còn vé', 90000),
('LC042', 1, 1, '25/11/2025', '25/11/2025 11:00:00', '25/11/2025 13:15:00', N'Còn vé', 90000),
('LC043', 1, 1, '25/11/2025', '25/11/2025 14:00:00', '25/11/2025 16:15:00', N'Còn vé', 90000),
('LC044', 1, 1, '25/11/2025', '25/11/2025 18:30:00', '25/11/2025 20:45:00', N'Còn vé', 90000),

('LC045', 2, 2, '25/11/2025', '25/11/2025 09:00:00', '25/11/2025 11:20:00', N'Còn vé', 95000),
('LC046', 2, 2, '25/11/2025', '25/11/2025 12:00:00', '25/11/2025 14:20:00', N'Còn vé', 95000),
('LC047', 2, 2, '25/11/2025', '25/11/2025 15:00:00', '25/11/2025 17:20:00', N'Còn vé', 95000),
('LC048', 2, 2, '25/11/2025', '25/11/2025 19:00:00', '25/11/2025 21:20:00', N'Còn vé', 95000),

('LC049', 3, 3, '25/11/2025', '25/11/2025 08:30:00', '25/11/2025 10:45:00', N'Còn vé', 100000),
('LC050', 3, 3, '25/11/2025', '25/11/2025 11:30:00', '25/11/2025 13:45:00', N'Còn vé', 100000),
('LC051', 3, 3, '25/11/2025', '25/11/2025 14:30:00', '25/11/2025 16:45:00', N'Còn vé', 100000),
('LC052', 3, 3, '25/11/2025', '25/11/2025 18:30:00', '25/11/2025 20:45:00', N'Còn vé', 100000),

('LC053', 4, 4, '25/11/2025', '25/11/2025 09:15:00', '25/11/2025 11:45:00', N'Còn vé', 110000),
('LC054', 4, 4, '25/11/2025', '25/11/2025 12:15:00', '25/11/2025 14:45:00', N'Còn vé', 110000),
('LC055', 4, 4, '25/11/2025', '25/11/2025 15:15:00', '25/11/2025 17:45:00', N'Còn vé', 110000),
('LC056', 4, 4, '25/11/2025', '25/11/2025 18:15:00', '25/11/2025 20:45:00', N'Còn vé', 110000),

('LC057', 5, 5, '25/11/2025', '25/11/2025 10:00:00', '25/11/2025 12:30:00', N'Còn vé', 120000),
('LC058', 5, 5, '25/11/2025', '25/11/2025 13:00:00', '25/11/2025 15:30:00', N'Còn vé', 120000),
('LC059', 5, 5, '25/11/2025', '25/11/2025 16:00:00', '25/11/2025 18:30:00', N'Còn vé', 120000),
('LC060', 5, 5, '25/11/2025', '25/11/2025 19:00:00', '25/11/2025 21:30:00', N'Còn vé', 120000)

go




-- =======================
-- DỮ LIỆU MẪU BẢNG KHÁCH HÀNG
-- =======================

INSERT INTO KhachHang (KHID, HoTen, GioiTinh, DienThoai, Email, TrangThai, DiemTichLuy)
VALUES
('KH001', N'Nguyễn Minh Tuấn', N'Nam', '0909123456', 'minhtuannguyen@gmail.com', N'0', 120),
('KH002', N'Trần Ngọc Anh', N'Nữ', '0909234567', 'ngocanhtran@gmail.com', N'0', 200),
('KH003', N'Lê Hoàng Nam', N'Nam', '0909345678', 'hoangnamle@gmail.com', N'0', 80),
('KH004', N'Phạm Thu Trang', N'Nữ', '0909456789', 'thutrangpham@gmail.com', N'0', 300),
('KH005', N'Hoàng Quốc Huy', N'Nam', '0909567890', 'quochoanghuy@gmail.com', N'0', 150),
('KH006', N'Đặng Thảo Nhi', N'Nữ', '0909678901', 'thaonhidang@gmail.com', N'0', 50),
('KH007', N'Vũ Đức Duy', N'Nam', '0909789012', 'ducduyvu@gmail.com', N'0', 180),
('KH008', N'Bùi Hải Yến', N'Nữ', '0909890123', 'haiyenbui@gmail.com', N'0', 400),
('KH009', N'Ngô Anh Kiệt', N'Nam', '0909901234', 'anhkietngo@gmail.com', N'1', 0),
('KH010', N'Phan Mỹ Linh', N'Nữ', '0909012345', 'mylinhphan@gmail.com', N'0', 250),
('KH011', N'Nguyễn Thị Hạnh', N'Nữ', '0910123456', 'hanhnguyen@gmail.com', N'0', 180),
('KH012', N'Trần Văn Khoa', N'Nam', '0910234567', 'khotran@gmail.com', N'0', 220),
('KH013', N'Lê Thị Minh Châu', N'Nữ', '0910345678', 'minhchaule@gmail.com', N'0', 90),
('KH014', N'Phạm Văn Dũng', N'Nam', '0910456789', 'vandungpham@gmail.com', N'0', 310),
('KH015', N'Hoàng Thị Ngọc', N'Nữ', '0910567890', 'ngochoang@gmail.com', N'0', 150),
('KH016', N'Đặng Văn Sơn', N'Nam', '0910678901', 'vanson@gmail.com', N'0', 75),
('KH017', N'Vũ Thị Lan', N'Nữ', '0910789012', 'lanvu@gmail.com', N'0', 200),
('KH018', N'Bùi Văn Tùng', N'Nam', '0910890123', 'tungbui@gmail.com', N'0', 330),
('KH019', N'Ngô Thị Mai', N'Nữ', '0910901234', 'maingo@gmail.com', N'0', 120),
('KH020', N'Phan Văn Hòa', N'Nam', '0910012345', 'hoaphan@gmail.com', N'0', 260),
('KH021', N'Nguyễn Thị Yến', N'Nữ', '0911123456', 'yennn@gmail.com', N'0', 140),
('KH022', N'Trần Văn Quang', N'Nam', '0911234567', 'quangtv@gmail.com', N'0', 190),
('KH023', N'Lê Thị Bích', N'Nữ', '0911345678', 'bichle@gmail.com', N'0', 80),
('KH024', N'Phạm Văn Hải', N'Nam', '0911456789', 'haipham@gmail.com', N'0', 300),
('KH025', N'Hoàng Thị Hương', N'Nữ', '0911567890', 'huonghoang@gmail.com', N'0', 210),
('KH026', N'Đặng Văn Tiến', N'Nam', '0911678901', 'tienvd@gmail.com', N'0', 130),
('KH027', N'Vũ Thị Ngân', N'Nữ', '0911789012', 'nganvu@gmail.com', N'0', 270),
('KH028', N'Bùi Văn Phong', N'Nam', '0911890123', 'phongbui@gmail.com', N'0', 160),
('KH029', N'Ngô Thị Thanh', N'Nữ', '0911901234', 'thanhngo@gmail.com', N'0', 350),
('KH030', N'Phan Văn Long', N'Nam', '0911012345', 'longphan@gmail.com', N'0', 200)
GO

INSERT INTO HopDong (HDID, MaNV, LoaiHopDong, NgayKy, NgayHetHan, LuongCoBan, PhuCap, GhiChu)
VALUES
-- ==== Rạp 1 ====
('HD01', 1, N'Toàn thời gian', '2024-01-05', '2024-12-31', 10000000, 1000000, N'Nhân viên bán vé'),
('HD02', 2, N'Toàn thời gian', '2024-01-05', '2024-12-31', 9500000, 800000, N'Nhân viên bán vé'),
('HD03', 3, N'Toàn thời gian', '2024-03-01', '2024-08-31', 8000000, 500000, N'Nhân viên bán đồ ăn'),
('HD04', 4, N'Toàn thời gian', '2024-02-10', '2025-02-09', 8500000, 700000, N'Nhân viên bán đồ ăn'),
('HD05', 5, N'Toàn thời gian', '2024-01-01', '2025-12-31', 9000000, 500000, N'Nhân viên kho'),
('HD06', 6, N'Toàn thời gian', '2024-01-01', '2025-12-31', 9000000, 500000, N'Nhân viên kho'),
('HD07', 7, N'Toàn thời gian', '2024-01-15', '2027-01-15', 12000000, 1500000, N'Kế toán'),
('HD08', 8, N'Toàn thời gian', '2024-01-15', '2027-01-15', 12000000, 1500000, N'Kế toán')


-- =======================
-- DỮ LIỆU MẪU BẢNG VÉ
-- =======================
INSERT INTO HoaDonVe (HDVID, MaLichChieu, MaKH, MaNV, NgayLap, PhuongThucThanhToan, MaCombo)
VALUES
('HDV001', 1, 1, 1, '12/11/2025 08:00:00', N'Tiền mặt', NULL),
('HDV002', 1, 2, 1, '13/11/2025 09:30:00', N'Chuyển khoản', 1),
('HDV003', 2, 3, 2, '11/11/2025 10:15:00', N'Tiền mặt', NULL),
('HDV004', 2, 4, 2, '10/11/2025 11:00:00', N'Tiền mặt', 2),
('HDV005', 3, 5, 9, '12/11/2025 12:45:00', N'Chuyển khoản', NULL),
('HDV006', 3, 6, 1, '13/11/2025 13:30:00', N'Tiền mặt', 1),
('HDV007', 4, 5, 1, '10/11/2025 14:15:00', N'Chuyển khoản', NULL),
('HDV008', 4, 6, 2, '12/11/2025 15:00:00', N'Tiền mặt', 2),
('HDV009', 5, 9, 10, '10/11/2025 16:30:00', N'Chuyển khoản', NULL),
('HDV010', 5, 10, 9, '11/11/2025 17:15:00', N'Tiền mặt', 1),
('HDV011', 1, 11, 1, '05/10/2025 09:00:00', N'Tiền mặt', NULL),
('HDV012', 1, 12, 1, '12/10/2025 10:30:00', N'Chuyển khoản', 1),
('HDV013', 2, 13, 1, '20/10/2025 14:15:00', N'Tiền mặt', 2),
('HDV014', 2, 14, 2, '08/10/2025 11:00:00', N'Tiền mặt', NULL),
('HDV015', 3, 15, 2, '25/10/2025 16:45:00', N'Chuyển khoản', 1),
('HDV016', 3, 16, 1, '03/09/2025 12:30:00', N'Tiền mặt', 2),
('HDV017', 4, 17, 1, '15/09/2025 13:00:00', N'Tiền mặt', NULL),
('HDV018', 4, 18, 2, '18/09/2025 14:45:00', N'Chuyển khoản', 2),
('HDV019', 5, 19, 2, '22/09/2025 15:30:00', N'Tiền mặt', NULL),
('HDV020', 5, 20, 2, '30/09/2025 17:00:00', N'Chuyển khoản', 1)
GO

-- Vé chi tiết
INSERT INTO ChiTietHoaDonVe (CTVID, MaHDVe, Ghe)
VALUES
('CTV001', 1, 'A1'),
('CTV002', 1, 'A2'),
('CTV003', 2, 'A3'),
('CTV004', 3, 'B1'),
('CTV005', 3, 'B2'),
('CTV006', 3, 'B3'),
('CTV007', 4, 'B4'),
('CTV008', 5, 'C1'),
('CTV009', 5, 'C2'),
('CTV010', 6, 'C3'),
('CTV011', 7, 'D1'),
('CTV012', 7, 'D2'),
('CTV013', 8, 'D3'),
('CTV014', 9, 'E1'),
('CTV015', 10, 'E2'),
('CTV016', 10, 'E3'),
('CTV017', 11, 'A1'),
('CTV018', 11, 'A2'),
('CTV019', 11, 'A3'),
('CTV020', 12, 'A4'),
('CTV021', 13, 'B1'),
('CTV022', 13, 'B2'),
('CTV023', 14, 'B3'),
('CTV024', 14, 'B4'),
('CTV025', 14, 'B5'),
('CTV026', 15, 'C1'),
('CTV027', 16, 'C2'),
('CTV028', 16, 'C3'),
('CTV029', 17, 'D1'),
('CTV030', 18, 'D2'),
('CTV031', 18, 'D3'),
('CTV032', 19, 'E1'),
('CTV033', 19, 'E2'),
('CTV034', 20, 'E3')
GO






-- =======================
-- Dữ liệu mẫu Hóa Đơn Đồ Ăn
-- =======================
INSERT INTO HoaDonDoAn (HDDAID, MaKH, MaNV, NgayLap, PhuongThucThanhToan)
VALUES
('HD001', 1, 3, '2025-01-01', N'Tiền mặt'),
('HD002', 2, 4, '2025-01-02', N'Tiền mặt'),
('HD003', 3, 3, '2025-02-03', N'Tiền mặt'),
('HD004', 4, 4, '2025-02-04', N'Tiền mặt'),
('HD005', 5, 3, '2025-03-05', N'Tiền mặt'),
('HD006', 6, 4, '2025-03-06', N'Tiền mặt'),
('HD007', 7, 3, '2025-04-06', N'Tiền mặt'),
('HD008', 8, 4, '2025-04-08', N'Tiền mặt'),
('HD009', 9, 3, '2025-05-12', N'Tiền mặt'),
('HD010', 10, 4, '2025-05-09', N'Tiền mặt');
GO

-- =======================
-- Dữ liệu mẫu Chi Tiết Hóa Đơn Đồ Ăn
-- =======================
INSERT INTO ChiTietHoaDonDoAn (CTDAID, MaHDDoAn, MaHang, SoLuong)
VALUES
-- HD001
('CT001', 1, 1, 2),  -- Bắp rang bơ x2
('CT002', 1, 6, 2),  -- Coca-Cola ly 500ml x2

-- HD002
('CT003', 2, 2, 1),  -- Bắp rang matcha x1
('CT004', 2, 7, 1),  -- Pepsi ly 500ml x1
('CT005', 2, 12, 1), -- Khoai tây chiên x1

-- HD003
('CT006', 3, 3, 1),  -- Bắp caramel x1
('CT007', 3, 8, 2),  -- Sprite ly 500ml x2

-- HD004
('CT008', 4, 4, 1),  -- Bắp phô mai x1
('CT009', 4, 9, 1),  -- Nước suối Aquafina x1
('CT010', 4, 13, 2), -- Bánh ngọt mini x2

-- HD005
('CT011', 5, 1, 1),  -- Bắp rang bơ x1
('CT012', 5, 10, 2), -- Nước ép cam x2

-- HD006
('CT013', 6, 2, 2),  -- Bắp rang matcha x2
('CT014', 6, 6, 1),  -- Coca-Cola ly 500ml x1
('CT015', 6, 15, 1), -- Trái cây cắt sẵn x1

-- HD007
('CT016', 7, 3, 3),  -- Bắp caramel x3
('CT017', 7, 11, 2), -- Nước trái cây tổng hợp x2

-- HD008
('CT018', 8, 4, 1),  -- Bắp phô mai x1
('CT019', 8, 7, 2),  -- Pepsi ly 500ml x2

-- HD009
('CT020', 9, 5, 1),  -- Bắp rang vị socola x1
('CT021', 9, 12, 1), -- Khoai tây chiên x1

-- HD010
('CT022', 10, 1, 2), -- Bắp rang bơ x2
('CT023', 10, 6, 1), -- Coca-Cola ly 500ml x1
('CT024', 10, 16, 1); -- Nho Mỹ hộp nhỏ x1
GO

-- =======================
-- Dữ liệu mẫu Chi Tiết Hóa Đơn Combo
-- =======================
INSERT INTO ChiTietHoaDonCombo (CTCBID, MaHDDoAn, MaCombo, SoLuong)
VALUES
-- HD001
('CTC001', 1, 1, 1), -- Combo 1 x1

-- HD002
('CTC002', 2, 2, 1), -- Combo 2 x1

-- HD003
('CTC003', 3, 3, 1), -- Combo 3 x1

-- HD004
('CTC004', 4, 4, 1), -- Combo 4 x1

-- HD005
('CTC005', 5, 5, 1), -- Combo 5 x1

-- HD006
('CTC006', 6, 1, 2), -- Combo 1 x2

-- HD007
('CTC007', 7, 2, 1), -- Combo 2 x1
('CTC008', 7, 3, 1), -- Combo 3 x1

-- HD008
('CTC009', 8, 4, 2), -- Combo 4 x2

-- HD009
('CTC010', 9, 5, 1), -- Combo 5 x1

-- HD010
('CTC011', 10, 1, 1), -- Combo 1 x1
('CTC012', 10, 3, 1); -- Combo 3 x1
GO



select * from Combo
select * from Phim
select * from NhaCungCap
select * from NhaPhanPhoi
select * from Phim_TheLoai
select * from KhachHang
select * from PhieuNhap
select * from ChiTietPhieuNhap
select * from LichChieu
select * from HoaDonVe
select * from ChiTietHoaDonVe
select * from NhanVien
select * from Kho
select * from MatHang
select * from HoaDonDoAn
go

CREATE PROC sp_LayDanhSachGiayPhepPhatHanh
AS
BEGIN
    SELECT 
        gp.MaGiayPhep,
        gp.SoGiayPhep,
        gp.NgayCap,
        gp.HanSuDung,
        gp.CoQuanCap,
        p.MaPhim,
        p.TenPhim,
        npp.MaNPP,
        npp.TenNPP
    FROM GiayPhepPhatHanh gp
    INNER JOIN Phim p ON gp.MaPhim = p.MaPhim
    INNER JOIN NhaPhanPhoi npp ON gp.MaNPP = npp.MaNPP
END
GO



CREATE PROCEDURE sp_LayLichChieuTheoPhim
    @MaPhim INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
		LC.MaLichChieu,
        LC.LCID,
        LC.MaPhim,
        P.TenPhim,
        LC.NgayChieu,
        LC.GioBatDau,
        LC.GioKetThuc,
        LC.TrangThai,
        LC.GiaVe,
        PC.MaPhong,
        PC.TenPhong,
        R.MaRap,
        R.TenRap
    FROM LichChieu LC
    INNER JOIN Phim P ON LC.MaPhim = P.MaPhim
    INNER JOIN PhongChieu PC ON LC.MaPhong = PC.MaPhong
    INNER JOIN Rap R ON PC.MaRap = R.MaRap
    WHERE LC.MaPhim = @MaPhim
    ORDER BY LC.NgayChieu, LC.GioBatDau
END
go



CREATE PROCEDURE sp_LayLichChieuTheoPhim_TheoNgay
    @MaPhim INT,
    @Ngay DATE
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
		LC.MaLichChieu,
        LC.LCID,
        LC.MaPhim,
        P.TenPhim,
        LC.NgayChieu,
        LC.GioBatDau,
        LC.GioKetThuc,
        LC.TrangThai,
        LC.GiaVe,
        PC.MaPhong,
        PC.TenPhong,
        R.MaRap,
        R.TenRap
    FROM LichChieu LC
    INNER JOIN Phim P ON LC.MaPhim = P.MaPhim
    INNER JOIN PhongChieu PC ON LC.MaPhong = PC.MaPhong
    INNER JOIN Rap R ON PC.MaRap = R.MaRap
    WHERE LC.MaPhim = @MaPhim AND CONVERT(DATE, LC.NgayChieu) = @Ngay
    ORDER BY LC.NgayChieu, LC.GioBatDau
END
go

-- =============================================
-- LẤY DANH SÁCH KHO THEO MÃ RẠP
-- =============================================
CREATE PROCEDURE sp_LayDanhSachKhoTheoRap
    @MaRap INT
AS
BEGIN
    SELECT 
        k.MaKho,
        k.KID,
        k.MaRap,
        r.TenRap,
        k.MaHang,
        h.TenHang,
		h.LoaiHang,
        h.GiaBan,
        k.SoLuongTon
    FROM Kho k
    INNER JOIN Rap r ON k.MaRap = r.MaRap
    INNER JOIN MatHang h ON k.MaHang = h.MaHang
    WHERE k.MaRap = @MaRap
END
GO

-- ===============================
-- PROC: Xóa 1 bản ghi trong kho
-- ===============================
CREATE PROCEDURE sp_XoaKho
    @MaKho INT
AS
BEGIN
    DELETE FROM Kho WHERE MaKho = @MaKho
END
GO

-- ===============================
-- PROC: Tìm kiếm trong kho (không phân biệt hoa/thường & dấu)
-- ===============================
Create PROCEDURE sp_TimKiemKho
    @MaRap INT = NULL,
    @TenHang NVARCHAR(100) = NULL
AS
BEGIN
    SELECT 
        k.MaKho,
        k.KID,
        k.MaRap,
        r.TenRap,
        k.MaHang,
        mh.TenHang,
        mh.GiaBan,
        k.SoLuongTon
    FROM Kho k
    INNER JOIN MatHang mh ON k.MaHang = mh.MaHang
    INNER JOIN Rap r ON k.MaRap = r.MaRap
    WHERE 
        (@MaRap IS NULL OR k.MaRap = @MaRap)
        AND (@TenHang IS NULL 
             OR mh.TenHang COLLATE SQL_Latin1_General_CP1253_CI_AI 
                LIKE N'%' + @TenHang + N'%' COLLATE SQL_Latin1_General_CP1253_CI_AI)
END
GO




CREATE PROCEDURE sp_TinhTongTienPhieuNhap
    @MaPhieuNhap INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Tính tổng tiền nhập cho 1 phiếu nhập cụ thể
    SELECT 
        pn.MaPhieuNhap,
        SUM(ct.SoLuongNhap * mh.GiaNhap) AS TongTienNhap
    FROM PhieuNhap pn
    INNER JOIN ChiTietPhieuNhap ct ON pn.MaPhieuNhap = ct.MaPhieuNhap
    INNER JOIN MatHang mh ON ct.MaHang = mh.MaHang
    WHERE pn.MaPhieuNhap = @MaPhieuNhap
    GROUP BY pn.MaPhieuNhap;
END
GO
exec sp_TinhTongTienPhieuNhap @MaPhieuNhap = 16
go


-- =============================================
-- LẤY DANH SÁCH CHI TIẾT PHIẾU NHẬP
-- =============================================
CREATE PROCEDURE sp_LayDanhSachChiTietPhieuNhap
@MaPhieuNhap INT
AS
BEGIN
    SELECT 
        ctpn.MaChiTietNhap,
        ctpn.CTPNID,
        ctpn.MaPhieuNhap,
        ctpn.MaHang,
        mh.TenHang,
        mh.GiaNhap,
        ctpn.SoLuongNhap,
        (mh.GiaNhap * ctpn.SoLuongNhap) AS ThanhTien
    FROM ChiTietPhieuNhap ctpn
    INNER JOIN MatHang mh ON ctpn.MaHang = mh.MaHang
    WHERE ctpn.MaPhieuNhap = @MaPhieuNhap
END
GO 

-- =============================================
-- Lấy chi tiết vé theo mã HD vé
-- =============================================
CREATE PROCEDURE sp_LayChiTietVeTheoMaHDVe
    @MaHDVe INT
AS
BEGIN
    SELECT 
        hd.MaHDVe,
        hd.HDVID,
        kh.HoTen AS TenKhachHang,
        kh.DienThoai,
        nv.HoTen AS TenNhanVien,
        lc.NgayChieu,
        lc.GioBatDau,
        lc.GioKetThuc,
        p.TenPhim,
        r.TenRap,
        pc.TenPhong,
		ctv.CTVID,
        ctv.Ghe,
        lc.GiaVe,
        cb.MaCombo,                   
        cb.TenCombo,                       
        cb.Gia AS GiaCombo,            
        CAST(lc.GiaVe + ISNULL(cb.Gia, 0) * 0.8 AS INT) AS TongTien
    FROM HoaDonVe hd
    INNER JOIN KhachHang kh ON hd.MaKH = kh.MaKH
    INNER JOIN NhanVien nv ON hd.MaNV = nv.MaNV
    INNER JOIN LichChieu lc ON hd.MaLichChieu = lc.MaLichChieu
    INNER JOIN Phim p ON lc.MaPhim = p.MaPhim
    INNER JOIN PhongChieu pc ON lc.MaPhong = pc.MaPhong
    INNER JOIN Rap r ON pc.MaRap = r.MaRap
    INNER JOIN ChiTietHoaDonVe ctv ON hd.MaHDVe = ctv.MaHDVe
    LEFT JOIN Combo cb ON hd.MaCombo = cb.MaCombo 
    WHERE hd.MaHDVe = @MaHDVe;
END
GO

-- =============================================
-- LẤY DANH SÁCH CHI TIẾT PHIẾU NHẬP THEO MÃ (Report)
-- =============================================

CREATE PROCEDURE sp_ReportPhieuNhap_ByID
    @MaPhieuNhap INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        -- Thông tin phiếu nhập
        pn.MaPhieuNhap,
        pn.PNID,
        pn.NgayNhap,
        pn.TrangThai,

        -- Nhà cung cấp
        ncc.MaNCC,
        ncc.CCID AS NCCID,
        ncc.TenNCC,
        ncc.DiaChi AS DiaChiNCC,
        ncc.DienThoai AS DienThoaiNCC,

        -- Nhân viên
        nv.MaNV,
		nv.NVID,
        nv.HoTen AS TenNhanVien,

        -- Chi tiết phiếu nhập
        ctpn.MaChiTietNhap,
        ctpn.CTPNID,
        ctpn.MaHang,

        -- Mặt hàng
        mh.MHID,
        mh.TenHang,
        mh.DonVi,
        mh.GiaNhap,

        -- Tính toán
        ctpn.SoLuongNhap,
        (mh.GiaNhap * ctpn.SoLuongNhap) AS ThanhTien

    FROM PhieuNhap pn
        INNER JOIN NhaCungCap ncc ON pn.MaNCC = ncc.MaNCC
        LEFT JOIN NhanVien nv ON pn.MaNV = nv.MaNV
        INNER JOIN ChiTietPhieuNhap ctpn ON pn.MaPhieuNhap = ctpn.MaPhieuNhap
        INNER JOIN MatHang mh ON ctpn.MaHang = mh.MaHang
    WHERE pn.MaPhieuNhap = @MaPhieuNhap;
END
GO

-- =============================================
-- Lấy danh sách hóa đơn
-- =============================================

CREATE PROCEDURE sp_HienThiTatCaHoaDonVe
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        hd.MaHDVe,
        hd.HDVID,
        kh.KHID,
        kh.HoTen AS TenKhachHang,
        nv.NVID,
        nv.HoTen AS TenNhanVien,
        lc.MaLichChieu,
        lc.LCID,
        p.MaPhim,
        p.PMID,
        p.TenPhim,
        lc.NgayChieu,
        lc.GioBatDau,
        hd.NgayLap,
        hd.PhuongThucThanhToan,
        hd.MaCombo,
        ISNULL(cb.TenCombo, N'Không có') AS TenCombo,
        ISNULL(STRING_AGG(ct.Ghe, ', '), N'') AS DanhSachGhe
    FROM HoaDonVe hd
    LEFT JOIN KhachHang kh ON hd.MaKH = kh.MaKH
    LEFT JOIN NhanVien nv ON hd.MaNV = nv.MaNV
    LEFT JOIN LichChieu lc ON hd.MaLichChieu = lc.MaLichChieu
    LEFT JOIN Phim p ON lc.MaPhim = p.MaPhim
    LEFT JOIN Combo cb ON hd.MaCombo = cb.MaCombo
    LEFT JOIN ChiTietHoaDonVe ct ON hd.MaHDVe = ct.MaHDVe
    GROUP BY 
        hd.MaHDVe, hd.HDVID,
        kh.KHID, kh.HoTen,
        nv.NVID, nv.HoTen,
        lc.MaLichChieu, lc.LCID,
        p.MaPhim, p.PMID, p.TenPhim,
        lc.NgayChieu, lc.GioBatDau,
        hd.NgayLap, hd.PhuongThucThanhToan,
        hd.MaCombo, cb.TenCombo
    ORDER BY hd.NgayLap DESC
END
GO



-- =============================================
-- Lọc hóa đơn
-- =============================================
CREATE PROCEDURE sp_TimKiemHoaDonVe
    @TenKhachHang NVARCHAR(100) = NULL,
    @TenNhanVien NVARCHAR(100) = NULL,
    @TenPhim NVARCHAR(200) = NULL,
    @NgayBatDau DATE = NULL,
    @NgayKetThuc DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        hd.MaHDVe,
        hd.HDVID,
        kh.KHID,
        kh.HoTen AS TenKhachHang,
        nv.NVID,
        nv.HoTen AS TenNhanVien,
        lc.MaLichChieu,
        lc.LCID,
        p.MaPhim,
        p.PMID,
        p.TenPhim,
        lc.NgayChieu,
        lc.GioBatDau,
        hd.NgayLap,
        hd.PhuongThucThanhToan,
        hd.MaCombo,
        ISNULL(cb.TenCombo, N'Không có') AS TenCombo,
        ISNULL(STRING_AGG(ct.Ghe, ', '), N'') AS DanhSachGhe
    FROM HoaDonVe hd
        LEFT JOIN KhachHang kh ON hd.MaKH = kh.MaKH
        LEFT JOIN NhanVien nv ON hd.MaNV = nv.MaNV
        LEFT JOIN LichChieu lc ON hd.MaLichChieu = lc.MaLichChieu
        LEFT JOIN Phim p ON lc.MaPhim = p.MaPhim
        LEFT JOIN Combo cb ON hd.MaCombo = cb.MaCombo
        LEFT JOIN ChiTietHoaDonVe ct ON hd.MaHDVe = ct.MaHDVe
    WHERE
        (@TenKhachHang IS NULL OR kh.HoTen LIKE N'%' + @TenKhachHang + N'%')
        AND (@TenNhanVien IS NULL OR nv.HoTen LIKE N'%' + @TenNhanVien + N'%')
        AND (@TenPhim IS NULL OR p.TenPhim LIKE N'%' + @TenPhim + N'%')
        AND (
            (@NgayBatDau IS NULL OR CAST(hd.NgayLap AS DATE) >= @NgayBatDau)
            AND (@NgayKetThuc IS NULL OR CAST(hd.NgayLap AS DATE) <= @NgayKetThuc)
        )
    GROUP BY 
        hd.MaHDVe, hd.HDVID,
        kh.KHID, kh.HoTen,
        nv.NVID, nv.HoTen,
        lc.MaLichChieu, lc.LCID,
        p.MaPhim, p.PMID, p.TenPhim,
        lc.NgayChieu, lc.GioBatDau,
        hd.NgayLap, hd.PhuongThucThanhToan,
        hd.MaCombo, cb.TenCombo
    ORDER BY hd.NgayLap DESC
END
GO


-- =============================================
-- Thống kê doanh thu theo năm cho tất cả phim
-- =============================================
CREATE OR ALTER PROCEDURE sp_ThongKeDoanhThu_TheoNam
    @Nam INT,
    @MaRap INT = NULL   -- NULL = tất cả rạp
AS
BEGIN
    SET NOCOUNT ON;

    -- ============================
    -- LẤY DOANH THU VÉ + COMBO THEO THÁNG
    -- ============================
    ;WITH DoanhThu AS (
        SELECT 
            MONTH(hdv.NgayLap) AS Thang,
            SUM(lc.GiaVe + ISNULL(c.Gia * 0.8, 0)) AS DoanhThuVe
        FROM HoaDonVe hdv
            INNER JOIN ChiTietHoaDonVe ctv ON hdv.MaHDVe = ctv.MaHDVe
            INNER JOIN LichChieu lc ON hdv.MaLichChieu = lc.MaLichChieu
            INNER JOIN Phim p ON lc.MaPhim = p.MaPhim 
            INNER JOIN NhanVien nv ON hdv.MaNV = nv.MaNV
            INNER JOIN Rap r ON nv.MaRap = r.MaRap
            LEFT JOIN Combo c ON hdv.MaCombo = c.MaCombo
        WHERE 
            YEAR(hdv.NgayLap) = @Nam
            AND (@MaRap IS NULL OR r.MaRap = @MaRap)
        GROUP BY MONTH(hdv.NgayLap)
    )

    -- ============================
    -- GHÉP 12 THÁNG ĐẦY ĐỦ
    -- ============================
    SELECT 
        T.Thang,
        ISNULL(d.DoanhThuVe, 0) AS DoanhThu
    FROM (
        SELECT 1 AS Thang UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6
        UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9 UNION ALL SELECT 10 UNION ALL SELECT 11 UNION ALL SELECT 12
    ) T
    LEFT JOIN DoanhThu d ON T.Thang = d.Thang
    ORDER BY T.Thang;
END
GO
EXEC sp_ThongKeDoanhThu_TheoNam 2025, 1
go

-- ================================
-- LẤY HÓA ĐƠN ĐỒ ĂN THEO MÃ NHÂN VIÊN
-- ================================
CREATE PROCEDURE sp_LayHoaDonDoAn
    @MaNV INT = NULL   -- nếu NULL → lấy tất cả
AS
BEGIN
    SELECT 
        hd.MaHDDoAn,
        hd.HDDAID,
        hd.NgayLap,
        hd.PhuongThucThanhToan,

        -- Khách hàng
        kh.MaKH,
        kh.KHID,
        kh.HoTen AS TenKhachHang,

        -- Nhân viên
        nv.MaNV,
        nv.NVID,
        nv.HoTen AS TenNhanVien

    FROM HoaDonDoAn hd
    INNER JOIN KhachHang kh ON hd.MaKH = kh.MaKH
    INNER JOIN NhanVien nv ON hd.MaNV = nv.MaNV

    -- Điều kiện lọc linh hoạt
    WHERE (@MaNV IS NULL OR hd.MaNV = @MaNV)

    ORDER BY hd.MaHDDoAn DESC
END
GO

EXEC sp_LayHoaDonDoAn 3
go


-- ================================
-- LẤY CHI TIẾT HÓA ĐƠN ĐỒ ĂN MÓN LẺ
-- ================================
CREATE OR ALTER PROCEDURE sp_GetChiTietHoaDonDoAn
    @MaHDDoAn INT   -- lấy theo mã hóa đơn
AS
BEGIN
    SET NOCOUNT ON;

        -- Chi tiết từng combo kèm cột Thành Tiền
    SELECT 
        ct.MaCTDoAn,
        ct.CTDAID,
        ct.MaHDDoAn,
        ct.MaHang,
        mh.TenHang,
        mh.GiaBan,
        ct.SoLuong,
        (ct.SoLuong * mh.GiaBan) AS ThanhTien
    FROM ChiTietHoaDonDoAn ct
    INNER JOIN MatHang mh ON ct.MaHang = mh.MaHang
    WHERE ct.MaHDDoAn = @MaHDDoAn;

    -- Tổng tiền của hóa đơn
    SELECT 
        SUM(ct.SoLuong * mh.GiaBan) AS TongTien
    FROM ChiTietHoaDonDoAn ct
    INNER JOIN MatHang mh ON ct.MaHang = mh.MaHang
    WHERE ct.MaHDDoAn = @MaHDDoAn;
END
GO


exec sp_GetChiTietHoaDonDoAn 1
go

-- ================================
-- LẤY CHI TIẾT HÓA ĐƠN ĐỒ ĂN COMBO
-- ================================
CREATE PROCEDURE sp_GetChiTietHoaDonCombo
    @MaHDDoAn INT  -- lấy theo mã hóa đơn
AS
BEGIN
    SET NOCOUNT ON;

    -- Chi tiết từng combo kèm cột Thành Tiền
    SELECT 
        ct.MaCTCombo,
        ct.CTCBID,
        ct.MaHDDoAn,
        ct.MaCombo,
        cb.TenCombo,
        cb.Gia,
        ct.SoLuong,
        (ct.SoLuong * cb.Gia) AS ThanhTien
    FROM ChiTietHoaDonCombo ct
    INNER JOIN Combo cb ON ct.MaCombo = cb.MaCombo
    WHERE ct.MaHDDoAn = @MaHDDoAn;

    -- Tổng tiền của các combo trong hóa đơn
    SELECT 
        SUM(ct.SoLuong * cb.Gia) AS TongTienCombo
    FROM ChiTietHoaDonCombo ct
    INNER JOIN Combo cb ON ct.MaCombo = cb.MaCombo
    WHERE ct.MaHDDoAn = @MaHDDoAn;
END
GO
exec sp_GetChiTietHoaDonCombo 1
go


-- ================================
-- TRA CỨU HÓA ĐƠN ĐỒ ĂN
-- ================================
CREATE OR ALTER PROCEDURE sp_TimKiemHoaDonDoAn
    @TenNV NVARCHAR(100) = NULL,
    @TenKH NVARCHAR(100) = NULL,
    @NgayBatDau DATETIME = NULL,
    @NgayKetThuc DATETIME = NULL
AS
BEGIN
    SELECT 
        hd.MaHDDoAn,
        hd.HDDAID,
        hd.NgayLap,
        hd.PhuongThucThanhToan,
        nv.MaNV,
        nv.HoTen AS TenNhanVien,
        kh.MaKH,
        kh.HoTen AS TenKhachHang
    FROM HoaDonDoAn hd
    INNER JOIN NhanVien nv ON hd.MaNV = nv.MaNV
    INNER JOIN KhachHang kh ON hd.MaKH = kh.MaKH
    WHERE
        (@TenNV IS NULL OR LOWER(nv.HoTen) LIKE '%' + LOWER(@TenNV) + '%')
        AND (@TenKH IS NULL OR LOWER(kh.HoTen) LIKE '%' + LOWER(@TenKH) + '%')
        AND (@NgayBatDau IS NULL OR CAST(hd.NgayLap AS DATE) >= @NgayBatDau)
            AND (@NgayKetThuc IS NULL OR CAST(hd.NgayLap AS DATE) <= @NgayKetThuc)
END
GO


-- ================================
-- LẤY TẤT CẢ HÓA ĐƠN ĐỒ ĂN
-- ================================
CREATE PROCEDURE sp_LayTatCaHoaDonDoAn
AS
BEGIN
    SELECT 
        hd.MaHDDoAn,
        hd.HDDAID,
        hd.NgayLap,
        hd.PhuongThucThanhToan,

        nv.MaNV,
		nv.NVID AS MaNhanVien,
        nv.HoTen AS TenNhanVien,

        kh.MaKH,
		kh.KHID AS MaKhach,
        kh.HoTen AS TenKhachHang
    FROM HoaDonDoAn hd
    INNER JOIN NhanVien nv ON hd.MaNV = nv.MaNV
    INNER JOIN KhachHang kh ON hd.MaKH = kh.MaKH
    ORDER BY hd.MaHDDoAn ASC
END
GO
exec sp_LayTatCaHoaDonDoAn
go


-- ================================
-- LẤY TẤT CẢ HÓA ĐƠN ĐỒ ĂN
-- ================================
CREATE OR ALTER PROCEDURE sp_LayThongTinHoaDonDoAnTheoMaHD
    @MaHDDoAn INT
AS
BEGIN

    SELECT 
        hd.MaHDDoAn,
        hd.HDDAID,
        hd.NgayLap,
        hd.PhuongThucThanhToan,

        kh.MaKH,
        kh.HoTen AS TenKhachHang,
		kh.KHID AS KHID,
        kh.DienThoai AS SDTKhachHang,

        nv.MaNV,
        nv.HoTen AS TenNhanVien
    FROM HoaDonDoAn hd
    LEFT JOIN KhachHang kh ON hd.MaKH = kh.MaKH
    LEFT JOIN NhanVien nv ON hd.MaNV = nv.MaNV
    WHERE hd.MaHDDoAn = @MaHDDoAn
END
GO


CREATE OR ALTER PROCEDURE sp_LayChiTietHoaDonDoAnTheoMaHD
    @MaHDDoAn INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        hd.MaHDDoAn,
        hd.HDDAID,
        hd.NgayLap,
        hd.PhuongThucThanhToan,
        kh.KHID,
        kh.HoTen AS TenKhachHang,
        kh.DienThoai AS SDTKhachHang,
        nv.NVID,
        nv.HoTen AS TenNhanVien,

        -- Thông tin món lẻ
        ct.MaCTDoAn,
        ct.CTDAID,
        mh.MHID,
        mh.TenHang AS TenMatHang,
        ct.SoLuong AS SoLuongMatHang,
        mh.GiaBan AS GiaMatHang,
        (ct.SoLuong * mh.GiaBan) AS ThanhTienMatHang,

        -- Thông tin combo
        ctc.MaCTCombo,
        ctc.CTCBID,
        cb.CBID AS CBID,
        cb.TenCombo,
        ctc.SoLuong AS SoLuongCombo,
        cb.Gia AS GiaCombo,
        (ctc.SoLuong * cb.Gia) AS ThanhTienCombo

    FROM HoaDonDoAn hd
    LEFT JOIN KhachHang kh ON hd.MaKH = kh.MaKH
    LEFT JOIN NhanVien nv ON hd.MaNV = nv.MaNV

    LEFT JOIN ChiTietHoaDonDoAn ct ON hd.MaHDDoAn = ct.MaHDDoAn
    LEFT JOIN MatHang mh ON ct.MaHang = mh.MaHang

    LEFT JOIN ChiTietHoaDonCombo ctc ON hd.MaHDDoAn = ctc.MaHDDoAn
    LEFT JOIN Combo cb ON ctc.MaCombo = cb.MaCombo

    WHERE hd.MaHDDoAn = @MaHDDoAn;
END
GO
EXEC sp_LayChiTietHoaDonDoAnTheoMaHD 7
GO



CREATE or ALTER PROCEDURE sp_Report_ChiTietHoaDonDoAn
    @MaHDDoAn INT
AS
BEGIN
    ---------------------------------------------------------
    -- PHẦN 1: CHI TIẾT MÓN LẺ
    ---------------------------------------------------------
    SELECT 
        -- THÔNG TIN HÓA ĐƠN
        HD.MaHDDoAn,
        HD.HDDAID,
        HD.NgayLap,
        HD.PhuongThucThanhToan,

        -- KHÁCH HÀNG
        KH.MaKH,
		KH.KHID,
        KH.HoTen AS TenKhachHang,
        KH.DienThoai AS SDTKhach,
        KH.Email AS EmailKhach,

        -- NHÂN VIÊN
        NV.MaNV,
		NV.NVID,
        NV.HoTen AS TenNhanVien,

        -- PHÂN LOẠI
        'MonLe' AS LoaiChiTiet,

        -- THÔNG TIN SẢN PHẨM
        MH.MaHang AS MaItem,
        MH.TenHang AS TenItem,
        MH.GiaBan AS DonGia,
        CT.SoLuong,
        (CT.SoLuong * MH.GiaBan) AS ThanhTien
    FROM HoaDonDoAn HD
        LEFT JOIN KhachHang KH ON KH.MaKH = HD.MaKH
        LEFT JOIN NhanVien NV ON NV.MaNV = HD.MaNV
        INNER JOIN ChiTietHoaDonDoAn CT ON CT.MaHDDoAn = HD.MaHDDoAn
        INNER JOIN MatHang MH ON MH.MaHang = CT.MaHang
    WHERE HD.MaHDDoAn = @MaHDDoAn

    UNION ALL
---------------------------------------------------------
    -- PHẦN 2: CHI TIẾT COMBO
    ---------------------------------------------------------
    SELECT 
        HD.MaHDDoAn,
        HD.HDDAID,
        HD.NgayLap,
        HD.PhuongThucThanhToan,

        KH.MaKH,
		KH.KHID,
        KH.HoTen AS TenKhachHang,
        KH.DienThoai AS SDTKhach,
        KH.Email AS EmailKhach,

        NV.MaNV,
		NV.NVID,
        NV.HoTen AS TenNhanVien,

        'Combo' AS LoaiChiTiet,

        CB.MaCombo AS MaItem,
        CB.TenCombo AS TenItem,
        CB.Gia AS DonGia,
        CTCB.SoLuong,
        (CTCB.SoLuong * CB.Gia) AS ThanhTien
    FROM HoaDonDoAn HD
        LEFT JOIN KhachHang KH ON KH.MaKH = HD.MaKH
        LEFT JOIN NhanVien NV ON NV.MaNV = HD.MaNV
        INNER JOIN ChiTietHoaDonCombo CTCB ON CTCB.MaHDDoAn = HD.MaHDDoAn
        INNER JOIN Combo CB ON CB.MaCombo = CTCB.MaCombo
    WHERE HD.MaHDDoAn = @MaHDDoAn
END
GO
exec sp_Report_ChiTietHoaDonDoAn 7
go


CREATE OR ALTER PROCEDURE sp_ThongKeSoLuongHang_TheoNam
   @Nam INT,
    @MaRap INT
AS
BEGIN
    SET NOCOUNT ON;

    -- ==========================
    -- 1) DOANH THU MÓN LẺ
    -- ==========================
    ;WITH DoAn AS (
        SELECT 
            MONTH(hd.NgayLap) AS Thang,
            SUM(ct.SoLuong * mh.GiaBan) AS DoanhThu
        FROM ChiTietHoaDonDoAn ct
        INNER JOIN HoaDonDoAn hd ON ct.MaHDDoAn = hd.MaHDDoAn
        INNER JOIN MatHang mh ON ct.MaHang = mh.MaHang
        INNER JOIN NhanVien nv ON hd.MaNV = nv.MaNV
        WHERE YEAR(hd.NgayLap) = @Nam
          AND nv.MaRap = @MaRap
        GROUP BY MONTH(hd.NgayLap)
    ),

    -- ==========================
    -- 2) DOANH THU COMBO
    -- ==========================
    ComboBan AS (
        SELECT 
            MONTH(hd.NgayLap) AS Thang,
            SUM(ctcb.SoLuong * cb.Gia) AS DoanhThu
        FROM ChiTietHoaDonCombo ctcb
        INNER JOIN HoaDonDoAn hd ON ctcb.MaHDDoAn = hd.MaHDDoAn
        INNER JOIN Combo cb ON ctcb.MaCombo = cb.MaCombo
        INNER JOIN NhanVien nv ON hd.MaNV = nv.MaNV
        WHERE YEAR(hd.NgayLap) = @Nam
          AND nv.MaRap = @MaRap
        GROUP BY MONTH(hd.NgayLap)
    )

    -- ==========================
    -- 3) GHÉP TỔNG DOANH THU
    -- ==========================
    SELECT 
        Thang = T.Thang,
        DoanhThu = ISNULL(da.DoanhThu, 0) 
                  + ISNULL(cb.DoanhThu, 0)
    FROM (
        -- Tạo bảng số 1–12 để đảm bảo luôn có đủ 12 tháng
        SELECT 1 AS Thang UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6
        UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9 UNION ALL SELECT 10 UNION ALL SELECT 11 UNION ALL SELECT 12
    ) AS T
    LEFT JOIN DoAn da ON da.Thang = T.Thang
    LEFT JOIN ComboBan cb ON cb.Thang = T.Thang
    ORDER BY T.Thang
END
GO
EXEC sp_ThongKeSoLuongHang_TheoNam
    @Nam = 2025,
    @MaRap = 1
go


CREATE OR ALTER PROCEDURE sp_ThongKeTongDoanhThuVePhimVaDoAn
    @Nam INT,         
    @MaRap INT = NULL 
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @NamBatDau INT = @Nam - 4;

    --------------------------------------
    -- 1) DOANH THU VÉ + COMBO KÈM VÉ
    --------------------------------------
    ;WITH DoanhThuVe AS (
        SELECT 
            YEAR(hdv.NgayLap) AS Nam,
            nv.MaRap,
            r.TenRap,
            SUM(lc.GiaVe + ISNULL(cb.Gia * 0.8, 0)) AS DoanhThu
        FROM HoaDonVe hdv
        INNER JOIN ChiTietHoaDonVe ctv ON hdv.MaHDVe = ctv.MaHDVe
        INNER JOIN LichChieu lc ON hdv.MaLichChieu = lc.MaLichChieu
        INNER JOIN NhanVien nv ON hdv.MaNV = nv.MaNV
        LEFT JOIN Combo cb ON hdv.MaCombo = cb.MaCombo
        INNER JOIN Rap r ON nv.MaRap = r.MaRap
        WHERE 
            YEAR(hdv.NgayLap) BETWEEN @NamBatDau AND @Nam
            AND (@MaRap IS NULL OR nv.MaRap = @MaRap)
        GROUP BY YEAR(hdv.NgayLap), nv.MaRap, r.TenRap
    ),

    --------------------------------------
    -- 2) DOANH THU ĐỒ ĂN (GỘP lẻ + combo)
    --------------------------------------
    DoanhThuDoAn AS (
        SELECT 
            YEAR(X.NgayLap) AS Nam,
            X.MaRap,
            X.TenRap,
            SUM(X.DoanhThu) AS DoanhThu
        FROM (
            ---- ĐỒ ĂN LẺ
            SELECT
                hd.NgayLap,
                nv.MaRap,
                r.TenRap,
                SUM(ct.SoLuong * mh.GiaBan) AS DoanhThu
            FROM ChiTietHoaDonDoAn ct
            INNER JOIN HoaDonDoAn hd ON ct.MaHDDoAn = hd.MaHDDoAn
            INNER JOIN MatHang mh ON ct.MaHang = mh.MaHang
            INNER JOIN NhanVien nv ON hd.MaNV = nv.MaNV
            INNER JOIN Rap r ON nv.MaRap = r.MaRap
            WHERE 
                YEAR(hd.NgayLap) BETWEEN @NamBatDau AND @Nam
                AND (@MaRap IS NULL OR nv.MaRap = @MaRap)
            GROUP BY hd.NgayLap, nv.MaRap, r.TenRap

            UNION ALL

            ---- COMBO QUẦY
            SELECT
                hd.NgayLap,
                nv.MaRap,
                r.TenRap,
                SUM(ctcb.SoLuong * cb.Gia) AS DoanhThu
            FROM ChiTietHoaDonCombo ctcb
            INNER JOIN HoaDonDoAn hd ON ctcb.MaHDDoAn = hd.MaHDDoAn
            INNER JOIN Combo cb ON ctcb.MaCombo = cb.MaCombo
            INNER JOIN NhanVien nv ON hd.MaNV = nv.MaNV
            INNER JOIN Rap r ON nv.MaRap = r.MaRap
            WHERE 
                YEAR(hd.NgayLap) BETWEEN @NamBatDau AND @Nam
                AND (@MaRap IS NULL OR nv.MaRap = @MaRap)
            GROUP BY hd.NgayLap, nv.MaRap, r.TenRap
        ) AS X
        GROUP BY YEAR(X.NgayLap), X.MaRap, X.TenRap
    )

    --------------------------------------
    -- 3) GHÉP 5 NĂM & TÍNH TỔNG
    --------------------------------------
     SELECT 
        Y.Nam,
        R.MaRap,
        R.TenRap,
        ISNULL(v.DoanhThu, 0) AS DoanhThuVe,
        ISNULL(d.DoanhThu, 0) AS DoanhThuDoAn,
        ISNULL(v.DoanhThu, 0) + ISNULL(d.DoanhThu, 0) AS TongNam
    FROM (
        SELECT @NamBatDau AS Nam
        UNION ALL SELECT @NamBatDau + 1
        UNION ALL SELECT @NamBatDau + 2
        UNION ALL SELECT @NamBatDau + 3
        UNION ALL SELECT @Nam
    ) Y
    CROSS JOIN Rap R -- kết hợp tất cả rạp với các năm
    LEFT JOIN DoanhThuVe v ON v.Nam = Y.Nam AND v.MaRap = R.MaRap
    LEFT JOIN DoanhThuDoAn d ON d.Nam = Y.Nam AND d.MaRap = R.MaRap
    WHERE (@MaRap IS NULL OR R.MaRap = @MaRap)
    ORDER BY R.TenRap, Y.Nam;

END
GO

EXEC sp_ThongKeTongDoanhThuVePhimVaDoAn 2025, 1
go



CREATE OR ALTER PROCEDURE sp_GetDanhSachMatHangTrongHoaDon
    @MaHDDoAn INT
AS
BEGIN
    SET NOCOUNT ON;

    /* ===============================
       HỢP NHẤT MÓN LẺ + MÓN COMBO
       =============================== */
    ;WITH TongHang AS (
        -- Món lẻ
        SELECT 
            mh.MaHang,
            mh.TenHang,
            mh.LoaiHang,
            mh.DonVi,
            mh.GiaNhap,
            mh.GiaBan,
            ctda.SoLuong AS SoLuong
        FROM ChiTietHoaDonDoAn ctda
        INNER JOIN MatHang mh ON ctda.MaHang = mh.MaHang
        WHERE ctda.MaHDDoAn = @MaHDDoAn

        UNION ALL

        -- Món trong combo
        SELECT
            mh.MaHang,
            mh.TenHang,
            mh.LoaiHang,
            mh.DonVi,
            mh.GiaNhap,
            mh.GiaBan,
            ctc.SoLuong * hdcb.SoLuong AS SoLuong
        FROM ChiTietHoaDonCombo hdcb
        INNER JOIN Combo cb ON cb.MaCombo = hdcb.MaCombo
        INNER JOIN ChiTietCombo ctc ON ctc.MaCombo = cb.MaCombo
        INNER JOIN MatHang mh ON mh.MaHang = ctc.MaHang
        WHERE hdcb.MaHDDoAn = @MaHDDoAn
    )

    /* ===============================
       GỘP THEO TÊN HÀNG
       =============================== */
    SELECT 
        MaHang,
        TenHang,
        LoaiHang,
        DonVi,
        GiaNhap,
        GiaBan,
        SUM(SoLuong) AS SoLuong
    FROM TongHang
    GROUP BY MaHang, TenHang, LoaiHang, DonVi, GiaNhap, GiaBan
    ORDER BY TenHang
END
GO
EXEC sp_GetDanhSachMatHangTrongHoaDon 1
GO

CREATE PROC sp_GetBangLuong
    @MaNV INT,
    @Thang INT = NULL,
    @Nam INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        BL.MaLuong,
        BL.BLID,
        BL.MaNV,
        NV.HoTen,
        BL.Thang,
        BL.Nam,
        BL.SoNgayCong,
        BL.TongSoGioLam,
        BL.TongGioTangCa,
        BL.TongPhutTre,
        BL.LuongTong
    FROM BangLuong BL
    INNER JOIN NhanVien NV ON NV.MaNV = BL.MaNV
    WHERE BL.MaNV = @MaNV
        AND (@Thang IS NULL OR BL.Thang = @Thang)
        AND (@Nam IS NULL OR BL.Nam = @Nam)
    ORDER BY BL.Nam DESC, BL.Thang DESC;
END
GO

