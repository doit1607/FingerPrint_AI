USE master;
GO

-- Drop database if exists
IF EXISTS (SELECT name FROM sys.databases WHERE name = N'FinAI_DB')
BEGIN
    ALTER DATABASE FinAI_DB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE FinAI_DB;
END
GO

-- Create database
CREATE DATABASE FinAI_DB
GO

USE FinAI_DB;
GO

-- ============================================= 
-- CORE TABLES (Unchanged)
-- ============================================= 
CREATE TABLE Roles (
    RoleId INT IDENTITY(1,1) PRIMARY KEY,
    RoleName NVARCHAR(50) NOT NULL UNIQUE,
    RoleDescription NVARCHAR(500),
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    CONSTRAINT CK_Roles_RoleName CHECK (RoleName IN ('Admin', 'User', 'Guest', 'Support'))
);
GO

CREATE TABLE Users (
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    Email NVARCHAR(255) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(MAX) NOT NULL,
    FirstName NVARCHAR(100) NOT NULL,
    LastName NVARCHAR(100) NOT NULL,
    PhoneNumber NVARCHAR(20),
    Gender NVARCHAR(20),
    DateOfBirth DATE,
    AvatarUrl NVARCHAR(500),
    RoleId INT NOT NULL DEFAULT 2,
    IsActive BIT NOT NULL DEFAULT 1,
    EmailConfirmed BIT NOT NULL DEFAULT 0,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    LastLoginAt DATETIME2,
    CONSTRAINT FK_Users_Roles FOREIGN KEY (RoleId) REFERENCES Roles(RoleId),
    CONSTRAINT CK_Users_Email CHECK (Email LIKE '%@%')
);
GO

CREATE TABLE RefreshTokens (
    TokenId INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    Token NVARCHAR(500) NOT NULL UNIQUE,
    ExpiresAt DATETIME2 NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    IsRevoked BIT NOT NULL DEFAULT 0,
    RevokedAt DATETIME2,
    CONSTRAINT FK_RefreshTokens_Users FOREIGN KEY (UserId) REFERENCES Users(UserId) ON DELETE CASCADE
);
GO

-- ============================================= 
-- BLOG TABLES (Unchanged)
-- ============================================= 
CREATE TABLE BlogCategories (
    CategoryId INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(100) NOT NULL UNIQUE,
    CategorySlug NVARCHAR(100) NOT NULL UNIQUE,
    Description NVARCHAR(500),
    DisplayOrder INT NOT NULL DEFAULT 0,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT GETDATE()
);
GO

CREATE TABLE BlogPosts (
    PostId INT IDENTITY(1,1) PRIMARY KEY,
    CategoryId INT NOT NULL,
    AuthorId INT NOT NULL,
    Title NVARCHAR(500) NOT NULL,
    Slug NVARCHAR(500) NOT NULL UNIQUE,
    Excerpt NVARCHAR(1000),
    Content NVARCHAR(MAX) NOT NULL,
    FeaturedImageUrl NVARCHAR(500),
    ReadTime NVARCHAR(50),
    ViewCount INT NOT NULL DEFAULT 0,
    LikeCount INT NOT NULL DEFAULT 0,
    Status NVARCHAR(20) NOT NULL DEFAULT 'Draft',
    IsFeatured BIT NOT NULL DEFAULT 0,
    PublishedAt DATETIME2,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_BlogPosts_Categories FOREIGN KEY (CategoryId) REFERENCES BlogCategories(CategoryId),
    CONSTRAINT FK_BlogPosts_Users FOREIGN KEY (AuthorId) REFERENCES Users(UserId),
    CONSTRAINT CK_BlogPosts_Status CHECK (Status IN ('Draft', 'Published', 'Archived'))
);
GO

CREATE TABLE BlogComments (
    CommentId INT IDENTITY(1,1) PRIMARY KEY,
    PostId INT NOT NULL,
    UserId INT NOT NULL,
    ParentCommentId INT,
    Content NVARCHAR(2000) NOT NULL,
    IsApproved BIT NOT NULL DEFAULT 0,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_BlogComments_Posts FOREIGN KEY (PostId) REFERENCES BlogPosts(PostId) ON DELETE CASCADE,
    CONSTRAINT FK_BlogComments_Users FOREIGN KEY (UserId) REFERENCES Users(UserId),
    CONSTRAINT FK_BlogComments_ParentComment FOREIGN KEY (ParentCommentId) REFERENCES BlogComments(CommentId)
);
GO

CREATE TABLE Services (
    ServiceId INT IDENTITY(1,1) PRIMARY KEY,
    ServiceName NVARCHAR(200) NOT NULL,
    ServiceSlug NVARCHAR(200) NOT NULL UNIQUE,
    Description NVARCHAR(1000),
    Price DECIMAL(18,2) NOT NULL,
	DurationDay INT NULL,
	ServiceType NVARCHAR(50) NULL,
    Currency NVARCHAR(10) NOT NULL DEFAULT 'VND',
    Features NVARCHAR(MAX),
    IsPopular BIT NOT NULL DEFAULT 0,
    IsActive BIT NOT NULL DEFAULT 1,
    DisplayOrder INT NOT NULL DEFAULT 0,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT GETDATE()
);
GO

CREATE TABLE UserSubscriptions (
    SubscriptionId INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    ServiceId INT NOT NULL,
    Status NVARCHAR(50) NOT NULL DEFAULT 'Pending',
    SubscribedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    ExpiresAt DATETIME2 NULL,
    CancelledAt DATETIME2 NULL,
    PaidAmount DECIMAL(18,2) NOT NULL,
    PaymentMethod NVARCHAR(50) NULL,
    PaymentTransactionId NVARCHAR(200) NULL,
    AutoRenew BIT NOT NULL DEFAULT 0,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_UserSubscriptions_Users FOREIGN KEY (UserId) REFERENCES Users(UserId),
    CONSTRAINT FK_UserSubscriptions_Services FOREIGN KEY (ServiceId) REFERENCES Services(ServiceId),
    CONSTRAINT CK_UserSubscriptions_Status CHECK (Status IN ('Pending', 'Active', 'Expired', 'Cancelled'))
);
GO

CREATE TABLE Payments (
    PaymentId INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    SubscriptionId INT NULL,
    Amount DECIMAL(18,2) NOT NULL,
    Currency NVARCHAR(10) NOT NULL DEFAULT 'VND',
    PaymentMethod NVARCHAR(50) NOT NULL,
    Status NVARCHAR(50) NOT NULL DEFAULT 'Pending',
    TransactionId NVARCHAR(200) NULL,
    PaymentGateway NVARCHAR(50) NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    CompletedAt DATETIME2 NULL,
    FailureReason NVARCHAR(500) NULL,
    Notes NVARCHAR(MAX) NULL,
    CONSTRAINT FK_Payments_Users FOREIGN KEY (UserId) REFERENCES Users(UserId),
    CONSTRAINT FK_Payments_Subscriptions FOREIGN KEY (SubscriptionId) REFERENCES UserSubscriptions(SubscriptionId),
    CONSTRAINT CK_Payments_Status CHECK (Status IN ('Pending', 'Completed', 'Failed', 'Refunded'))
);
GO

CREATE TABLE SubscriptionHistories (
    HistoryId INT IDENTITY(1,1) PRIMARY KEY,
    SubscriptionId INT NOT NULL,
    Action NVARCHAR(50) NOT NULL,
    OldStatus NVARCHAR(50) NULL,
    NewStatus NVARCHAR(50) NULL,
    Reason NVARCHAR(500) NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    PerformedByUserId INT NULL,
    CONSTRAINT FK_SubscriptionHistory_Subscriptions FOREIGN KEY (SubscriptionId) REFERENCES UserSubscriptions(SubscriptionId),
    CONSTRAINT FK_SubscriptionHistory_Users FOREIGN KEY (PerformedByUserId) REFERENCES Users(UserId),
    CONSTRAINT CK_SubscriptionHistory_Action CHECK (Action IN ('Created', 'Renewed', 'Cancelled', 'Expired', 'Upgraded', 'Downgraded'))
);
GO

CREATE TABLE Messages (
    MessageId INT IDENTITY(1,1) PRIMARY KEY,
    SenderId INT NOT NULL,
    ReceiverId INT,
    Content NVARCHAR(MAX) NOT NULL,
    AttachmentUrl NVARCHAR(500),
    IsRead BIT NOT NULL DEFAULT 0,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Messages_Sender FOREIGN KEY (SenderId) REFERENCES Users(UserId),
    CONSTRAINT FK_Messages_Receiver FOREIGN KEY (ReceiverId) REFERENCES Users(UserId)
);
GO

-- ============================================= 
-- ⭐ NEW: MULTI-TEST SYSTEM TABLES
-- ============================================= 

-- 1. TEST CATEGORIES - Quản lý các loại test
CREATE TABLE TestCategories (
    CategoryId INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(100) NOT NULL UNIQUE,
    CategoryCode NVARCHAR(50) NOT NULL UNIQUE, -- mbti, brain, eq, iq, learning, career
    Description NVARCHAR(1000),
    BannerImageUrl NVARCHAR(500),
    IsActive BIT NOT NULL DEFAULT 1,
    DisplayOrder INT NOT NULL DEFAULT 0,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT GETDATE()
);
GO

-- 2. TESTS - Các bài test cụ thể trong mỗi category
CREATE TABLE Tests (
    TestId INT IDENTITY(1,1) PRIMARY KEY,
    CategoryId INT NOT NULL,
    TestName NVARCHAR(200) NOT NULL,
    TestSlug NVARCHAR(200) NOT NULL UNIQUE,
    Description NVARCHAR(MAX),
    Instructions NVARCHAR(MAX),
    DurationMinutes INT,
    TotalQuestions INT NOT NULL,
    PassingScore INT,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Tests_Categories FOREIGN KEY (CategoryId) REFERENCES TestCategories(CategoryId) ON DELETE CASCADE
);
GO

-- 3. QUESTIONS - Câu hỏi tổng quát
CREATE TABLE Questions (
    QuestionId INT IDENTITY(1,1) PRIMARY KEY,
    TestId INT NOT NULL,
    QuestionText NVARCHAR(1000) NOT NULL,
    QuestionType NVARCHAR(50) NOT NULL DEFAULT 'SingleChoice', -- SingleChoice, MultipleChoice, Scale, TrueFalse
    QuestionCategory NVARCHAR(100), -- E/I, S/N, Left/Right, v.v.
    DisplayOrder INT NOT NULL DEFAULT 0,
    IsRequired BIT NOT NULL DEFAULT 1,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Questions_Tests FOREIGN KEY (TestId) REFERENCES Tests(TestId) ON DELETE CASCADE,
    CONSTRAINT CK_Questions_Type CHECK (QuestionType IN ('SingleChoice', 'MultipleChoice', 'Scale', 'TrueFalse', 'Text'))
);
GO

-- 4. ANSWER OPTIONS - Lựa chọn trả lời
CREATE TABLE AnswerOptions (
    OptionId INT IDENTITY(1,1) PRIMARY KEY,
    QuestionId INT NOT NULL,
    OptionText NVARCHAR(500) NOT NULL,
    OptionValue NVARCHAR(50), -- E, I, Left, Right, v.v.
    PointValue INT NOT NULL DEFAULT 0,
    ScoreDimension NVARCHAR(50), -- E/I, Left/Right, Empathy, Logic, v.v.
    ImageUrl NVARCHAR(500),
    DisplayOrder INT NOT NULL DEFAULT 0,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_AnswerOptions_Questions FOREIGN KEY (QuestionId) REFERENCES Questions(QuestionId) ON DELETE CASCADE
);
GO

-- 5. TEST SESSIONS - Phiên làm bài test
CREATE TABLE TestSessions (
    SessionId INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    TestId INT NOT NULL,
    StartedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    CompletedAt DATETIME2,
    IsCompleted BIT NOT NULL DEFAULT 0,
    TotalScore INT DEFAULT 0,
    ResultJson NVARCHAR(MAX), -- Store flexible results as JSON
    ResultTypeCode NVARCHAR(50), -- INTJ, LeftBrain, HighEQ, v.v.
    CONSTRAINT FK_TestSessions_Users FOREIGN KEY (UserId) REFERENCES Users(UserId) ON DELETE CASCADE,
    CONSTRAINT FK_TestSessions_Tests FOREIGN KEY (TestId) REFERENCES Tests(TestId)
);
GO

-- 6. USER ANSWERS - Câu trả lời của user
CREATE TABLE UserAnswers (
    AnswerId INT IDENTITY(1,1) PRIMARY KEY,
    SessionId INT NOT NULL,
    QuestionId INT NOT NULL,
    SelectedOptionId INT, -- For Single/Multiple Choice
    AnswerValue INT, -- For Scale questions
    AnswerText NVARCHAR(MAX), -- For Text questions
    AnsweredAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_UserAnswers_Sessions FOREIGN KEY (SessionId) REFERENCES TestSessions(SessionId) ON DELETE CASCADE,
    CONSTRAINT FK_UserAnswers_Questions FOREIGN KEY (QuestionId) REFERENCES Questions(QuestionId),
    CONSTRAINT FK_UserAnswers_Options FOREIGN KEY (SelectedOptionId) REFERENCES AnswerOptions(OptionId),
    CONSTRAINT UQ_UserAnswers_Session_Question UNIQUE (SessionId, QuestionId)
);
GO

-- 7. PERSONALITY TYPES - Kết quả các loại test
CREATE TABLE PersonalityTypes (
    TypeId INT IDENTITY(1,1) PRIMARY KEY,
    CategoryId INT NOT NULL,
    TypeCode NVARCHAR(50) NOT NULL,
    TypeName NVARCHAR(200) NOT NULL,
    TypeNickname NVARCHAR(200),
    Description NVARCHAR(MAX),
    Strengths NVARCHAR(MAX),
    Weaknesses NVARCHAR(MAX),
    CareerPaths NVARCHAR(MAX),
    FamousPersons NVARCHAR(500),
    ColorCode NVARCHAR(20),
    ImageUrl NVARCHAR(500),
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_PersonalityTypes_Categories FOREIGN KEY (CategoryId) REFERENCES TestCategories(CategoryId),
    CONSTRAINT UQ_PersonalityTypes_Category_Code UNIQUE (CategoryId, TypeCode)
);
GO

-- Optional: VARK Styles table
CREATE TABLE VARKStyles (
    StyleId INT PRIMARY KEY IDENTITY(1,1),
    StyleCode NVARCHAR(1) NOT NULL,  -- V, A, R, K
    StyleName NVARCHAR(100) NOT NULL,
    Description NVARCHAR(MAX),
    LearningTips NVARCHAR(MAX),  -- JSON array
    Weaknesses NVARCHAR(MAX),     -- JSON array
    Tools NVARCHAR(MAX),          -- JSON array
    Advice NVARCHAR(MAX),         -- JSON array
    CreatedAt DATETIME2 NOT NULL,
    UpdatedAt DATETIME2 NOT NULL
);
GO

-- ============================================= 
-- INDEXES
-- ============================================= 
CREATE NONCLUSTERED INDEX IX_Tests_CategoryId ON Tests(CategoryId);
CREATE NONCLUSTERED INDEX IX_Tests_IsActive ON Tests(IsActive);
CREATE NONCLUSTERED INDEX IX_Questions_TestId ON Questions(TestId);
CREATE NONCLUSTERED INDEX IX_Questions_Category ON Questions(QuestionCategory);
CREATE NONCLUSTERED INDEX IX_Questions_IsActive ON Questions(IsActive);
CREATE NONCLUSTERED INDEX IX_AnswerOptions_QuestionId ON AnswerOptions(QuestionId);
CREATE NONCLUSTERED INDEX IX_TestSessions_UserId ON TestSessions(UserId);
CREATE NONCLUSTERED INDEX IX_TestSessions_TestId ON TestSessions(TestId);
CREATE NONCLUSTERED INDEX IX_TestSessions_IsCompleted ON TestSessions(IsCompleted);
CREATE NONCLUSTERED INDEX IX_TestSessions_ResultType ON TestSessions(ResultTypeCode);
CREATE NONCLUSTERED INDEX IX_UserAnswers_SessionId ON UserAnswers(SessionId);
CREATE NONCLUSTERED INDEX IX_PersonalityTypes_CategoryCode ON PersonalityTypes(CategoryId, TypeCode);
GO

-- ============================================= 
-- INSERT SAMPLE DATA
-- ============================================= 

-- Insert Roles
INSERT INTO Roles (RoleName, RoleDescription) VALUES
('Admin', N'Quản trị viên hệ thống'),
('User', N'Người dùng thông thường'),
('Guest', N'Khách'),
('Support', N'Nhân viên hỗ trợ');
GO

-- Insert Test Categories
INSERT INTO TestCategories (CategoryName, CategoryCode, Description, DisplayOrder) VALUES
(N'MBTI - Phân Tích Tính Cách', 'mbti', N'Trắc nghiệm tính cách MBTI 16 nhóm dựa trên lý thuyết của Carl Jung', 1),
(N'Não Trái - Não Phải', 'brain', N'Phân tích xu hướng tư duy và xử lý thông tin của bộ não', 2),
(N'EQ - Trí Tuệ Cảm Xúc', 'eq', N'Đánh giá khả năng nhận biết, quản lý và sử dụng cảm xúc',  3),
(N'IQ - Chỉ Số Thông Minh', 'iq', N'Đo lường khả năng tư duy logic và giải quyết vấn đề',  4),
(N'Phong Cách Học Tập', 'learning', N'Xác định phương pháp học tập hiệu quả nhất cho bạn',  5),
(N'Định Hướng Nghề Nghiệp', 'career', N'Khám phá nghề nghiệp phù hợp với năng lực và đam mê',  6),
(N'Trí Thông Minh Đa Dạng', 'multiple', N'Phân tích 8 loại trí thông minh theo Howard Gardner', 7),
(N'VARK', 'vark', N'VARK', 8);

GO

-- Insert Tests for each category
DECLARE @MBTICategoryId INT = (SELECT CategoryId FROM TestCategories WHERE CategoryCode = 'mbti');
DECLARE @BrainCategoryId INT = (SELECT CategoryId FROM TestCategories WHERE CategoryCode = 'brain');
DECLARE @EQCategoryId INT = (SELECT CategoryId FROM TestCategories WHERE CategoryCode = 'eq');

INSERT INTO Tests (CategoryId, TestName, TestSlug, Description, DurationMinutes, TotalQuestions) VALUES
(@MBTICategoryId, N'Trắc Nghiệm MBTI Cơ Bản', 'mbti-basic', N'Bài test MBTI tiêu chuẩn 20 câu hỏi giúp xác định tính cách của bạn', 15, 20),
(@BrainCategoryId, N'Bài Test Não Trái - Não Phải', 'brain-dominance', N'Phân tích xu hướng sử dụng não trái hay não phải trong tư duy', 10, 15),
(@EQCategoryId, N'Đánh Giá Chỉ Số EQ', 'eq-assessment', N'Đo lường trí tuệ cảm xúc của bạn qua 25 câu hỏi', 15, 25);
GO

-- ============================================= 
-- Insert MBTI Personality Types (16 types)
-- ============================================= 
DECLARE @MBTICatId INT = (SELECT CategoryId FROM TestCategories WHERE CategoryCode = 'mbti');

INSERT INTO PersonalityTypes (CategoryId, TypeCode, TypeName, TypeNickname, Description, Strengths, Weaknesses, CareerPaths, FamousPersons) VALUES
-- Analysts
(@MBTICatId, 'INTJ', N'Kiến Trúc Sư', N'The Architect', N'Người có tầm nhìn chiến lược, sáng tạo và độc lập. Luôn tìm kiếm sự hoàn hảo trong mọi việc.', N'Tư duy logic mạnh mẽ, Khả năng lập kế hoạch xuất sắc, Độc lập và quyết đoán, Sáng tạo trong giải quyết vấn đề', N'Có thể quá phê phán, Khó khăn trong giao tiếp cảm xúc, Cầu toàn đến mức khắt khe, Thường bỏ qua chi tiết nhỏ', N'Kỹ sư, Nhà khoa học, Chuyên gia phân tích, Kiến trúc sư, Lập trình viên, Nhà tư vấn chiến lược', N'Elon Musk, Mark Zuckerberg, Isaac Newton'),
(@MBTICatId, 'INTP', N'Nhà Tư Duy', N'The Thinker', N'Người tư duy logic, sáng tạo và tò mò. Thích khám phá ý tưởng và lý thuyết mới.', N'Tư duy phân tích xuất sắc, Sáng tạo và đổi mới, Linh hoạt trong tư duy, Khách quan và logic', N'Thiếu tính thực tế, Khó khăn trong việc hoàn thành công việc, Tránh né xung đột, Có thể quá lý thuyết', N'Nhà nghiên cứu, Nhà phát minh, Lập trình viên, Nhà triết học, Nhà toán học, Nhà phân tích dữ liệu', N'Albert Einstein, Bill Gates, Ada Lovelace'),
(@MBTICatId, 'ENTJ', N'Người Chỉ Huy', N'The Commander', N'Lãnh đạo tự nhiên, quyết đoán và tham vọng. Giỏi tổ chức và điều phối mọi người.', N'Khả năng lãnh đạo mạnh mẽ, Tư duy chiến lược, Quyết đoán và tự tin, Hiệu quả trong tổ chức', N'Có thể quá độc đoán, Thiếu kiên nhẫn, Khó chấp nhận cảm xúc, Có thể quá khắt khe', N'Giám đốc điều hành, Doanh nhân, Luật sư, Quản lý dự án, Nhà tư vấn, Chuyên gia chiến lược', N'Steve Jobs, Margaret Thatcher, Napoleon Bonaparte'),
(@MBTICatId, 'ENTP', N'Người Tranh Luận', N'The Debater', N'Người đổi mới sáng tạo, thích thách thức và tranh luận. Luôn tìm kiếm cơ hội mới.', N'Sáng tạo và đổi mới, Khả năng giao tiếp xuất sắc, Linh hoạt và thích nghi, Tư duy nhanh nhạy', N'Thiếu tính kiên trì, Có thể gây tranh cãi, Khó tập trung lâu dài, Thiếu tính thực tế', N'Doanh nhân, Nhà sáng tạo nội dung, Marketing, Nhà tư vấn, Luật sư, Nhà phát minh', N'Mark Twain, Thomas Edison, Leonardo da Vinci');
-- ... (Thêm 12 type còn lại tương tự)
GO

-- ============================================= 
-- Insert Brain Dominance Types
-- ============================================= 
DECLARE @BrainCatId INT = (SELECT CategoryId FROM TestCategories WHERE CategoryCode = 'brain');

INSERT INTO PersonalityTypes (CategoryId, TypeCode, TypeName, TypeNickname, Description, Strengths, Weaknesses, CareerPaths) VALUES
(@BrainCatId, 'LEFT', N'Não Trái Dominant', N'The Analyst', N'Bạn có xu hướng sử dụng não trái nhiều hơn, tư duy logic, có hệ thống và phân tích.', N'Tư duy logic mạnh mẽ, Phân tích chi tiết, Lập kế hoạch tốt, Giải quyết vấn đề hiệu quả', N'Thiếu tính sáng tạo, Cứng nhắc với quy tắc, Khó thích nghi linh hoạt', N'Kỹ sư, Kế toán, Luật sư, Nhà khoa học, Lập trình viên'),
(@BrainCatId, 'RIGHT', N'Não Phải Dominant', N'The Creative', N'Bạn có xu hướng sử dụng não phải nhiều hơn, sáng tạo, trực quan và giàu cảm xúc.', N'Sáng tạo xuất sắc, Trực giác nhạy bén, Nghệ thuật và thẩm mỹ, Tư duy tổng thể', N'Thiếu tính logic, Khó tổ chức hệ thống, Dễ bị phân tâm', N'Nghệ sĩ, Nhà thiết kế, Nhạc sĩ, Nhà văn, Marketing sáng tạo'),
(@BrainCatId, 'BALANCED', N'Cân Bằng Hai Bán Cầu', N'The Integrator', N'Bạn sử dụng cân bằng cả hai bán cầu não, kết hợp logic và sáng tạo.', N'Linh hoạt trong tư duy, Cân bằng logic và sáng tạo, Thích nghi tốt, Đa năng', N'Có thể thiếu chuyên sâu, Đôi khi phân vân giữa hai hướng', N'Quản lý dự án, Giáo dục, Tư vấn, Kinh doanh, R&D');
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

INSERT INTO VARKStyles (StyleCode, StyleName, Description, LearningTips, Weaknesses, Tools, Advice, CreatedAt, UpdatedAt)
VALUES 
('V', 'Visual (Hình ảnh)', 'Học tốt qua hình ảnh, sơ đồ, và biểu đồ', 
'["Sử dụng mind maps và sơ đồ tư duy","Xem video giảng dạy","Vẽ hình minh họa cho concepts","Dùng màu sắc để highlight thông tin quan trọng"]',
'["Khó tiếp thu qua nghe","Cần nhiều hình ảnh minh họa","Dễ mất tập trung nếu thiếu visual aids"]',
'["Mind mapping software (MindMeister, XMind)","Flashcards với hình ảnh (Quizlet)","Video tutorials (YouTube, Khan Academy)","Infographics và charts"]',
'["Tạo sơ đồ tư duy cho mỗi chủ đề","Dùng màu sắc để phân loại thông tin","Xem video giảng dạy trước khi đọc sách","Vẽ diagrams để ghi nhớ concepts"]',
GETUTCDATE(), GETUTCDATE()),

('A', 'Aural (Âm thanh)', 'Học tốt qua nghe giảng, thảo luận, và podcast',
'["Nghe audio books và podcasts","Tham gia thảo luận nhóm","Đọc to nội dung cần học","Ghi âm bài giảng để nghe lại"]',
'["Khó nhớ khi chỉ đọc","Cần môi trường yên tĩnh để học","Dễ bị phân tâm bởi âm thanh xung quanh"]',
'["Podcasts và audiobooks","Recording lectures","Text-to-speech tools","Group discussions và study groups"]',
'["Đọc to nội dung cần học","Tham gia discussions nhiều hơn","Record và nghe lại bài giảng","Giải thích concepts cho người khác"]',
GETUTCDATE(), GETUTCDATE()),

('R', 'Read/Write (Đọc viết)', 'Học tốt qua đọc sách, viết ghi chú, và tài liệu văn bản',
'["Viết tóm tắt và ghi chú chi tiết","Đọc sách và tài liệu","Làm bài tập viết","Tạo danh sách và checklist"]',
'["Khó tiếp thu qua thuyết trình","Cần thời gian để đọc và ghi chú","Ít hiệu quả với video không có phụ đề"]',
'["Note-taking apps (Notion, Evernote)","E-books và PDF readers","Summarization tools","Writing exercises"]',
'["Viết tóm tắt sau mỗi bài học","Tạo glossary riêng","Đọc nhiều tài liệu tham khảo","Làm bài tập viết thường xuyên"]',
GETUTCDATE(), GETUTCDATE()),

('K', 'Kinesthetic (Thực hành)', 'Học tốt qua thực hành, hoạt động tay chân, và kinh nghiệm thực tế',
'["Thực hành qua dự án thực tế","Làm thí nghiệm và demo","Học qua hoạt động nhóm","Break time thường xuyên để vận động"]',
'["Khó ngồi yên lâu","Cần thực hành để hiểu","Học chậm hơn nếu chỉ lý thuyết"]',
'["Lab experiments","Project-based learning platforms","Interactive simulations","Field trips và practical workshops"]',
'["Tìm cơ hội thực hành ngay","Tham gia labs và workshops","Học qua dự án thực tế","Take breaks để vận động"]',
GETUTCDATE(), GETUTCDATE());
GO

PRINT '================================================';
PRINT 'FinAI Multi-Test System Database Created!';
PRINT '================================================';

GO