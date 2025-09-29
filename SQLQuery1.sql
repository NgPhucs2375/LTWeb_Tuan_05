create database QL_NhanSu
use QL_NhanSU

create table Employee 
(
	Id int not null primary key,
	Names nvarchar(30),
	Gender nvarchar(4),
	City nvarchar(20),
	DepId int ,
	constraint FK_DeptID foreign key (DepId) references PhongBan(DepId) 
)


insert into Employee (Id,Names,Gender,City,DepId)
Values (1,N'Nguyễn Hải Yến',N'Nữ',N'Đà Lạt',1),
(2,N'Trương Mạnh Hùng',N'Nam',N'TP.HCM',2),
(3,N'Đinh Duy Nam',N'Nam',N'Thái Bình',3),
(4,N'Ngô Thị Nguyệt',N'Nữ',N'Long An',4),
(5,N'Đào Minh Châu',N'Nữ',N'Bạc Liêu',5),
(14,N'Phan Thị Ngọc Mai',N'Nữ',N'Bến Tre',1),
(15,N'Trương Nguyễn Quỳnh Anh',N'Nữ',N'TP.HCM',2),
(16,N'Lê Thành Liêm',N'Nam',N'TP.HCM',3)
;

Select * From Employee

create table PhongBan 
(
	DepId int not null primary key,
	NamePhong nvarchar(30),

)

insert into PhongBan(DepId,NamePhong)
Values (1,N'Khoa CNTT'),
(2,N'Khoa Ngoại Ngữ'),
(3,N'Khoa Tài Chính'),
(4,N'Khoa Thực Phẩm'),
(5,N'Phòng Đào Tạo');
Select * From PhongBan 