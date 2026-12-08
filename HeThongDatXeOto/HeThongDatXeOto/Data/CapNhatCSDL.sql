-- =================================================================================
-- SCRIPT KHỞI TẠO VÀ MỞ RỘNG CSDL HỆ THỐNG CHO THUÊ XE Ô TÔ DKD
-- Chạy trực tiếp trên App_Data\DatXe.mdf (LocalDB)
-- Bao gồm cấu trúc 11 bảng + mở rộng bảng Xe + bộ dữ liệu mẫu phong phú
-- =================================================================================

-- PHẦN 1: TẠO CẤU TRÚC GỐC (CarRentalDB.sql)
-- DROP TABLE IF EXISTS NhatKyKhoaTaiKhoan;
-- DROP TABLE IF EXISTS TroLyAI_LichSu;
-- DROP TABLE IF EXISTS DanhGia;
-- DROP TABLE IF EXISTS ChuyenDi;
-- DROP TABLE IF EXISTS ThanhToan;
-- DROP TABLE IF EXISTS DonDatXe;
-- DROP TABLE IF EXISTS BaoCao;
-- DROP TABLE IF EXISTS Xe;
-- DROP TABLE IF EXISTS QuanTriVien;
-- DROP TABLE IF EXISTS KhachHang;
-- DROP TABLE IF EXISTS NguoiDung;

CREATE TABLE NguoiDung (
    maNguoiDung INT PRIMARY KEY IDENTITY(1,1),
    tenDangNhap VARCHAR(50) NOT NULL UNIQUE,
    matKhau VARCHAR(255) NOT NULL,
    hoTen NVARCHAR(100) NOT NULL,
    trangThai VARCHAR(50) NOT NULL DEFAULT 'HOAT_DONG',
    lyDoKhoa NVARCHAR(255),
    ngayKhoa DATETIME
);

CREATE TABLE KhachHang (
    maNguoiDung INT PRIMARY KEY,
    soDienThoai VARCHAR(20) NOT NULL UNIQUE,
    cccd VARCHAR(20) UNIQUE NOT NULL,
    bangLaiXe VARCHAR(50) UNIQUE NOT NULL,
    diaChi NVARCHAR(255),
    FOREIGN KEY (maNguoiDung) REFERENCES NguoiDung(maNguoiDung) ON DELETE CASCADE
);

CREATE TABLE QuanTriVien (
    maNguoiDung INT PRIMARY KEY,
    maNhanVien VARCHAR(50) NOT NULL UNIQUE,
    FOREIGN KEY (maNguoiDung) REFERENCES NguoiDung(maNguoiDung) ON DELETE CASCADE
);

CREATE TABLE Xe (
    maXe INT PRIMARY KEY IDENTITY(1,1),
    bienSoXe VARCHAR(20) NOT NULL UNIQUE,
    mauXe NVARCHAR(50),
    giaThue DECIMAL(12, 2) NOT NULL,
    trangThai VARCHAR(50) DEFAULT 'SAN_SANG'
);

CREATE TABLE DonDatXe (
    maDatXe INT PRIMARY KEY IDENTITY(1,1),
    maNguoiDung INT NOT NULL,
    maXe INT NOT NULL,
    ngayTao DATETIME DEFAULT GETDATE(),
    ngayBatDau DATETIME,
    ngayKetThuc DATETIME,
    tongTien DECIMAL(12, 2),
    trangThai VARCHAR(50) DEFAULT 'CHO_THANH_TOAN',
    lyDoHuy NVARCHAR(255),
    FOREIGN KEY (maNguoiDung) REFERENCES KhachHang(maNguoiDung),
    FOREIGN KEY (maXe) REFERENCES Xe(maXe)
);

CREATE TABLE ThanhToan (
    maThanhToan INT PRIMARY KEY IDENTITY(1,1),
    maDatXe INT UNIQUE NOT NULL,
    soTien DECIMAL(12, 2),
    phuongThucThanhToan VARCHAR(50),
    trangThai VARCHAR(50),
    ngayThanhToan DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (maDatXe) REFERENCES DonDatXe(maDatXe)
);

CREATE TABLE ChuyenDi (
    maChuyenDi INT PRIMARY KEY IDENTITY(1,1),
    maDatXe INT UNIQUE NOT NULL,
    thoiGianBatDau DATETIME,
    thoiGianKetThuc DATETIME,
    trangThai VARCHAR(50),
    FOREIGN KEY (maDatXe) REFERENCES DonDatXe(maDatXe)
);

CREATE TABLE DanhGia (
    maDanhGia INT PRIMARY KEY IDENTITY(1,1),
    maChuyenDi INT NOT NULL,
    maNguoiDung INT NOT NULL,
    soSao INT CHECK (soSao BETWEEN 1 AND 5),
    binhLuan NVARCHAR(MAX),
    ngayTao DATETIME DEFAULT GETDATE(),
    trangThai VARCHAR(20) NOT NULL DEFAULT 'HIEN_THI',
    FOREIGN KEY (maChuyenDi) REFERENCES ChuyenDi(maChuyenDi),
    FOREIGN KEY (maNguoiDung) REFERENCES KhachHang(maNguoiDung),
    UNIQUE (maChuyenDi, maNguoiDung)
);

CREATE TABLE BaoCao (
    maBaoCao INT PRIMARY KEY IDENTITY(1,1),
    maNhanVienTao INT NOT NULL,
    loaiBaoCao NVARCHAR(100),
    ngayTao DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (maNhanVienTao) REFERENCES QuanTriVien(maNguoiDung)
);

CREATE TABLE NhatKyKhoaTaiKhoan (
    maNhatKy INT PRIMARY KEY IDENTITY(1,1),
    maKhachHang INT NOT NULL,
    maQuanTri INT NOT NULL,
    hanhDong VARCHAR(10) NOT NULL,
    lyDo NVARCHAR(255),
    thoiGian DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (maKhachHang) REFERENCES KhachHang(maNguoiDung),
    FOREIGN KEY (maQuanTri) REFERENCES QuanTriVien(maNguoiDung)
);

CREATE TABLE TroLyAI_LichSu (
    maCuocTroChuyen INT PRIMARY KEY IDENTITY(1,1),
    maNguoiDung INT,
    tinNhan NVARCHAR(MAX) NOT NULL,
    phanHoi NVARCHAR(MAX),
    thoiGianTao DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (maNguoiDung) REFERENCES NguoiDung(maNguoiDung)
);

-- PHẦN 2: MỞ RỘNG BẢNG XE & TROLYAI_LICHSU (Các cột NULL, an toàn với dữ liệu cũ)
ALTER TABLE Xe ADD
    hangXe NVARCHAR(50) NULL,
    soCho INT NULL,
    hinhAnh NVARCHAR(255) NULL,
    moTa NVARCHAR(500) NULL;

ALTER TABLE TroLyAI_LichSu ADD
    chuaTraLoiDuoc BIT NULL DEFAULT 0,
    soDienThoaiLienHe VARCHAR(20) NULL;

-- =================================================================================
-- PHẦN 3: DỮ LIỆU MẪU PHONG PHÚ (12 người dùng, 12 xe, 22 đơn, 12 đánh giá...)
-- =================================================================================

-- 3.1. NGƯỜI DÙNG (1..10: Khách hàng | 11..12: Quản trị viên)
INSERT INTO NguoiDung (tenDangNhap, matKhau, hoTen) VALUES
('minhtuan92',  '123456',   N'Nguyễn Minh Tuấn'),
('thuhapham',   '123456',   N'Trần Thị Thu Hà'),
('hungdang88',  '123456',   N'Đặng Văn Hùng'),
('lananh95',    '123456',   N'Lê Thị Lan Anh'),
('quocbao90',   '123456',   N'Phạm Quốc Bảo'),
('myduyen98',   '123456',   N'Võ Thị Mỹ Duyên'),
('hoangnam87',  '123456',   N'Huỳnh Hoàng Nam'),
('thaovy96',    '123456',   N'Ngô Thảo Vy'),
('ducthinh91',  '123456',   N'Bùi Đức Thịnh'),
('kimngan94',   '123456',   N'Đỗ Thị Kim Ngân'),
('admin',       'admin123', N'Quản trị viên'),
('quanly02',    'admin123', N'Lê Trần Công Đạt');

-- 3.2. KHÁCH HÀNG (maNguoiDung 1..10)
INSERT INTO KhachHang (maNguoiDung, soDienThoai, cccd, bangLaiXe, diaChi) VALUES
(1,  '0912345678', '048092004812', '480148291845', N'254 Nguyễn Văn Linh, P. Thạc Gián, Q. Thanh Khê, TP. Đà Nẵng'),
(2,  '0987654321', '048195019283', '480195019283', N'45 Lê Duẩn, P. Hải Châu 1, Q. Hải Châu, TP. Đà Nẵng'),
(3,  '0904771902', '048088007319', '480888007319', N'112 Võ Nguyên Giáp, P. Phước Mỹ, Q. Sơn Trà, TP. Đà Nẵng'),
(4,  '0935112233', '048195003412', '480195003412', N'88 Hoàng Diệu, P. Phước Ninh, Q. Hải Châu, TP. Đà Nẵng'),
(5,  '0905223344', '048090005521', '480090005521', N'19 Điện Biên Phủ, P. Chính Gián, Q. Thanh Khê, TP. Đà Nẵng'),
(6,  '0978334455', '048198006632', '480198006632', N'310 Ngũ Hành Sơn, P. Mỹ An, Q. Ngũ Hành Sơn, TP. Đà Nẵng'),
(7,  '0914556677', '048087007743', '480087007743', N'74 Cách Mạng Tháng 8, P. Khuê Trung, Q. Cẩm Lệ, TP. Đà Nẵng'),
(8,  '0966778899', '048196008854', '480196008854', N'156 Tôn Đức Thắng, P. Hòa Minh, Q. Liên Chiểu, TP. Đà Nẵng'),
(9,  '0903889900', '048091009965', '480091009965', N'22 Bạch Đằng, P. Thạch Thang, Q. Hải Châu, TP. Đà Nẵng'),
(10, '0944123789', '048194001176', '480194001176', N'67 Phạm Văn Đồng, P. An Hải Bắc, Q. Sơn Trà, TP. Đà Nẵng');

-- 3.3. QUẢN TRỊ VIÊN (maNguoiDung 11..12)
INSERT INTO QuanTriVien (maNguoiDung, maNhanVien) VALUES
(11, 'NV_001'),
(12, 'NV_002');

-- 3.4. KHO XE (12 xe đa dạng hãng, số chỗ 4/5/7, đầy đủ khoảng giá, 3 trạng thái & 12 ảnh thật)
INSERT INTO Xe (bienSoXe, mauXe, giaThue, trangThai, hangXe, soCho, hinhAnh, moTa) VALUES
('51H-482.19', N'Toyota Camry 2.5Q',        1450000, 'SAN_SANG',  N'Toyota',        5, N'~/Images/toyota.jpg',                 N'Sedan hạng D rộng rãi, vận hành êm ái, nội thất da cao cấp, phù hợp công tác và gia đình.'),
('51H-935.62', N'Kia Carnival Signature',   2100000, 'SAN_SANG',  N'Kia',           7, N'~/Images/kia.jpg',                    N'MPV 7 chỗ hạng sang, cửa trượt điện, khoang hành lý cực lớn, lý tưởng du lịch gia đình.'),
('51K-204.88', N'Mazda 3 Premium',           950000, 'SAN_SANG',  N'Mazda',         5, N'~/Images/Mazda.jpg',                  N'Sedan 5 chỗ thiết kế trẻ trung, tiết kiệm nhiên liệu, cảm giác lái linh hoạt trong phố.'),
('43A-512.34', N'Hyundai Accent AT',         750000, 'SAN_SANG',  N'Hyundai',       5, N'~/Images/Hyundai.jpg',                N'Sedan 5 chỗ số tự động nhỏ gọn, điều hòa mát sâu, chi phí thuê tiết kiệm cho nội thành Đà Nẵng.'),
('43A-628.90', N'Toyota Vios 1.5G',          800000, 'SAN_SANG',  N'Toyota',        5, N'~/Images/Toyota_Vios_15G.jpg',        N'Mẫu xe bền bỉ, dễ lái, tiêu hao nhiên liệu thấp, phù hợp di chuyển hằng ngày hoặc đi Hội An.'),
('43A-734.15', N'Honda City RS',             880000, 'DANG_THUE', N'Honda',         5, N'~/Images/HondaCityRS.jpg',            N'Sedan 5 chỗ thể thao, trang bị Honda Sensing, khoang sau rộng nhất phân khúc B.'),
('43A-845.22', N'Mitsubishi Xpander Cross', 1150000, 'SAN_SANG',  N'Mitsubishi',    7, N'~/Images/MitsubishiXpanderCross.jpg', N'MPV 7 chỗ gầm cao thực dụng, leo đèo Hải Vân và Bà Nà nhẹ nhàng, tiết kiệm xăng.'),
('43A-901.68', N'VinFast VF 8 Plus',        1650000, 'SAN_SANG',  N'VinFast',       5, N'~/Images/VinFastVF8Plus.jpg',         N'SUV điện 5 chỗ hiện đại, tăng tốc mượt mà, màn hình trung tâm lớn, hỗ trợ lái thông minh.'),
('43A-779.45', N'Hyundai SantaFe Cao cấp',  1850000, 'DANG_THUE', N'Hyundai',       7, N'~/Images/HyundaiSantaFeCaocap.jpg',   N'SUV 7 chỗ cửa sổ trời toàn cảnh, động cơ mạnh mẽ, phù hợp chuyến đi đường dài.'),
('43A-882.79', N'Ford Everest Titanium',    1950000, 'SAN_SANG',  N'Ford',          7, N'~/Images/FordEverestTitanium.jpg',    N'SUV 7 chỗ khung gầm chắc chắn, cách âm xuất sắc, an toàn cho cả đường đèo và cao tốc.'),
('43A-410.56', N'Kia Morning GT-Line',       650000, 'BAO_TRI',   N'Kia',           4, N'~/Images/KiaMorningGT-Line.jpg',      N'Hatchback 4 chỗ siêu gọn nhẹ, dễ đỗ xe trong trung tâm thành phố (đang bảo dưỡng định kỳ).'),
('43A-999.01', N'Mercedes-Benz C300 AMG',   3200000, 'SAN_SANG',  N'Mercedes-Benz', 5, N'~/Images/MercedesBenzC300AMG.jpg',    N'Sedan hạng sang đón đối tác, sự kiện, xe hoa; nội thất đèn viền Ambient Light đẳng cấp.');

-- 3.5. ĐƠN ĐẶT XE (22 đơn rải đều từ tháng 01/2026 đến tháng 11/2026, đủ 5 trạng thái)
INSERT INTO DonDatXe (maNguoiDung, maXe, ngayTao, ngayBatDau, ngayKetThuc, tongTien, trangThai, lyDoHuy) VALUES
-- 13 đơn ĐÃ HOÀN THÀNH (trải đều các tháng 1..11 để biểu đồ doanh thu đầy đặn)
(1,  1,  '2026-01-12 09:00:00', '2026-01-13 08:00:00', '2026-01-15 17:00:00', 4350000, 'DA_HOAN_THANH', NULL),
(3,  4,  '2026-02-05 10:15:00', '2026-02-06 08:00:00', '2026-02-09 12:00:00', 3000000, 'DA_HOAN_THANH', NULL),
(4,  7,  '2026-03-14 08:30:00', '2026-03-15 07:30:00', '2026-03-18 18:00:00', 4600000, 'DA_HOAN_THANH', NULL),
(5,  2,  '2026-04-28 11:00:00', '2026-04-29 08:00:00', '2026-05-02 12:00:00', 8400000, 'DA_HOAN_THANH', NULL),
(6,  3,  '2026-05-18 15:20:00', '2026-05-19 08:00:00', '2026-05-21 16:00:00', 2850000, 'DA_HOAN_THANH', NULL),
(8,  8,  '2026-06-09 09:40:00', '2026-06-10 08:00:00', '2026-06-13 12:00:00', 6600000, 'DA_HOAN_THANH', NULL),
(9,  10, '2026-07-11 13:10:00', '2026-07-12 07:00:00', '2026-07-15 19:00:00', 7800000, 'DA_HOAN_THANH', NULL),
(1,  3,  '2026-08-13 10:00:00', '2026-08-14 08:00:00', '2026-08-16 12:00:00', 2850000, 'DA_HOAN_THANH', NULL),
(10, 12, '2026-09-01 08:45:00', '2026-09-02 08:00:00', '2026-09-04 12:00:00', 9600000, 'DA_HOAN_THANH', NULL),
(1,  2,  '2026-10-07 14:00:00', '2026-10-08 08:00:00', '2026-10-11 12:00:00', 8400000, 'DA_HOAN_THANH', NULL),
(4,  5,  '2026-10-20 09:20:00', '2026-10-21 08:00:00', '2026-10-23 18:00:00', 2400000, 'DA_HOAN_THANH', NULL),
(5,  1,  '2026-11-04 11:30:00', '2026-11-05 08:00:00', '2026-11-08 12:00:00', 5800000, 'DA_HOAN_THANH', NULL),
-- Đơn #13 của minhtuan92 đã hoàn thành nhưng CHƯA có ChuyenDi/DanhGia (dùng để test nút Đánh giá tự tạo ChuyenDi)
(1,  7,  '2026-11-12 08:15:00', '2026-11-13 08:00:00', '2026-11-15 12:00:00', 3450000, 'DA_HOAN_THANH', NULL),

-- 2 đơn ĐANG DI CHUYỂN (khớp xe #6 Honda City RS và xe #9 Hyundai SantaFe đang DANG_THUE)
(3,  6,  '2026-11-25 09:00:00', '2026-11-26 08:00:00', '2026-11-29 18:00:00', 3520000, 'DANG_DI_CHUYEN', NULL),
(9,  9,  '2026-11-26 10:30:00', '2026-11-27 07:30:00', '2026-11-30 17:00:00', 7400000, 'DANG_DI_CHUYEN', NULL),

-- 2 đơn ĐÃ XÁC NHẬN (lịch sắp tới)
(6,  8,  '2026-11-26 14:15:00', '2026-12-01 08:00:00', '2026-12-03 18:00:00', 4950000, 'DA_XAC_NHAN', NULL),
(10, 2,  '2026-11-27 08:20:00', '2026-12-05 08:00:00', '2026-12-07 18:00:00', 6300000, 'DA_XAC_NHAN', NULL),

-- 2 đơn CHỜ THANH TOÁN (dùng để test ThanhToan VietQR và nút Duyệt/Hủy)
(1,  1,  '2026-11-27 09:30:00', '2026-12-02 08:00:00', '2026-12-04 12:00:00', 4350000, 'CHO_THANH_TOAN', NULL),
(8,  5,  '2026-11-27 11:00:00', '2026-12-03 08:00:00', '2026-12-05 12:00:00', 2400000, 'CHO_THANH_TOAN', NULL),

-- 3 đơn ĐÃ HỦY (có lý do hủy rõ ràng)
(2,  4,  '2026-07-22 16:00:00', '2026-07-24 08:00:00', '2026-07-26 12:00:00', 2250000, 'DA_HUY', N'Khách hàng thay đổi lịch trình công tác'),
(7,  10, '2026-09-15 10:00:00', '2026-09-16 08:00:00', '2026-09-18 12:00:00', 5850000, 'DA_HUY', N'Quá hạn thanh toán đặt giữ xe'),
(4,  3,  '2026-11-18 19:10:00', '2026-11-20 08:00:00', '2026-11-21 18:00:00', 1900000, 'DA_HUY', N'Khách hàng tự hủy trước khi thanh toán');

-- 3.6. THANH TOÁN (đủ 4 phương thức: CHUYEN_KHOAN, THE, VI_DIEN_TU, TIEN_MAT)
INSERT INTO ThanhToan (maDatXe, soTien, phuongThucThanhToan, trangThai, ngayThanhToan) VALUES
(1,  4350000, 'CHUYEN_KHOAN', 'DA_THANH_TOAN',  '2026-01-12 09:05:00'),
(2,  3000000, 'TIEN_MAT',     'DA_THANH_TOAN',  '2026-02-06 08:00:00'),
(3,  4600000, 'CHUYEN_KHOAN', 'DA_THANH_TOAN',  '2026-03-14 08:35:00'),
(4,  8400000, 'THE',          'DA_THANH_TOAN',  '2026-04-28 11:04:00'),
(5,  2850000, 'VI_DIEN_TU',   'DA_THANH_TOAN',  '2026-05-18 15:25:00'),
(6,  6600000, 'CHUYEN_KHOAN', 'DA_THANH_TOAN',  '2026-06-09 09:44:00'),
(7,  7800000, 'THE',          'DA_THANH_TOAN',  '2026-07-11 13:16:00'),
(8,  2850000, 'VI_DIEN_TU',   'DA_THANH_TOAN',  '2026-08-13 10:03:00'),
(9,  9600000, 'CHUYEN_KHOAN', 'DA_THANH_TOAN',  '2026-09-01 08:50:00'),
(10, 8400000, 'THE',          'DA_THANH_TOAN',  '2026-10-07 14:05:00'),
(11, 2400000, 'TIEN_MAT',     'DA_THANH_TOAN',  '2026-10-21 08:05:00'),
(12, 5800000, 'CHUYEN_KHOAN', 'DA_THANH_TOAN',  '2026-11-04 11:36:00'),
(13, 3450000, 'CHUYEN_KHOAN', 'DA_THANH_TOAN',  '2026-11-12 08:22:00'),
(14, 3520000, 'VI_DIEN_TU',   'DA_THANH_TOAN',  '2026-11-25 09:08:00'),
(15, 7400000, 'CHUYEN_KHOAN', 'DA_THANH_TOAN',  '2026-11-26 10:35:00'),
(16, 4950000, 'CHUYEN_KHOAN', 'DA_THANH_TOAN',  '2026-11-26 14:20:00'),
(17, 6300000, 'THE',          'DA_THANH_TOAN',  '2026-11-27 08:25:00'),
(18, 4350000, 'CHUYEN_KHOAN', 'CHO_THANH_TOAN', NULL),
(19, 2400000, 'TIEN_MAT',     'CHO_THANH_TOAN', NULL),
(20, 2250000, 'CHUYEN_KHOAN', 'CHO_THANH_TOAN', NULL),
(21, 5850000, 'CHUYEN_KHOAN', 'CHO_THANH_TOAN', NULL),
(22, 1900000, 'VI_DIEN_TU',   'CHO_THANH_TOAN', NULL);

-- 3.7. CHUYẾN ĐI (12 chuyến tương ứng đơn 1..12; riêng đơn #13 để trống để test tự tạo khi đánh giá)
INSERT INTO ChuyenDi (maDatXe, thoiGianBatDau, thoiGianKetThuc, trangThai) VALUES
(1,  '2026-01-13 08:05:00', '2026-01-15 16:45:00', 'DA_HOAN_THANH'),
(2,  '2026-02-06 08:10:00', '2026-02-09 11:50:00', 'DA_HOAN_THANH'),
(3,  '2026-03-15 07:35:00', '2026-03-18 17:40:00', 'DA_HOAN_THANH'),
(4,  '2026-04-29 08:00:00', '2026-05-02 11:30:00', 'DA_HOAN_THANH'),
(5,  '2026-05-19 08:15:00', '2026-05-21 15:50:00', 'DA_HOAN_THANH'),
(6,  '2026-06-10 08:05:00', '2026-06-13 11:40:00', 'DA_HOAN_THANH'),
(7,  '2026-07-12 07:10:00', '2026-07-15 18:30:00', 'DA_HOAN_THANH'),
(8,  '2026-08-14 08:05:00', '2026-08-16 11:50:00', 'DA_HOAN_THANH'),
(9,  '2026-09-02 08:00:00', '2026-09-04 11:45:00', 'DA_HOAN_THANH'),
(10, '2026-10-08 08:10:00', '2026-10-11 11:45:00', 'DA_HOAN_THANH'),
(11, '2026-10-21 08:00:00', '2026-10-23 17:30:00', 'DA_HOAN_THANH'),
(12, '2026-11-05 08:12:00', '2026-11-08 11:55:00', 'DA_HOAN_THANH');

-- 3.8. ĐÁNH GIÁ (12 đánh giá từ 2..5 sao, gồm 10 HIEN_THI và 2 DA_AN để test AdminDanhGia)
INSERT INTO DanhGia (maChuyenDi, maNguoiDung, soSao, binhLuan, ngayTao, trangThai) VALUES
(1,  1,  5, N'Toyota Camry chạy rất đầm và êm, nội thất thơm sạch, nhân viên giao xe đúng giờ.', '2026-01-16 09:00:00', 'HIEN_THI'),
(2,  3,  5, N'Hyundai Accent tiết kiệm xăng, đi phố Đà Nẵng - Hội An rất gọn nhẹ.',                '2026-02-10 10:30:00', 'HIEN_THI'),
(3,  4,  4, N'Xpander Cross chở đủ 7 người và hành lý thoải mái, gầm cao đi đèo yên tâm.',       '2026-03-19 08:45:00', 'HIEN_THI'),
(4,  5,  5, N'Kia Carnival quá rộng và sang, cả gia đình đi chơi lễ 30/4 cực kỳ thích.',         '2026-05-03 14:20:00', 'HIEN_THI'),
(5,  6,  4, N'Mazda 3 đẹp, lái sướng tay, thủ tục nhận xe bằng CCCD mất chưa tới 5 phút.',       '2026-05-22 11:10:00', 'HIEN_THI'),
(6,  8,  5, N'Trải nghiệm xe điện VinFast VF 8 rất thú vị, xe mới tinh, pin đầy khi nhận.',      '2026-06-14 09:15:00', 'HIEN_THI'),
(7,  9,  5, N'Ford Everest khỏe, cách âm tốt, đi đường dài không mệt. Rất đáng tiền!',           '2026-07-16 16:00:00', 'HIEN_THI'),
(8,  1,  4, N'Xe tốt, giá hợp lý, hỗ trợ thanh toán nhanh gọn.',                                 '2026-08-17 09:00:00', 'HIEN_THI'),
(9,  10, 5, N'Mercedes C300 cực sang trọng, đón đối tác rất chuyên nghiệp. Sẽ ủng hộ DKD tiếp.', '2026-09-05 13:40:00', 'HIEN_THI'),
(10, 1,  5, N'Xe sạch sẽ, chạy êm, nhận trả xe tại 254 Nguyễn Văn Linh rất tiện.',               '2026-10-12 10:00:00', 'HIEN_THI'),
(11, 4,  3, N'Xe ổn nhưng hôm nhận xe trời mưa nên chờ kiểm tra biên bản hơi lâu chút.',         '2026-10-24 15:20:00', 'DA_AN'),
(12, 5,  2, N'Bình luận quảng cáo không liên quan dịch vụ - đã bị quản trị viên ẩn.',            '2026-11-09 08:30:00', 'DA_AN');

-- 3.9. BÁO CÁO ĐÃ LƯU (6 báo cáo theo tháng/quý)
INSERT INTO BaoCao (maNhanVienTao, loaiBaoCao, ngayTao) VALUES
(11, N'Báo cáo doanh thu Quý 1/2026',          '2026-04-01 09:00:00'),
(12, N'Báo cáo doanh thu Quý 2/2026',          '2026-07-01 09:15:00'),
(11, N'Thống kê lượt thuê xe mùa hè 06-08/2026','2026-09-01 10:00:00'),
(12, N'Báo cáo doanh thu Quý 3/2026',          '2026-10-01 09:30:00'),
(11, N'Doanh thu tháng 10/2026',               '2026-11-01 08:45:00'),
(12, N'Tổng hợp tình hình đặt xe tháng 11/2026','2026-11-27 17:00:00');

-- 3.10. KHÓA TÀI KHOẢN & NHẬT KÝ KHÓA / MỞ KHÓA (2 tài khoản đang BI_KHOA + 1 lần từng mở khóa)
UPDATE NguoiDung
SET trangThai = 'BI_KHOA',
    lyDoKhoa = N'Trả xe trễ nhiều lần, chưa thanh toán phí phát sinh',
    ngayKhoa = '2026-11-10 09:00:00'
WHERE maNguoiDung = 2;

UPDATE NguoiDung
SET trangThai = 'BI_KHOA',
    lyDoKhoa = N'Đặt giữ xe nhiều lần nhưng không thanh toán và không liên hệ hủy',
    ngayKhoa = '2026-11-19 14:30:00'
WHERE maNguoiDung = 7;

INSERT INTO NhatKyKhoaTaiKhoan (maKhachHang, maQuanTri, hanhDong, lyDo, thoiGian) VALUES
(3, 11, 'KHOA',    N'Tạm khóa xác minh thông tin giấy phép lái xe mới gia hạn',                 '2026-03-01 10:00:00'),
(3, 11, 'MO_KHOA', N'Khách hàng đã bổ sung GPLX hợp lệ tại văn phòng DKD',                      '2026-03-02 09:15:00'),
(2, 11, 'KHOA',    N'Trả xe trễ nhiều lần, chưa thanh toán phí phát sinh',                      '2026-11-10 09:00:00'),
(7, 12, 'KHOA',    N'Đặt giữ xe nhiều lần nhưng không thanh toán và không liên hệ hủy',         '2026-11-19 14:30:00');

-- 3.11. LỊCH SỬ TRỢ LÝ AI (cả khách vãng lai maNguoiDung = NULL và khách đã đăng nhập)
INSERT INTO TroLyAI_LichSu (maNguoiDung, tinNhan, phanHoi, thoiGianTao) VALUES
(NULL, N'Tôi cần thuê xe 7 chỗ đi Bà Nà 3 ngày',
       N'Gợi ý xe 7 chỗ phù hợp tại DKD: Mitsubishi Xpander Cross (1.150.000đ/ngày → 3 ngày khoảng 3.450.000đ), Ford Everest Titanium (1.950.000đ/ngày), Kia Carnival Signature (2.100.000đ/ngày).',
       '2026-11-20 09:12:00'),
(NULL, N'Địa chỉ nhận xe DKD ở đâu?',
       N'Điểm giao nhận xe chính của DKD đặt tại: 254 Nguyễn Văn Linh, P. Thạc Gián, Quận Thanh Khê, TP. Đà Nẵng (07:00 – 21:00 hằng ngày, Hotline: 1900 6868).',
       '2026-11-21 15:40:00'),
(1,    N'Camry còn trống ngày 02/12 không?',
       N'Xe Toyota Camry 2.5Q hiện đang có đơn đặt từ 02/12 08:00 đến 04/12 12:00. Bạn có thể tham khảo Mazda 3 Premium hoặc VinFast VF 8 Plus nhé.',
       '2026-11-26 10:05:00'),
(1,    N'Thủ tục thuê xe cần giấy tờ gì?',
       N'Bạn chỉ cần mang CCCD gắn chip bản gốc và Giấy phép lái xe ô tô (B1/B2 trở lên), hỗ trợ thanh toán VietQR BIDV, thẻ, ví điện tử hoặc tiền mặt khi nhận xe.',
       '2026-11-26 10:07:00'),
(3,    N'Có xe nào dưới 1 triệu không?',
       N'Các mẫu xe dưới 1.000.000đ/ngày tại DKD: Hyundai Accent AT (750.000đ/ngày), Toyota Vios 1.5G (800.000đ/ngày), Mazda 3 Premium (950.000đ/ngày).',
       '2026-11-27 08:30:00'),
(4,    N'Thuê xe đi đón đối tác sang trọng nên chọn xe nào?',
       N'Bạn có thể chọn Mercedes-Benz C300 AMG (3.200.000đ/ngày) hoặc Toyota Camry 2.5Q (1.450.000đ/ngày), cả hai đều đang sẵn sàng tại bãi xe Đà Nẵng.',
       '2026-11-27 11:20:00');
