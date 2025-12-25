CREATE DATABASE FinAI_DB;
USE FinAI_DB;

CREATE TABLE Roles (
    RoleId INT IDENTITY PRIMARY KEY,
    RoleName NVARCHAR(50) UNIQUE,
    Description NVARCHAR(255)
);

CREATE TABLE Users (
    UserId INT IDENTITY PRIMARY KEY,
	RoleId INT NOT NULL,
	FirstName NVARCHAR(100),
	LastName NVARCHAR(100),
    Email NVARCHAR(100) UNIQUE,
	PhoneNumber NVARCHAR(100) UNIQUE,
    PasswordHash NVARCHAR(255),
    Gender NVARCHAR(10),
    DateOfBirth DATE,
    CreatedAt DATETIME DEFAULT GETDATE(),
	FOREIGN KEY (RoleId) REFERENCES Roles(RoleId)
);

INSERT INTO Roles (RoleName, Description)
VALUES
(N'Admin', N'Quản trị hệ thống'),
(N'Customer', N'Người dùng thông thường'),
(N'Moderator', N'Kiểm duyệt nội dung');


INSERT INTO Users
(RoleId, FirstName, LastName, Email, PhoneNumber, PasswordHash, Gender, DateOfBirth)
VALUES
-- Admin
(1, N'Nguyễn', N'Quản Trị', 'admin@finai.com', '0900000001',
 '123', N'Nam', '1990-01-01'),

-- User 1
(2, N'Trần', N'Văn A', 'user1@finai.com', '0900000002',
 '123', N'Nam', '1998-05-20'),

-- User 2
(2, N'Lê', N'Thị B', 'user2@finai.com', '0900000003',
 '123', N'Nữ', '2000-08-15'),

-- Moderator
(3, N'Phạm', N'Kiểm Duyệt', 'mod@finai.com', '0900000004',
 '123', N'Nam', '1995-03-10');
