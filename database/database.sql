-- =============================================
-- 1. AUTH & USERS MODULE
-- =============================================
CREATE TABLE Roles (
    RoleId UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWSEQUENTIALID(),
    RoleName NVARCHAR(50) NOT NULL UNIQUE,
    RoleDescription NVARCHAR(500),
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    CONSTRAINT CK_Roles_RoleName CHECK (RoleName IN ('Admin', 'User', 'Guest', 'Support'))
);
GO

CREATE TABLE Users (
    UserId UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWSEQUENTIALID(),
    Email NVARCHAR(255) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(MAX) NOT NULL,
    FirstName NVARCHAR(100) NOT NULL,
    LastName NVARCHAR(100) NOT NULL,
    PhoneNumber NVARCHAR(20),
    Gender NVARCHAR(20),
    DateOfBirth DATE,
    AvatarUrl NVARCHAR(500),
    RoleId UNIQUEIDENTIFIER NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    EmailConfirmed BIT NOT NULL DEFAULT 0,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    LastLoginAt DATETIME2,
	ResetPasswordToken NVARCHAR(MAX) NULL,
    ResetPasswordExpiry DATETIME2 NULL,
    CONSTRAINT FK_Users_Roles FOREIGN KEY (RoleId) REFERENCES Roles(RoleId),
    CONSTRAINT CK_Users_Email CHECK (Email LIKE '%@%')
);
GO

CREATE TABLE RefreshTokens (
    TokenId UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWSEQUENTIALID(),
    UserId UNIQUEIDENTIFIER NOT NULL,
    Token NVARCHAR(500) NOT NULL UNIQUE,
    ExpiresAt DATETIME2 NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    IsRevoked BIT NOT NULL DEFAULT 0,
    RevokedAt DATETIME2,
    CONSTRAINT FK_RefreshTokens_Users FOREIGN KEY (UserId) REFERENCES Users(UserId) ON DELETE CASCADE
);
GO

-- ============================================= 
-- 2. BLOG MODULE
-- ============================================= 
CREATE TABLE BlogCategories (
    CategoryId UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWSEQUENTIALID(),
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
    PostId UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWSEQUENTIALID(),
    CategoryId UNIQUEIDENTIFIER NOT NULL,
    AuthorId UNIQUEIDENTIFIER NOT NULL,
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
    CONSTRAINT CK_BlogPosts_Status CHECK (Status IN ('Draft', 'Published', 'Scheduled'))
);
GO

CREATE TABLE BlogComments (
    CommentId UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWSEQUENTIALID(),
    PostId UNIQUEIDENTIFIER NOT NULL,
    UserId UNIQUEIDENTIFIER NOT NULL,
    ParentCommentId UNIQUEIDENTIFIER, 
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
-- 3. SERVICES & PAYMENT MODULE
-- ============================================= 
CREATE TABLE Services (
    ServiceId UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWSEQUENTIALID(),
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
    SubscriptionId UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWSEQUENTIALID(),
    UserId UNIQUEIDENTIFIER NOT NULL,
    ServiceId UNIQUEIDENTIFIER NOT NULL,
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
    PaymentId UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWSEQUENTIALID(),
    UserId UNIQUEIDENTIFIER NOT NULL,
    SubscriptionId UNIQUEIDENTIFIER NULL,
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
    HistoryId UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWSEQUENTIALID(),
    SubscriptionId UNIQUEIDENTIFIER NOT NULL,
    Action NVARCHAR(50) NOT NULL,
    OldStatus NVARCHAR(50) NULL,
    NewStatus NVARCHAR(50) NULL,
    Reason NVARCHAR(500) NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    PerformedByUserId UNIQUEIDENTIFIER NULL,
    CONSTRAINT FK_SubscriptionHistory_Subscriptions FOREIGN KEY (SubscriptionId) REFERENCES UserSubscriptions(SubscriptionId),
    CONSTRAINT FK_SubscriptionHistory_Users FOREIGN KEY (PerformedByUserId) REFERENCES Users(UserId),
    CONSTRAINT CK_SubscriptionHistory_Action CHECK (Action IN ('Created','Activated', 'Renewed', 'Cancelled', 'Expired', 'Upgraded', 'Downgraded'))
);
GO

CREATE TABLE Messages (
    MessageId UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWSEQUENTIALID(),
    SenderId UNIQUEIDENTIFIER NULL,
    SenderName NVARCHAR(100) NULL,
    GuestSessionId VARCHAR(100) NULL,
    ReceiverId UNIQUEIDENTIFIER,
    Content NVARCHAR(MAX) NOT NULL,
    AttachmentUrl NVARCHAR(500),
    IsRead BIT NOT NULL DEFAULT 0,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Messages_Sender FOREIGN KEY (SenderId) REFERENCES Users(UserId),
    CONSTRAINT FK_Messages_Receiver FOREIGN KEY (ReceiverId) REFERENCES Users(UserId)
);
GO

-- ============================================= 
-- ⭐ 4. MULTI-TEST & FINGERPRINT SYSTEM (CORE)
-- ============================================= 

-- 4.1 TEST CATEGORIES
CREATE TABLE TestCategories (
    CategoryId UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWSEQUENTIALID(),
    CategoryName NVARCHAR(100) NOT NULL UNIQUE,
    CategoryCode NVARCHAR(50) NOT NULL UNIQUE, -- VD: 'mbti', 'vark', 'disc'
    Description NVARCHAR(1000),
    IsActive BIT NOT NULL DEFAULT 1,
    DisplayOrder INT NOT NULL DEFAULT 0,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT GETDATE()
);
GO

-- 4.2 TESTS
CREATE TABLE Tests (
    TestId UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWSEQUENTIALID(),
    CategoryId UNIQUEIDENTIFIER NOT NULL,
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

-- 4.3 QUESTIONS
CREATE TABLE Questions (
    QuestionId UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWSEQUENTIALID(),
    TestId UNIQUEIDENTIFIER NOT NULL,
    QuestionText NVARCHAR(1000) NOT NULL,
    QuestionType NVARCHAR(50) NOT NULL DEFAULT 'SingleChoice',
    QuestionCategory NVARCHAR(100),
    DisplayOrder INT NOT NULL DEFAULT 0,
    IsRequired BIT NOT NULL DEFAULT 1,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Questions_Tests FOREIGN KEY (TestId) REFERENCES Tests(TestId) ON DELETE CASCADE
);
GO

-- 4.4 ANSWER OPTIONS
CREATE TABLE AnswerOptions (
    OptionId UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWSEQUENTIALID(),
    QuestionId UNIQUEIDENTIFIER NOT NULL,
    OptionText NVARCHAR(500) NOT NULL,
    OptionValue NVARCHAR(50),
    PointValue INT NOT NULL DEFAULT 0,
    ScoreDimension NVARCHAR(50),
    DisplayOrder INT NOT NULL DEFAULT 0,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_AnswerOptions_Questions FOREIGN KEY (QuestionId) REFERENCES Questions(QuestionId) ON DELETE CASCADE
);
GO

-- 4.5 TEST SESSIONS
CREATE TABLE TestSessions (
    SessionId UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWSEQUENTIALID(),
    UserId UNIQUEIDENTIFIER NOT NULL,
    TestId UNIQUEIDENTIFIER NOT NULL,
    StartedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    CompletedAt DATETIME2,
    IsCompleted BIT NOT NULL DEFAULT 0,
    TotalScore INT DEFAULT 0,
    ResultJson NVARCHAR(MAX),
    ResultTypeCode NVARCHAR(50),
    CONSTRAINT FK_TestSessions_Users FOREIGN KEY (UserId) REFERENCES Users(UserId) ON DELETE CASCADE,
    CONSTRAINT FK_TestSessions_Tests FOREIGN KEY (TestId) REFERENCES Tests(TestId)
);
GO

-- 4.6 USER ANSWERS
CREATE TABLE UserAnswers (
    AnswerId UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWSEQUENTIALID(),
    SessionId UNIQUEIDENTIFIER NOT NULL,
    QuestionId UNIQUEIDENTIFIER NOT NULL,
    SelectedOptionId UNIQUEIDENTIFIER,
    AnswerValue INT,
    AnswerText NVARCHAR(MAX),
    AnsweredAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_UserAnswers_Sessions FOREIGN KEY (SessionId) REFERENCES TestSessions(SessionId) ON DELETE CASCADE,
    CONSTRAINT FK_UserAnswers_Questions FOREIGN KEY (QuestionId) REFERENCES Questions(QuestionId),
    CONSTRAINT FK_UserAnswers_Options FOREIGN KEY (SelectedOptionId) REFERENCES AnswerOptions(OptionId),
    CONSTRAINT UQ_UserAnswers_Session_Question UNIQUE (SessionId, QuestionId)
);
GO

CREATE TABLE PersonalityTypes (
    TypeId UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWSEQUENTIALID(),
    CategoryId UNIQUEIDENTIFIER NOT NULL,
    TypeCode NVARCHAR(50) NOT NULL,
    TypeName NVARCHAR(200) NOT NULL,
    TypeNickname NVARCHAR(200),
    Description NVARCHAR(MAX),
    Strengths NVARCHAR(MAX),
	LearningTips NVARCHAR(MAX),
    Weaknesses NVARCHAR(MAX),
    CareerPaths NVARCHAR(MAX),
	Advice NVARCHAR(MAX), 
    TraitsJson NVARCHAR(MAX),     
    FamousPersons NVARCHAR(500),
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_PersonalityTypes_Categories FOREIGN KEY (CategoryId) REFERENCES TestCategories(CategoryId),
    CONSTRAINT UQ_PersonalityTypes_Category_Code UNIQUE (CategoryId, TypeCode)
);
GO

-- 4.8 FINGERPRINT INPUT
CREATE TABLE FingerprintSubmissions (
    SubmissionId UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWSEQUENTIALID(),
    UserId UNIQUEIDENTIFIER NOT NULL,
    Status NVARCHAR(50) DEFAULT 'Analyzing', 
    SubmissionType NVARCHAR(20) DEFAULT '2_Fingers',
    CreatedAt DATETIME2 DEFAULT GETDATE(),
    UpdatedAt DATETIME2 DEFAULT GETDATE(),
    CONSTRAINT FK_Submissions_Users FOREIGN KEY (UserId) REFERENCES Users(UserId) ON DELETE CASCADE
);
GO

-- 4.9 FINGERPRINT DETAILS
CREATE TABLE FingerprintImages (
    ImageId UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWSEQUENTIALID(),
    SubmissionId UNIQUEIDENTIFIER NOT NULL,
    FingerCode VARCHAR(10) NOT NULL,
    ImageUrl NVARCHAR(500),
    PatternType NVARCHAR(50),
    ConfidenceScore DECIMAL(5,2),
    QualityScore INT,
    CONSTRAINT FK_Images_Submissions FOREIGN KEY (SubmissionId) REFERENCES FingerprintSubmissions(SubmissionId) ON DELETE CASCADE
);
GO

-- ============================================= 
-- 5. AI ANALYSIS & REPORT (OUTPUT)
-- ============================================= 

-- 5.1 CAREER DATA
CREATE TABLE CareerIndustries (
    IndustryId UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWSEQUENTIALID(),
    IndustryName NVARCHAR(200) NOT NULL,
    IndustryCode NVARCHAR(50) UNIQUE
);
GO

CREATE TABLE Careers (
    CareerId UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWSEQUENTIALID(),
    IndustryId UNIQUEIDENTIFIER NOT NULL,
    CareerName NVARCHAR(200) NOT NULL,
    Description NVARCHAR(MAX),
    AverageSalary NVARCHAR(100),
    CONSTRAINT FK_Careers_Industries FOREIGN KEY (IndustryId) REFERENCES CareerIndustries(IndustryId)
);
GO

-- 5.2 FINAL REPORT
CREATE TABLE AnalysisReports (
    ReportId UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWSEQUENTIALID(),
    UserId UNIQUEIDENTIFIER NOT NULL,
    
    -- Link tới dữ liệu đầu vào
    TestSessionId UNIQUEIDENTIFIER NULL, 
    FingerprintSubmissionId UNIQUEIDENTIFIER NULL, -- ✅ Đã sửa thành UNIQUEIDENTIFIER
    
    ReportTitle NVARCHAR(500), 
    
    -- Nội dung AI viết
    ExecutiveSummary NVARCHAR(MAX),
    PersonalityAnalysis NVARCHAR(MAX),
    StrengthWeaknessAnalysis NVARCHAR(MAX),
    DevelopmentAdvice NVARCHAR(MAX),
    
    CreatedAt DATETIME2 DEFAULT GETDATE(),
    
    CONSTRAINT FK_Reports_Users FOREIGN KEY (UserId) REFERENCES Users(UserId),
    CONSTRAINT FK_Reports_TestSessions FOREIGN KEY (TestSessionId) REFERENCES TestSessions(SessionId),
    CONSTRAINT FK_Reports_Fingerprints FOREIGN KEY (FingerprintSubmissionId) REFERENCES FingerprintSubmissions(SubmissionId)
);
GO

-- 5.3 REPORT RECOMMENDATIONS
CREATE TABLE ReportCareerRecommendations (
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWSEQUENTIALID(),
    ReportId UNIQUEIDENTIFIER NOT NULL,
    CareerId UNIQUEIDENTIFIER NOT NULL,
    MatchPercentage INT,
    Reasoning NVARCHAR(MAX),
    
    CONSTRAINT FK_Rec_Reports FOREIGN KEY (ReportId) REFERENCES AnalysisReports(ReportId) ON DELETE CASCADE,
    CONSTRAINT FK_Rec_Careers FOREIGN KEY (CareerId) REFERENCES Careers(CareerId)
);
GO

-- ============================================= 
-- 6. INDEXING (OPTIMIZATION)
-- Chạy phần này để hệ thống nhanh gấp 10 lần
-- ============================================= 
CREATE INDEX IX_Users_Email ON Users(Email);
CREATE INDEX IX_BlogPosts_Slug ON BlogPosts(Slug);
CREATE INDEX IX_BlogPosts_CategoryId ON BlogPosts(CategoryId);
CREATE INDEX IX_Tests_CategoryId ON Tests(CategoryId);
CREATE INDEX IX_Questions_TestId ON Questions(TestId);
CREATE INDEX IX_AnswerOptions_QuestionId ON AnswerOptions(QuestionId);
CREATE INDEX IX_TestSessions_UserId ON TestSessions(UserId);
CREATE INDEX IX_UserAnswers_SessionId ON UserAnswers(SessionId);
CREATE INDEX IX_FingerprintSubmissions_UserId ON FingerprintSubmissions(UserId);
CREATE INDEX IX_AnalysisReports_UserId ON AnalysisReports(UserId);
CREATE INDEX IX_ReportCareerRecommendations_ReportId ON ReportCareerRecommendations(ReportId);
GO