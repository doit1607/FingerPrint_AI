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

-- ============================================= 
-- Insert MBTI Personality Types (16 types)
-- ============================================= 
DECLARE @MBTICatId UNIQUEIDENTIFIER = (SELECT CategoryId FROM TestCategories WHERE CategoryCode = 'mbti');

INSERT INTO PersonalityTypes (CategoryId, TypeCode, TypeName, TypeNickname, Description, Strengths, Weaknesses, CareerPaths, FamousPersons) VALUES
-- Analysts
(@MBTICatId, 'INTJ', N'Kiến Trúc Sư', N'The Architect', N'Người có tầm nhìn chiến lược, sáng tạo và độc lập. Luôn tìm kiếm sự hoàn hảo trong mọi việc.', N'Tư duy logic mạnh mẽ, Khả năng lập kế hoạch xuất sắc, Độc lập và quyết đoán, Sáng tạo trong giải quyết vấn đề', N'Có thể quá phê phán, Khó khăn trong giao tiếp cảm xúc, Cầu toàn đến mức khắt khe, Thường bỏ qua chi tiết nhỏ', N'Kỹ sư, Nhà khoa học, Chuyên gia phân tích, Kiến trúc sư, Lập trình viên, Nhà tư vấn chiến lược', N'Elon Musk, Mark Zuckerberg, Isaac Newton'),
(@MBTICatId, 'INTP', N'Nhà Tư Duy', N'The Thinker', N'Người tư duy logic, sáng tạo và tò mò. Thích khám phá ý tưởng và lý thuyết mới.', N'Tư duy phân tích xuất sắc, Sáng tạo và đổi mới, Linh hoạt trong tư duy, Khách quan và logic', N'Thiếu tính thực tế, Khó khăn trong việc hoàn thành công việc, Tránh né xung đột, Có thể quá lý thuyết', N'Nhà nghiên cứu, Nhà phát minh, Lập trình viên, Nhà triết học, Nhà toán học, Nhà phân tích dữ liệu', N'Albert Einstein, Bill Gates, Ada Lovelace'),
(@MBTICatId, 'ENTJ', N'Người Chỉ Huy', N'The Commander', N'Lãnh đạo tự nhiên, quyết đoán và tham vọng. Giỏi tổ chức và điều phối mọi người.', N'Khả năng lãnh đạo mạnh mẽ, Tư duy chiến lược, Quyết đoán và tự tin, Hiệu quả trong tổ chức', N'Có thể quá độc đoán, Thiếu kiên nhẫn, Khó chấp nhận cảm xúc, Có thể quá khắt khe', N'Giám đốc điều hành, Doanh nhân, Luật sư, Quản lý dự án, Nhà tư vấn, Chuyên gia chiến lược', N'Steve Jobs, Margaret Thatcher, Napoleon Bonaparte'),
(@MBTICatId, 'ENTP', N'Người Tranh Luận', N'The Debater', N'Người đổi mới sáng tạo, thích thách thức và tranh luận. Luôn tìm kiếm cơ hội mới.', N'Sáng tạo và đổi mới, Khả năng giao tiếp xuất sắc, Linh hoạt và thích nghi, Tư duy nhanh nhạy', N'Thiếu tính kiên trì, Có thể gây tranh cãi, Khó tập trung lâu dài, Thiếu tính thực tế', N'Doanh nhân, Nhà sáng tạo nội dung, Marketing, Nhà tư vấn, Luật sư, Nhà phát minh', N'Mark Twain, Thomas Edison, Leonardo da Vinci');
-- ... (Thêm 12 type còn lại tương tự)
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