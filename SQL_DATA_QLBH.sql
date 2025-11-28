create database qlbanhang
-- drop database qlbanhang
use qlbanhang

create table NhapHang(
	MaNH char(5) PRIMARY KEY,
	NgayNhap date,
	TenNV nvarchar(50) not null,
	TongTien float not null check(TongTien >0),
	SoLuongNhap int not null check(SoLuongNhap >0),
	 
)

create table SanPham(
	MaSP char(5) PRIMARY KEY,
	TenSP nvarchar(50) not null,
	DonGia float not null check(DonGia >0),
	SoLuong int not null check(SoLuong >0),
	HanSuDung int not null check(HanSuDung >0),
	DonViTinh nvarchar(20),
	GiaNhap float not null check(GiaNhap >0)
	
);
create table CTPN(
	MaSP char(5),
	MaNH char(5),
	DonGiaNhap float not null check(DonGiaNhap >0),
	SoLuong int not null check(SoLuong >0),
	PRIMARY KEY (MaNH, MaSP),
    FOREIGN KEY (MaNH) REFERENCES NhapHang(MaNH),
    FOREIGN KEY (MaSP) REFERENCES SanPham(MaSP)

)
create table HoaDon(
	MaHD char(5) PRIMARY KEY,
	NgayLap date,
	TenNV nvarchar(50) not null
)
create table CTHD(
	MaHD char(5),
	MaSP char(5),
	DonGia float not null check(DonGia >0),
	SoLuong int not null check(SoLuong >0),
	ThanhTien float not null check(ThanhTien >0),

	PRIMARY KEY (MaHD, MaSP),
    FOREIGN KEY (MaHD) REFERENCES HoaDon(MaHD),
    FOREIGN KEY (MaSP) REFERENCES SanPham(MaSP)
)

INSERT INTO SanPham (MaSP, TenSP, DonGia, SoLuong, HanSuDung, DonViTinh, GiaNhap)
VALUES 
('SP01', N'Bánh Solite', 20000, 100, 12, N'thùng', 18000),
('SP02', N'Bánh gạo ONE ONE', 19000, 100, 12, N'thùng', 17000),
('SP03', N'Bánh Danisa', 150000, 30, 12, N'thùng', 140000),
('SP04', N'Bánh xốp Cosy', 16500, 20, 12, N'thùng', 16000),
('SP05', N'Bánh xốp Nabati socola', 34000, 50, 12, N'thùng', 33000),
('SP06', N'Bánh bông lan Custas', 16000, 60, 12, N'thùng', 15000),
('SP07', N'Bánh bông lan Bon', 23000, 50, 12, N'thùng', 22000),
('SP08', N'Bánh mì Sandwich Staff', 21000, 50, 12, N'thùng', 20000),
('SP09', N'Bánh quy LU', 67000, 50, 12, N'thùng', 65000),
('SP10', N'Bánh gạo Ichi', 22000, 50, 12, N'thùng', 21000);


INSERT INTO HoaDon (MaHD, NgayLap, TenNV)
VALUES
('HD001', '2025-11-01', N'Nguyễn Văn An'),
('HD002', '2025-11-02', N'Trần Thị Bích'),
('HD003', '2025-11-03', N'Huỳnh Thảo'),
('HD004', '2025-11-04', N'Trần Thị Bích'),
('HD005', '2025-11-05', N'Huỳnh Thảo');

INSERT INTO CTHD (MaHD, MaSP, DonGia, SoLuong, ThanhTien)
VALUES
('HD001', 'SP01', 20000, 2, 40000),
('HD001', 'SP02', 19000, 1, 19000),
('HD002', 'SP03', 150000, 1, 150000),
('HD002', 'SP05', 34000, 3, 102000),
('HD003', 'SP04', 16500, 4, 66000),
('HD003', 'SP06', 16000, 2, 32000),
('HD004', 'SP07', 23000, 2, 46000),
('HD004', 'SP08', 21000, 1, 21000),
('HD005', 'SP09', 67000, 1, 67000),
('HD005', 'SP10', 22000, 2, 44000);


INSERT INTO NhapHang (MaNH, NgayNhap, TenNV, SoLuongNhap, TongTien) VALUES
('NH01','2025-02-12',N'Nguyễn Văn An',13,2000),
('NH02','2025-02-12',N'Nguyễn Văn An',15,35000),
('NH03','2025-02-12',N'Nguyễn Văn An',13,150000),
('NH04','2025-02-12',N'Nguyễn Văn An',5,15444),
('NH05','2025-02-12',N'Trần Thị Bích',6,64455),
('NH06','2025-02-12',N'Huỳnh Thảo',8,145000),
('NH07','2025-02-12',N'Nguyễn Văn An',8,120000),
('NH08','2025-02-12',N'Nguyễn Văn An',7,25000),
('NH09','2025-02-12',N'Nguyễn Văn An',12,30000),
('NH10','2025-02-12',N'Nguyễn Văn An',12,150000);

INSERT INTO CTPN (MaPN, MaSP, DonGiaNhap, SoLuong) VALUES
('NH01','SP01',2000.0/13,13),
('NH02','SP02',35000.0/15,15),
('NH03','SP03',150000.0/13,13),
('NH04','SP04',15444.0/5,5),
('NH05','SP05',64455.0/6,6),
('NH06','SP06',145000.0/8,8),
('NH07','SP07',120000.0/8,8),
('NH08','SP08',25000.0/7,7),
('NH09','SP09',30000.0/12,12),
('NH10','SP10',150000.0/12,12);