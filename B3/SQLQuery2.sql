create database QL_DTDD1
use QL_DTDD1

create table KhachHang 
(
	MaKH int not null primary key,
	HoTen nvarchar(30) ,
	DienThoai nvarchar(10),
	GioiTinh nvarchar(4),
	SoThich nvarchar(30),
	Email nvarchar(30),
	Matkhau nvarchar(30),
)

create table SanPham
(
	MaSP int not null primary key,
	TenSP nvarchar(50),
	DuongDan nvarchar(60),
	Gia int,
	Mota nvarchar(50),
	MaLoai int
)

create table GioHang
(
	MaGH int not null ,
	MaKH int not null,
	MaSP int not null,
	SoLuong int ,
	Ngay Date,
	constraint PK_GioHang primary key (MaGH,MaKH,MaSP),
	constraint FK_MaKH foreign key (MaKH) references KhachHang(MaKH),
	constraint FK_MaSP foreign key (MaSP) references SanPham(MaSP)

)

create table Loai
(
	MaLoai int not null primary key,
	TenLoai nvarchar(50)
)

INSERT INTO KhachHang (MaKH, HoTen, DienThoai, GioiTinh, SoThich, Email, Matkhau)
VALUES 
(1, N'Nguyễn Văn A', '0912345678', N'Nam', N'Xem phim', 'vana@example.com', '123456'),
(2, N'Trần Thị B', '0987654321', N'Nữ', N'Mua sắm', 'thib@example.com', 'abcdef'),
(3, N'Lê Văn C', '0978123456', N'Nam', N'Đọc sách', 'vanc@example.com', 'pass123');


INSERT INTO Loai (MaLoai, TenLoai)
VALUES
(1, N'Nokia'),
(2, N'SamSung'),
(3, N'Motorolla'),
(4, N'LG'),
(5, N'Oppo'),
(6, N'Iphone'),
(7, N'BPhone');


INSERT INTO SanPham (MaSP, TenSP, DuongDan, Gia, Mota, MaLoai)
VALUES
(1, N'N70', N'/images/dell.jpg', 20000000, N'Nâng cấp BN', 1),
(2, N'N72', N'/images/iphone15.jpg', 21000000, N'Nâng cấp BN,2 màu Đen,Xám', 1),
(3, N'N6030', N'/images/logitech.jpg', 3000000, N'Nâng cấp BN,Gấp', 1),
(4, N'N6200', N'/images/dell2.jpg', 32000000, N'Nâng cấp BN,2 màu Đen,Xám,Đỏ,Bạc', 1),
(5, N'GalaxyA6', N'/images/dell3.jpg', 52000000, N'Nâng cấp BN,2 màu Đen,Xám,Đỏ,Bạc', 2),
(6, N'GalaxyA9', N'/images/dell4.jpg', 55000000, N'Nâng cấp BN,2 màu Đen,Xám,Đỏ,Bạc', 2),
(7, N'GalaxyJ5', N'/images/dell5.jpg', 60000000, N'Nâng cấp BN,2 màu Đen,Xám,Đỏ,Bạc', 2),
(8, N'MotoES', N'/images/dell6.jpg', 23000000, N'Unlimited Extra', 3),
(9, N'MotoG7', N'/images/dell7.jpg', 80000000, N'Unlimited Extra', 3);


INSERT INTO GioHang (MaGH, MaKH, MaSP, SoLuong, Ngay)
VALUES
(1, 1, 1, 1, '2025-09-27'),
(1, 1, 3, 2, '2025-09-27'),
(2, 2, 2, 1, '2025-09-27');
