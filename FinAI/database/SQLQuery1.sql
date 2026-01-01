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
-- Table: Roles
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

-- ============================================= 
-- Table: Users
-- ============================================= 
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

-- ============================================= 
-- Table: RefreshTokens
-- ============================================= 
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
-- Table: BlogCategories
-- ============================================= 
CREATE TABLE BlogCategories (
    CategoryId INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(100) NOT NULL UNIQUE,
    CategorySlug NVARCHAR(100) NOT NULL UNIQUE,
    Description NVARCHAR(500),
    IconClass NVARCHAR(50),
    DisplayOrder INT NOT NULL DEFAULT 0,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT GETDATE()
);
GO

-- ============================================= 
-- Table: BlogPosts
-- ============================================= 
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

-- ============================================= 
-- Table: BlogComments
-- ============================================= 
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

-- ============================================= 
-- Table: Services
-- ============================================= 
CREATE TABLE Services (
    ServiceId INT IDENTITY(1,1) PRIMARY KEY,
    ServiceName NVARCHAR(200) NOT NULL,
    ServiceSlug NVARCHAR(200) NOT NULL UNIQUE,
    Description NVARCHAR(1000),
    IconClass NVARCHAR(50),
    Price DECIMAL(18,2) NOT NULL,
    Currency NVARCHAR(10) NOT NULL DEFAULT 'VND',
    Features NVARCHAR(MAX),
    IsPopular BIT NOT NULL DEFAULT 0,
    IsActive BIT NOT NULL DEFAULT 1,
    DisplayOrder INT NOT NULL DEFAULT 0,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT GETDATE()
);
GO

-- ============================================= 
-- Table: Messages
-- ============================================= 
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
-- MBTI TEST TABLES
-- ============================================= 

-- Table: MBTIQuestions - Câu hỏi MBTI
CREATE TABLE MBTIQuestions (
    QuestionId INT IDENTITY(1,1) PRIMARY KEY,
    QuestionText NVARCHAR(500) NOT NULL,
    QuestionCategory NVARCHAR(50) NOT NULL,
    QuestionType NVARCHAR(20) NOT NULL DEFAULT 'SingleChoice',
    DisplayOrder INT NOT NULL DEFAULT 0,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    CONSTRAINT CK_MBTIQuestions_Category CHECK (QuestionCategory IN ('E/I', 'S/N', 'T/F', 'J/P')),
    CONSTRAINT CK_MBTIQuestions_Type CHECK (QuestionType IN ('SingleChoice', 'Scale'))
);
GO

-- Table: MBTIAnswerOptions - Các lựa chọn câu trả lời
CREATE TABLE MBTIAnswerOptions (
    OptionId INT IDENTITY(1,1) PRIMARY KEY,
    QuestionId INT NOT NULL,
    OptionText NVARCHAR(500) NOT NULL,
    OptionValue NVARCHAR(10) NOT NULL,
    ScoreValue INT NOT NULL DEFAULT 0,
    DisplayOrder INT NOT NULL DEFAULT 0,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_MBTIAnswerOptions_Questions FOREIGN KEY (QuestionId) REFERENCES MBTIQuestions(QuestionId) ON DELETE CASCADE
);
GO

-- Table: MBTITestSessions - Phiên làm bài test
CREATE TABLE MBTITestSessions (
    SessionId INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    StartedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    CompletedAt DATETIME2,
    IsCompleted BIT NOT NULL DEFAULT 0,
    ResultType NVARCHAR(10),
    ScoreE INT DEFAULT 0,
    ScoreI INT DEFAULT 0,
    ScoreS INT DEFAULT 0,
    ScoreN INT DEFAULT 0,
    ScoreT INT DEFAULT 0,
    ScoreF INT DEFAULT 0,
    ScoreJ INT DEFAULT 0,
    ScoreP INT DEFAULT 0,
    CONSTRAINT FK_MBTITestSessions_Users FOREIGN KEY (UserId) REFERENCES Users(UserId) ON DELETE CASCADE
);
GO

-- Table: MBTIUserAnswers - Câu trả lời của user
CREATE TABLE MBTIUserAnswers (
    AnswerId INT IDENTITY(1,1) PRIMARY KEY,
    SessionId INT NOT NULL,
    QuestionId INT NOT NULL,
    OptionId INT NOT NULL,
    AnsweredAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_MBTIUserAnswers_Sessions FOREIGN KEY (SessionId) REFERENCES MBTITestSessions(SessionId) ON DELETE CASCADE,
    CONSTRAINT FK_MBTIUserAnswers_Questions FOREIGN KEY (QuestionId) REFERENCES MBTIQuestions(QuestionId),
    CONSTRAINT FK_MBTIUserAnswers_Options FOREIGN KEY (OptionId) REFERENCES MBTIAnswerOptions(OptionId),
    CONSTRAINT UQ_MBTIUserAnswers_Session_Question UNIQUE (SessionId, QuestionId)
);
GO

-- Table: MBTIPersonalityTypes - Mô tả 16 loại tính cách MBTI
CREATE TABLE MBTIPersonalityTypes (
    TypeId INT IDENTITY(1,1) PRIMARY KEY,
    TypeCode NVARCHAR(10) NOT NULL UNIQUE,
    TypeName NVARCHAR(100) NOT NULL,
    TypeNickname NVARCHAR(100),
    Description NVARCHAR(MAX),
    Strengths NVARCHAR(MAX),
    Weaknesses NVARCHAR(MAX),
    CareerPaths NVARCHAR(MAX),
    FamousPersons NVARCHAR(500),
    IconClass NVARCHAR(50),
    ColorCode NVARCHAR(20),
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT GETDATE()
);
GO

-- ============================================= 
-- Indexes for MBTI Tables
-- ============================================= 
CREATE NONCLUSTERED INDEX IX_MBTIQuestions_Category ON MBTIQuestions(QuestionCategory);
CREATE NONCLUSTERED INDEX IX_MBTIQuestions_IsActive ON MBTIQuestions(IsActive);
CREATE NONCLUSTERED INDEX IX_MBTIAnswerOptions_QuestionId ON MBTIAnswerOptions(QuestionId);
CREATE NONCLUSTERED INDEX IX_MBTITestSessions_UserId ON MBTITestSessions(UserId);
CREATE NONCLUSTERED INDEX IX_MBTITestSessions_IsCompleted ON MBTITestSessions(IsCompleted);
CREATE NONCLUSTERED INDEX IX_MBTITestSessions_ResultType ON MBTITestSessions(ResultType);
CREATE NONCLUSTERED INDEX IX_MBTIUserAnswers_SessionId ON MBTIUserAnswers(SessionId);
GO

-- ============================================= 
-- Insert Sample Data
-- ============================================= 

-- Insert Roles
INSERT INTO Roles (RoleName, RoleDescription) VALUES
('Admin', N'Quản trị viên hệ thống'),
('User', N'Người dùng thông thường'),
('Guest', N'Khách'),
('Support', N'Nhân viên hỗ trợ');
GO

-- Insert 16 MBTI Personality Types
INSERT INTO MBTIPersonalityTypes (TypeCode, TypeName, TypeNickname, Description, Strengths, Weaknesses, CareerPaths, FamousPersons, IconClass, ColorCode) VALUES
-- Analysts
('INTJ', N'Kiến Trúc Sư', N'The Architect', N'Người có tầm nhìn chiến lược, sáng tạo và độc lập. Luôn tìm kiếm sự hoàn hảo trong mọi việc.', N'Tư duy logic mạnh mẽ, Khả năng lập kế hoạch xuất sắc, Độc lập và quyết đoán, Sáng tạo trong giải quyết vấn đề', N'Có thể quá phê phán, Khó khăn trong giao tiếp cảm xúc, Cầu toàn đến mức khắt khe, Thường bỏ qua chi tiết nhỏ', N'Kỹ sư, Nhà khoa học, Chuyên gia phân tích, Kiến trúc sư, Lập trình viên, Nhà tư vấn chiến lược', N'Elon Musk, Mark Zuckerberg, Isaac Newton', '🏛️', '#8B5CF6'),
('INTP', N'Nhà Tư Duy', N'The Thinker', N'Người tư duy logic, sáng tạo và tò mò. Thích khám phá ý tưởng và lý thuyết mới.', N'Tư duy phân tích xuất sắc, Sáng tạo và đổi mới, Linh hoạt trong tư duy, Khách quan và logic', N'Thiếu tính thực tế, Khó khăn trong việc hoàn thành công việc, Tránh né xung đột, Có thể quá lý thuyết', N'Nhà nghiên cứu, Nhà phát minh, Lập trình viên, Nhà triết học, Nhà toán học, Nhà phân tích dữ liệu', N'Albert Einstein, Bill Gates, Ada Lovelace', '🧠', '#6366F1'),
('ENTJ', N'Người Chỉ Huy', N'The Commander', N'Lãnh đạo tự nhiên, quyết đoán và tham vọng. Giỏi tổ chức và điều phối mọi người.', N'Khả năng lãnh đạo mạnh mẽ, Tư duy chiến lược, Quyết đoán và tự tin, Hiệu quả trong tổ chức', N'Có thể quá độc đoán, Thiếu kiên nhẫn, Khó chấp nhận cảm xúc, Có thể quá khắt khe', N'Giám đốc điều hành, Doanh nhân, Luật sư, Quản lý dự án, Nhà tư vấn, Chuyên gia chiến lược', N'Steve Jobs, Margaret Thatcher, Napoleon Bonaparte', '⚡', '#EC4899'),
('ENTP', N'Người Tranh Luận', N'The Debater', N'Người đổi mới sáng tạo, thích thách thức và tranh luận. Luôn tìm kiếm cơ hội mới.', N'Sáng tạo và đổi mới, Khả năng giao tiếp xuất sắc, Linh hoạt và thích nghi, Tư duy nhanh nhạy', N'Thiếu tính kiên trì, Có thể gây tranh cãi, Khó tập trung lâu dài, Thiếu tính thực tế', N'Doanh nhân, Nhà sáng tạo nội dung, Marketing, Nhà tư vấn, Luật sư, Nhà phát minh', N'Mark Twain, Thomas Edison, Leonardo da Vinci', '💡', '#F59E0B'),
-- Diplomats
('INFJ', N'Người Che Chở', N'The Advocate', N'Người lý tưởng hóa, giàu lòng trắc ẩn và có tầm nhìn sâu sắc về con người.', N'Thấu hiểu con người, Sáng tạo và lý tưởng, Quyết tâm cao, Có khả năng truyền cảm hứng', N'Quá hoàn hảo chủ nghĩa, Dễ bị tổn thương, Khó mở lòng, Có thể quá lý tưởng', N'Nhà tư vấn, Nhà tâm lý học, Nhà văn, Giáo viên, Nhà hoạt động xã hội, Nghệ sĩ', N'Mother Teresa, Martin Luther King Jr., Nelson Mandela', '🌟', '#10B981'),
('INFP', N'Người Hòa Giải', N'The Mediator', N'Người lý tưởng hóa, giàu trí tưởng tượng và trung thành với giá trị của mình.', N'Sáng tạo và nghệ thuật, Đồng cảm cao, Linh hoạt và cởi mở, Trung thành với giá trị', N'Quá lý tưởng, Dễ bị stress, Tránh xung đột, Khó đưa ra quyết định', N'Nhà văn, Nghệ sĩ, Nhà tâm lý học, Giáo viên, Nhà thiết kế, Nhà tư vấn', N'J.R.R. Tolkien, William Shakespeare, Vincent van Gogh', '🎨', '#14B8A6'),
('ENFJ', N'Người Chủ Xướng', N'The Protagonist', N'Lãnh đạo tự nhiên, giàu lòng trắc ẩn và có khả năng truyền cảm hứng.', N'Khả năng lãnh đạo xuất sắc, Giao tiếp tốt, Đồng cảm cao, Truyền cảm hứng', N'Quá quan tâm người khác, Khó từ chối, Dễ bị căng thẳng, Lý tưởng hóa quá mức', N'Giáo viên, HR Manager, Chính trị gia, Huấn luyện viên, Nhà tư vấn, Diễn giả', N'Oprah Winfrey, Barack Obama, Maya Angelou', '🌈', '#8B5CF6'),
('ENFP', N'Người Vận Động', N'The Campaigner', N'Người tự do, sáng tạo và xã hội. Luôn tìm kiếm ý nghĩa và kết nối.', N'Nhiệt tình và tích cực, Sáng tạo, Giao tiếp xuất sắc, Linh hoạt và thích nghi', N'Thiếu tập trung, Dễ bị phân tâm, Khó hoàn thành công việc, Quá lạc quan', N'Marketing, Nhà báo, Diễn viên, Nhà tư vấn, Giáo viên, Nghệ sĩ', N'Robin Williams, Ellen DeGeneres, Walt Disney', '🎭', '#EC4899'),
-- Sentinels
('ISTJ', N'Người Trách Nhiệm', N'The Logistician', N'Người thực tế, đáng tin cậy và có trách nhiệm. Trung thành với truyền thống.', N'Đáng tin cậy, Có tổ chức, Thực tế, Trung thành', N'Cứng nhắc, Chống đối thay đổi, Khó bày tỏ cảm xúc, Quá khắt khe', N'Kế toán, Quản lý, Luật sư, Kỹ sư, Bác sĩ, Quân đội', N'George Washington, Warren Buffett, Angela Merkel', '📋', '#6366F1'),
('ISFJ', N'Người Bảo Vệ', N'The Defender', N'Người chu đáo, quan tâm và có trách nhiệm. Luôn sẵn sàng giúp đỡ người khác.', N'Chu đáo và quan tâm, Đáng tin cậy, Kiên nhẫn, Trung thành', N'Khó từ chối, Tránh xung đột, Quá khiêm tốn, Chống đối thay đổi', N'Y tá, Giáo viên, Nhân viên hành chính, Nhà tư vấn, Thủ thư, Chăm sóc khách hàng', N'Mother Teresa, Beyoncé, Kate Middleton', '🛡️', '#10B981'),
('ESTJ', N'Người Điều Hành', N'The Executive', N'Người có tổ chức, thực tế và quyết đoán. Giỏi quản lý và điều phối.', N'Có tổ chức tốt, Quyết đoán, Trung thành, Thực tế', N'Cứng nhắc, Khó chấp nhận ý kiến khác, Thiếu linh hoạt, Quá tập trung vào quy tắc', N'Quản lý, Giám đốc, Cảnh sát, Quân đội, Kế toán, Luật sư', N'Michelle Obama, Henry Ford, Lyndon B. Johnson', '👔', '#3B82F6'),
('ESFJ', N'Người Quan Tâm', N'The Consul', N'Người quan tâm, hợp tác và có trách nhiệm xã hội. Thích giúp đỡ người khác.', N'Quan tâm người khác, Có tổ chức, Trung thành, Hợp tác tốt', N'Quá lo lắng về ý kiến người khác, Khó từ chối, Tránh xung đột, Cần được công nhận', N'Giáo viên, Y tá, Nhân viên xã hội, Tổ chức sự kiện, HR, Chăm sóc khách hàng', N'Taylor Swift, Bill Clinton, Jennifer Garner', '🤝', '#14B8A6'),
-- Explorers
('ISTP', N'Người Kỹ Thuật', N'The Virtuoso', N'Người thực tế, khéo tay và tò mò. Thích khám phá cách mọi thứ hoạt động.', N'Khéo léo thực tế, Linh hoạt, Bình tĩnh trong khủng hoảng, Tư duy logic', N'Khó cam kết dài hạn, Dễ nhàm chán, Thiếu tính kế hoạch, Khó bày tỏ cảm xúc', N'Kỹ sư cơ khí, Phi công, Thợ sửa chữa, Kỹ thuật viên, Vận động viên, Nhà thiết kế', N'Clint Eastwood, Bear Grylls, Steve Jobs', '🔧', '#F59E0B'),
('ISFP', N'Người Nghệ Sĩ', N'The Adventurer', N'Người sáng tạo, linh hoạt và nhạy cảm. Thích sống trong hiện tại.', N'Sáng tạo nghệ thuật, Linh hoạt, Nhạy cảm, Hòa bình', N'Khó lập kế hoạch dài hạn, Dễ bị stress, Tránh xung đột, Quá nhạy cảm', N'Nghệ sĩ, Nhạc sĩ, Nhiếp ảnh gia, Thiết kế nội thất, Đầu bếp, Nhà thiết kế thời trang', N'Michael Jackson, Lana Del Rey, Britney Spears', '🎨', '#EC4899'),
('ESTP', N'Người Doanh Nhân', N'The Entrepreneur', N'Người năng động, thực tế và thích mạo hiểm. Sống trong hiện tại.', N'Năng động và hành động, Thực tế, Linh hoạt, Giao tiếp tốt', N'Thiếu tính kiên nhẫn, Dễ nhàm chán, Thích mạo hiểm quá mức, Khó tập trung dài hạn', N'Doanh nhân, Sales, Marketing, Vận động viên, Cảnh sát, Diễn viên', N'Donald Trump, Madonna, Ernest Hemingway', '🚀', '#F59E0B'),
('ESFP', N'Người Trình Diễn', N'The Entertainer', N'Người vui vẻ, nhiệt tình và tự phát. Thích là trung tâm của sự chú ý.', N'Nhiệt tình và vui vẻ, Thực tế, Giao tiếp xuất sắc, Sáng tạo', N'Dễ bị phân tâm, Khó tập trung dài hạn, Tránh xung đột, Quá tập trung vào hiện tại', N'Diễn viên, Ca sĩ, Tổ chức sự kiện, Sales, Marketing, Giáo viên mầm non', N'Marilyn Monroe, Jamie Oliver, Adele', '🎪', '#EC4899');
GO

-- Insert Sample MBTI Questions (E/I Category)
INSERT INTO MBTIQuestions (QuestionText, QuestionCategory, QuestionType, DisplayOrder, IsActive) VALUES
(N'Bạn cảm thấy thoải mái hơn khi:', 'E/I', 'SingleChoice', 1, 1),
(N'Khi gặp vấn đề, bạn thường:', 'E/I', 'SingleChoice', 2, 1),
(N'Sau một ngày làm việc căng thẳng, bạn muốn:', 'E/I', 'SingleChoice', 3, 1),
(N'Trong một buổi tiệc, bạn thường:', 'E/I', 'SingleChoice', 4, 1),
(N'Bạn thích làm việc:', 'E/I', 'SingleChoice', 5, 1);
GO

-- Insert Answer Options for E/I Questions
INSERT INTO MBTIAnswerOptions (QuestionId, OptionText, OptionValue, ScoreValue, DisplayOrder) VALUES
(1, N'Giao lưu với nhiều người trong nhóm lớn', 'E', 2, 1),
(1, N'Trò chuyện riêng với một vài người thân thiết', 'I', 2, 2),
(2, N'Thảo luận với nhiều người để tìm giải pháp', 'E', 2, 1),
(2, N'Suy nghĩ một mình trước khi chia sẻ ý kiến', 'I', 2, 2),
(3, N'Gặp gỡ bạn bè và tham gia hoạt động xã hội', 'E', 2, 1),
(3, N'Ở nhà một mình để thư giãn và nạp năng lượng', 'I', 2, 2),
(4, N'Làm quen với nhiều người mới', 'E', 2, 1),
(4, N'Nói chuyện sâu với một vài người quen', 'I', 2, 2),
(5, N'Trong nhóm, với nhiều người cùng làm', 'E', 2, 1),
(5, N'Độc lập, một mình hoặc nhóm nhỏ', 'I', 2, 2);
GO

-- Insert Sample MBTI Questions (S/N Category)
INSERT INTO MBTIQuestions (QuestionText, QuestionCategory, QuestionType, DisplayOrder, IsActive) VALUES
(N'Khi học một kỹ năng mới, bạn thích:', 'S/N', 'SingleChoice', 6, 1),
(N'Bạn thường chú ý đến:', 'S/N', 'SingleChoice', 7, 1),
(N'Khi đưa ra quyết định, bạn dựa vào:', 'S/N', 'SingleChoice', 8, 1),
(N'Bạn thích:', 'S/N', 'SingleChoice', 9, 1),
(N'Khi nhìn vào một bức tranh, bạn thường:', 'S/N', 'SingleChoice', 10, 1);
GO

-- Insert Answer Options for S/N Questions
INSERT INTO MBTIAnswerOptions (QuestionId, OptionText, OptionValue, ScoreValue, DisplayOrder) VALUES
(6, N'Thực hành theo hướng dẫn cụ thể từng bước', 'S', 2, 1),
(6, N'Thử nghiệm và khám phá theo cách của mình', 'N', 2, 2),
(7, N'Những gì đang xảy ra hiện tại và chi tiết cụ thể', 'S', 2, 1),
(7, N'Ý nghĩa sâu xa và khả năng tương lai', 'N', 2, 2),
(8, N'Kinh nghiệm thực tế và dữ liệu cụ thể', 'S', 2, 1),
(8, N'Trực giác và khả năng tiềm năng', 'N', 2, 2),
(9, N'Làm việc với những gì đã được chứng minh', 'S', 2, 1),
(9, N'Khám phá những ý tưởng và khả năng mới', 'N', 2, 2),
(10, N'Nhìn thấy màu sắc, hình dạng, chi tiết cụ thể', 'S', 2, 1),
(10, N'Tưởng tượng ý nghĩa và câu chuyện đằng sau', 'N', 2, 2);
GO

-- Insert Sample MBTI Questions (T/F Category)
INSERT INTO MBTIQuestions (QuestionText, QuestionCategory, QuestionType, DisplayOrder, IsActive) VALUES
(N'Khi phê bình, bạn thường:', 'T/F', 'SingleChoice', 11, 1),
(N'Trong quyết định quan trọng, bạn ưu tiên:', 'T/F', 'SingleChoice', 12, 1),
(N'Bạn đánh giá cao:', 'T/F', 'SingleChoice', 13, 1),
(N'Khi ai đó chia sẻ vấn đề, bạn thường:', 'T/F', 'SingleChoice', 14, 1),
(N'Bạn thích môi trường làm việc:', 'T/F', 'SingleChoice', 15, 1);
GO

-- Insert Answer Options for T/F Questions
INSERT INTO MBTIAnswerOptions (QuestionId, OptionText, OptionValue, ScoreValue, DisplayOrder) VALUES
(11, N'Trực tiếp chỉ ra vấn đề cần khắc phục', 'T', 2, 1),
(11, N'Cân nhắc cảm xúc và cách diễn đạt nhẹ nhàng', 'F', 2, 2),
(12, N'Logic, phân tích khách quan', 'T', 2, 1),
(12, N'Giá trị cá nhân và tác động đến mọi người', 'F', 2, 2),
(13, N'Tính công bằng và nguyên tắc', 'T', 2, 1),
(13, N'Sự hòa hợp và quan tâm người khác', 'F', 2, 2),
(14, N'Đưa ra giải pháp logic và thực tế', 'T', 2, 1),
(14, N'Lắng nghe, đồng cảm và ủng hộ tinh thần', 'F', 2, 2),
(15, N'Cạnh tranh, hiệu quả và có tổ chức', 'T', 2, 1),
(15, N'Hòa đồng, hỗ trợ lẫn nhau và thân thiện', 'F', 2, 2);
GO

-- Insert Sample MBTI Questions (J/P Category)
INSERT INTO MBTIQuestions (QuestionText, QuestionCategory, QuestionType, DisplayOrder, IsActive) VALUES
(N'Bạn thích:', 'J/P', 'SingleChoice', 16, 1),
(N'Khi làm dự án, bạn thường:', 'J/P', 'SingleChoice', 17, 1),
(N'Cuối tuần của bạn:', 'J/P', 'SingleChoice', 18, 1),
(N'Bạn cảm thấy thoải mái khi:', 'J/P', 'SingleChoice', 19, 1),
(N'Trong công việc, bạn thích:', 'J/P', 'SingleChoice', 20, 1);
GO

-- Insert Answer Options for J/P Questions
INSERT INTO MBTIAnswerOptions (QuestionId, OptionText, OptionValue, ScoreValue, DisplayOrder) VALUES
(16, N'Lập kế hoạch chi tiết và tuân thủ', 'J', 2, 1),
(16, N'Linh hoạt và quyết định theo tình huống', 'P', 2, 2),
(17, N'Lập kế hoạch từ đầu và hoàn thành sớm', 'J', 2, 1),
(17, N'Làm theo cảm hứng, deadline gần mới tập trung', 'P', 2, 2),
(18, N'Thường được lên kế hoạch trước', 'J', 2, 1),
(18, N'Tùy hứng, tự phát theo tâm trạng', 'P', 2, 2),
(19, N'Mọi thứ đã quyết định và có kết luận', 'J', 2, 1),
(19, N'Còn nhiều lựa chọn mở và linh hoạt', 'P', 2, 2),
(20, N'Hoàn thành công việc theo đúng kế hoạch', 'J', 2, 1),
(20, N'Khám phá nhiều hướng đi mới', 'P', 2, 2);
GO

-- ============================================= 
-- Stored Procedures for MBTI
-- ============================================= 

-- Create New MBTI Test Session
CREATE PROCEDURE sp_CreateMBTITestSession
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    INSERT INTO MBTITestSessions (UserId, StartedAt, IsCompleted)
    VALUES (@UserId, GETDATE(), 0);
    
    SELECT SCOPE_IDENTITY() AS SessionId;
END
GO

-- Save User Answer
CREATE PROCEDURE sp_SaveMBTIAnswer
    @SessionId INT,
    @QuestionId INT,
    @OptionId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Delete existing answer if any
    DELETE FROM MBTIUserAnswers 
    WHERE SessionId = @SessionId AND QuestionId = @QuestionId;
    
    -- Insert new answer
    INSERT INTO MBTIUserAnswers (SessionId, QuestionId, OptionId)
    VALUES (@SessionId, @QuestionId, @OptionId);
    
    SELECT 'Success' AS Result;
END
GO

-- Calculate MBTI Result
CREATE PROCEDURE sp_CalculateMBTIResult
    @SessionId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @ScoreE INT = 0, @ScoreI INT = 0;
    DECLARE @ScoreS INT = 0, @ScoreN INT = 0;
    DECLARE @ScoreT INT = 0, @ScoreF INT = 0;
    DECLARE @ScoreJ INT = 0, @ScoreP INT = 0;
    DECLARE @ResultType NVARCHAR(10) = '';
    
    -- Calculate E/I scores
    SELECT 
        @ScoreE = SUM(CASE WHEN ao.OptionValue = 'E' THEN ao.ScoreValue ELSE 0 END),
        @ScoreI = SUM(CASE WHEN ao.OptionValue = 'I' THEN ao.ScoreValue ELSE 0 END)
    FROM MBTIUserAnswers ua
    INNER JOIN MBTIAnswerOptions ao ON ua.OptionId = ao.OptionId
    INNER JOIN MBTIQuestions q ON ua.QuestionId = q.QuestionId
    WHERE ua.SessionId = @SessionId AND q.QuestionCategory = 'E/I';
    
    -- Calculate S/N scores
    SELECT 
        @ScoreS = SUM(CASE WHEN ao.OptionValue = 'S' THEN ao.ScoreValue ELSE 0 END),
        @ScoreN = SUM(CASE WHEN ao.OptionValue = 'N' THEN ao.ScoreValue ELSE 0 END)
    FROM MBTIUserAnswers ua
    INNER JOIN MBTIAnswerOptions ao ON ua.OptionId = ao.OptionId
    INNER JOIN MBTIQuestions q ON ua.QuestionId = q.QuestionId
    WHERE ua.SessionId = @SessionId AND q.QuestionCategory = 'S/N';
    
    -- Calculate T/F scores
    SELECT 
        @ScoreT = SUM(CASE WHEN ao.OptionValue = 'T' THEN ao.ScoreValue ELSE 0 END),
        @ScoreF = SUM(CASE WHEN ao.OptionValue = 'F' THEN ao.ScoreValue ELSE 0 END)
    FROM MBTIUserAnswers ua
    INNER JOIN MBTIAnswerOptions ao ON ua.OptionId = ao.OptionId
    INNER JOIN MBTIQuestions q ON ua.QuestionId = q.QuestionId
    WHERE ua.SessionId = @SessionId AND q.QuestionCategory = 'T/F';
    
    -- Calculate J/P scores
    SELECT 
        @ScoreJ = SUM(CASE WHEN ao.OptionValue = 'J' THEN ao.ScoreValue ELSE 0 END),
        @ScoreP = SUM(CASE WHEN ao.OptionValue = 'P' THEN ao.ScoreValue ELSE 0 END)
    FROM MBTIUserAnswers ua
    INNER JOIN MBTIAnswerOptions ao ON ua.OptionId = ao.OptionId
    INNER JOIN MBTIQuestions q ON ua.QuestionId = q.QuestionId
    WHERE ua.SessionId = @SessionId AND q.QuestionCategory = 'J/P';
    
    -- Determine MBTI type
    SET @ResultType = 
        (CASE WHEN @ScoreE > @ScoreI THEN 'E' ELSE 'I' END) +
        (CASE WHEN @ScoreS > @ScoreN THEN 'S' ELSE 'N' END) +
        (CASE WHEN @ScoreT > @ScoreF THEN 'T' ELSE 'F' END) +
        (CASE WHEN @ScoreJ > @ScoreP THEN 'J' ELSE 'P' END);
    
    -- Update session
    UPDATE MBTITestSessions
    SET 
        CompletedAt = GETDATE(),
        IsCompleted = 1,
        ResultType = @ResultType,
        ScoreE = @ScoreE,
        ScoreI = @ScoreI,
        ScoreS = @ScoreS,
        ScoreN = @ScoreN,
        ScoreT = @ScoreT,
        ScoreF = @ScoreF,
        ScoreJ = @ScoreJ,
        ScoreP = @ScoreP
    WHERE SessionId = @SessionId;
    
    -- Return result
    SELECT 
        ts.*,
        pt.TypeName,
        pt.TypeNickname,
        pt.Description,
        pt.Strengths,
        pt.Weaknesses,
        pt.CareerPaths,
        pt.FamousPersons,
        pt.IconClass,
        pt.ColorCode
    FROM MBTITestSessions ts
    LEFT JOIN MBTIPersonalityTypes pt ON ts.ResultType = pt.TypeCode
    WHERE ts.SessionId = @SessionId;
END
GO

-- Get All MBTI Questions
CREATE PROCEDURE sp_GetMBTIQuestions
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        q.QuestionId,
        q.QuestionText,
        q.QuestionCategory,
        q.QuestionType,
        q.DisplayOrder,
        (
            SELECT 
                ao.OptionId,
                ao.OptionText,
                ao.OptionValue,
                ao.DisplayOrder
            FROM MBTIAnswerOptions ao
            WHERE ao.QuestionId = q.QuestionId
            ORDER BY ao.DisplayOrder
            FOR JSON PATH
        ) AS AnswerOptions
    FROM MBTIQuestions q
    WHERE q.IsActive = 1
    ORDER BY q.DisplayOrder;
END
GO

-- Get User MBTI Test History
CREATE PROCEDURE sp_GetUserMBTIHistory
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        ts.SessionId,
        ts.StartedAt,
        ts.CompletedAt,
        ts.IsCompleted,
        ts.ResultType,
        ts.ScoreE,
        ts.ScoreI,
        ts.ScoreS,
        ts.ScoreN,
        ts.ScoreT,
        ts.ScoreF,
        ts.ScoreJ,
        ts.ScoreP,
        pt.TypeName,
        pt.TypeNickname,
        pt.IconClass,
        pt.ColorCode
    FROM MBTITestSessions ts
    LEFT JOIN MBTIPersonalityTypes pt ON ts.ResultType = pt.TypeCode
    WHERE ts.UserId = @UserId
    ORDER BY ts.StartedAt DESC;
END
GO

-- Get MBTI Personality Type Details
CREATE PROCEDURE sp_GetMBTIPersonalityType
    @TypeCode NVARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT *
    FROM MBTIPersonalityTypes
    WHERE TypeCode = @TypeCode;
END
GO

-- Get All MBTI Personality Types
CREATE PROCEDURE sp_GetAllMBTIPersonalityTypes
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT *
    FROM MBTIPersonalityTypes
    ORDER BY TypeCode;
END
GO

-- Get MBTI Test Session Details
CREATE PROCEDURE sp_GetMBTITestSession
    @SessionId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Get session info
    SELECT 
        ts.*,
        pt.TypeName,
        pt.TypeNickname,
        pt.Description,
        pt.Strengths,
        pt.Weaknesses,
        pt.CareerPaths,
        pt.FamousPersons,
        pt.IconClass,
        pt.ColorCode,
        u.FirstName,
        u.LastName,
        u.Email
    FROM MBTITestSessions ts
    LEFT JOIN MBTIPersonalityTypes pt ON ts.ResultType = pt.TypeCode
    INNER JOIN Users u ON ts.UserId = u.UserId
    WHERE ts.SessionId = @SessionId;
    
    -- Get user answers
    SELECT 
        ua.AnswerId,
        ua.QuestionId,
        ua.OptionId,
        q.QuestionText,
        q.QuestionCategory,
        ao.OptionText,
        ao.OptionValue,
        ao.ScoreValue
    FROM MBTIUserAnswers ua
    INNER JOIN MBTIQuestions q ON ua.QuestionId = q.QuestionId
    INNER JOIN MBTIAnswerOptions ao ON ua.OptionId = ao.OptionId
    WHERE ua.SessionId = @SessionId
    ORDER BY q.DisplayOrder;
END
GO

-- ============================================= 
-- Triggers for MBTI Tables
-- ============================================= 

CREATE TRIGGER tr_MBTIQuestions_UpdateTimestamp
ON MBTIQuestions
AFTER UPDATE
AS
BEGIN
    UPDATE MBTIQuestions
    SET UpdatedAt = GETDATE()
    WHERE QuestionId IN (SELECT QuestionId FROM inserted);
END
GO

CREATE TRIGGER tr_MBTIPersonalityTypes_UpdateTimestamp
ON MBTIPersonalityTypes
AFTER UPDATE
AS
BEGIN
    UPDATE MBTIPersonalityTypes
    SET UpdatedAt = GETDATE()
    WHERE TypeId IN (SELECT TypeId FROM inserted);
END
GO

-- ============================================= 
-- Triggers for Other Tables
-- ============================================= 

CREATE TRIGGER tr_Users_UpdateTimestamp
ON Users
AFTER UPDATE
AS
BEGIN
    UPDATE Users
    SET UpdatedAt = GETDATE()
    WHERE UserId IN (SELECT UserId FROM inserted);
END
GO

CREATE TRIGGER tr_BlogCategories_UpdateTimestamp
ON BlogCategories
AFTER UPDATE
AS
BEGIN
    UPDATE BlogCategories
    SET UpdatedAt = GETDATE()
    WHERE CategoryId IN (SELECT CategoryId FROM inserted);
END
GO

CREATE TRIGGER tr_BlogPosts_UpdateTimestamp
ON BlogPosts
AFTER UPDATE
AS
BEGIN
    UPDATE BlogPosts
    SET UpdatedAt = GETDATE()
    WHERE PostId IN (SELECT PostId FROM inserted);
END
GO

CREATE TRIGGER tr_Services_UpdateTimestamp
ON Services
AFTER UPDATE
AS
BEGIN
    UPDATE Services
    SET UpdatedAt = GETDATE()
    WHERE ServiceId IN (SELECT ServiceId FROM inserted);
END
GO

-- ============================================= 
-- Print Success Message
-- ============================================= 

PRINT '================================================';
PRINT 'FinAI Database with MBTI Integration Created Successfully!';
PRINT '================================================';
PRINT '';
PRINT 'Tables Created:';
PRINT '  - Roles';
PRINT '  - Users';
PRINT '  - RefreshTokens';
PRINT '  - BlogCategories';
PRINT '  - BlogPosts';
PRINT '  - BlogComments';
PRINT '  - Services';
PRINT '  - Messages';
PRINT '  - MBTIQuestions (20 questions)';
PRINT '  - MBTIAnswerOptions (40 options)';
PRINT '  - MBTITestSessions';
PRINT '  - MBTIUserAnswers';
PRINT '  - MBTIPersonalityTypes (16 types)';
PRINT '';
PRINT 'Stored Procedures Created:';
PRINT '  - sp_CreateMBTITestSession';
PRINT '  - sp_SaveMBTIAnswer';
PRINT '  - sp_CalculateMBTIResult';
PRINT '  - sp_GetMBTIQuestions';
PRINT '  - sp_GetUserMBTIHistory';
PRINT '  - sp_GetMBTIPersonalityType';
PRINT '  - sp_GetAllMBTIPersonalityTypes';
PRINT '  - sp_GetMBTITestSession';
PRINT '';
PRINT 'Sample Data Inserted:';
PRINT '  - 4 Roles';
PRINT '  - 16 MBTI Personality Types';
PRINT '  - 20 MBTI Questions';
PRINT '  - 40 Answer Options';
PRINT '';
PRINT '================================================';
GO