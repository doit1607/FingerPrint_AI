-- Insert Roles
INSERT INTO Roles (RoleName, RoleDescription) VALUES
('Admin', N'Quản trị viên hệ thống'),
('User', N'Người dùng thông thường'),
('Guest', N'Khách'),
('Support', N'Nhân viên hỗ trợ');
GO

-- Insert Test Categories
INSERT INTO TestCategories (CategoryName, CategoryCode, Description, DisplayOrder) VALUES
(N'MBTI - Phân Tích Tính Cách', 'MBTI', N'Trắc nghiệm tính cách MBTI 16 nhóm dựa trên lý thuyết của Carl Jung', 1),
(N'Holland-Định Hướng Nghề Nghiệp', 'HOLLAND', N'Khám phá nghề nghiệp phù hợp với năng lực và đam mê',  2),
(N'VARK', 'VARK', N'VARK', 3);

GO

-- Insert Tests for each category
DECLARE @MBTICategoryId UNIQUEIDENTIFIER = (SELECT CategoryId FROM TestCategories WHERE CategoryCode = 'mbti');
DECLARE @BrainCategoryId UNIQUEIDENTIFIER = (SELECT CategoryId FROM TestCategories WHERE CategoryCode = 'brain');
DECLARE @EQCategoryId UNIQUEIDENTIFIER = (SELECT CategoryId FROM TestCategories WHERE CategoryCode = 'eq');

INSERT INTO Tests (CategoryId, TestName, TestSlug, Description, DurationMinutes, TotalQuestions) VALUES
(@MBTICategoryId, N'Trắc Nghiệm VARK', 'vark', N'Bài test VARK tiêu chuẩn 16', 15, 20),
GO

INSERT INTO Services 
(ServiceName, ServiceSlug, Description, Price, Currency, Features, IsPopular, IsActive, DisplayOrder)
VALUES
(
    N'Gói Phân Tích Cơ Bản',
    N'goi-phan-tich-co-ban',
    N'Phân tích vân tay cơ bản, cung cấp thông tin tính cách và xu hướng nghề nghiệp.',
    299000,
    N'VND',
    N'Phân tích tính cách;Xu hướng nghề nghiệp;Báo cáo PDF',
    0,
    1,
    1
),
(
    N'Gói Phân Tích Nâng Cao',
    N'goi-phan-tich-nang-cao',
    N'Phân tích chuyên sâu vân tay bằng AI, bao gồm tính cách, nghề nghiệp và kỹ năng nổi trội.',
    599000,
    N'VND',
    N'Phân tích chuyên sâu;Gợi ý nghề nghiệp;Phân tích kỹ năng;Báo cáo chi tiết',
    1,
    1,
    2
),
(
    N'Gói Phân Tích Chuyên Gia',
    N'goi-phan-tich-chuyen-gia',
    N'Tư vấn 1-1 với chuyên gia kết hợp báo cáo AI chi tiết.',
    1299000,
    N'VND',
    N'Phân tích toàn diện;Tư vấn 1-1;Định hướng phát triển dài hạn;Báo cáo cao cấp',
    1,
    1,
    3
);
GO

INSERT INTO BlogCategories 
(CategoryName, CategorySlug, Description, DisplayOrder, IsActive)
VALUES
(N'Công nghệ', N'cong-nghe', N'Bài viết về công nghệ, phần mềm và xu hướng số', 1, 1),
(N'Giáo dục', N'giao-duc', N'Chia sẻ kiến thức học tập, kỹ năng và định hướng nghề nghiệp', 2, 1),
(N'Tin tức',  N'tin-tuc',  N'Cập nhật tin tức mới nhất trong và ngoài nước', 3, 1);
GO

PRINT '================================================';
PRINT 'FinAI Multi-Test System Database Created!';
PRINT '================================================';

GO