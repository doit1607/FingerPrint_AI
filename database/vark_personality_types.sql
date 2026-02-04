-- =============================================
-- VARK Learning Styles (4 Types)
-- SQL Server (MSSQL) Script
-- =============================================

-- Declare variable for VARK Category ID
DECLARE @VARKCatId UNIQUEIDENTIFIER;

-- Get VARK Test Category
SELECT @VARKCatId = CategoryId FROM TestCategories WHERE CategoryCode = 'VARK';

IF @VARKCatId IS NULL
BEGIN
    PRINT 'ERROR: VARK Test Category not found. Please create it first.';
    RETURN;
END

PRINT 'Found VARK Category ID: ' + CAST(@VARKCatId AS NVARCHAR(50));

-- =============================================
-- Insert 4 VARK Learning Styles
-- =============================================

-- V - Visual (Hình ảnh)
INSERT INTO PersonalityTypes (
    TypeId, CategoryId, TypeCode, TypeName, TypeNickname, Description,
    Strengths, Weaknesses, CareerPaths, FamousPersons,
    Advice, LearningTips, TraitsJson, CreatedAt, UpdatedAt
)
VALUES (
    NEWID(), @VARKCatId, 'V', N'Visual', N'Người Học Qua Hình Ảnh',
    N'Bạn học tốt nhất qua hình ảnh, sơ đồ, biểu đồ, màu sắc và các yếu tố thị giác. Bạn thích nhìn thấy thông tin được trình bày một cách trực quan và có tổ chức.',
    N'["Sử dụng sơ đồ tư duy (mind map) khi học bài mới", "Vẽ biểu đồ, infographic để tóm tắt kiến thức", "Dùng màu sắc để phân loại và ghi nhớ thông tin", "Xem video hướng dẫn và hình ảnh minh họa", "Tạo flashcard có hình ảnh và màu sắc"]',
    N'["Khó học từ bài giảng chỉ có lời nói", "Dễ bị phân tâm bởi môi trường lộn xộn", "Cần thời gian để chuyển đổi thông tin văn bản thành hình ảnh", "Có thể bỏ qua chi tiết khi chỉ nghe", "Khó ghi chú nhanh trong lúc nghe giảng"]',
    NULL,
    NULL,
    N'Đầu tư vào các công cụ vẽ và thiết kế. Tạo thói quen chuyển đổi ghi chú văn bản thành sơ đồ hình ảnh. Sử dụng nhiều màu sắc khi học. Tìm kiếm tài liệu có nhiều hình ảnh minh họa.',
    N'Sử dụng Canva, MindMeister, hoặc Notion để tạo sơ đồ. Xem video YouTube có phụ đề và hình ảnh. Vẽ sơ đồ tư duy cho mỗi chủ đề. Dùng highlighter nhiều màu khi đọc sách.',
    NULL, GETDATE(), GETDATE()
);

-- A - Aural/Auditory (Âm thanh)
INSERT INTO PersonalityTypes (
    TypeId, CategoryId, TypeCode, TypeName, TypeNickname, Description,
    Strengths, Weaknesses, CareerPaths, FamousPersons,
    Advice, LearningTips, TraitsJson, CreatedAt, UpdatedAt
)
VALUES (
    NEWID(), @VARKCatId, 'A', N'Aural', N'Người Học Qua Âm Thanh',
    N'Bạn học tốt nhất qua nghe và nói. Bạn thích thảo luận, giải thích bằng lời, nghe bài giảng và podcast. Âm thanh giúp bạn ghi nhớ thông tin hiệu quả.',
    N'["Nghe podcast và audiobook về chủ đề đang học", "Thảo luận và giải thích bài cho bạn bè", "Ghi âm bài giảng và nghe lại nhiều lần", "Đọc to bài học để ghi nhớ tốt hơn", "Tham gia nhóm học tập và tranh luận"]',
    N'["Khó học từ tài liệu chỉ có văn bản", "Dễ bị phân tâm bởi tiếng ồn xung quanh", "Cần môi trường yên tĩnh để tập trung", "Khó ghi nhớ thông tin từ hình ảnh tĩnh", "Mất nhiều thời gian hơn khi đọc sách"]',
    NULL,
    NULL,
    N'Tạo thói quen ghi âm bài giảng và nghe lại. Tham gia các buổi thảo luận nhóm thường xuyên. Giải thích bài cho người khác để củng cố kiến thức. Sử dụng âm nhạc nền khi học (nếu phù hợp).',
    N'Sử dụng Spotify, Apple Podcasts để nghe nội dung giáo dục. Dùng ứng dụng ghi âm để thu bài giảng. Tham gia study group online. Đọc to khi học thuộc.',
    NULL, GETDATE(), GETDATE()
);

-- R - Read/Write (Đọc/Viết)
INSERT INTO PersonalityTypes (
    TypeId, CategoryId, TypeCode, TypeName, TypeNickname, Description,
    Strengths, Weaknesses, CareerPaths, FamousPersons,
    Advice, LearningTips, TraitsJson, CreatedAt, UpdatedAt
)
VALUES (
    NEWID(), @VARKCatId, 'R', N'Read/Write', N'Người Học Qua Đọc Viết',
    N'Bạn học tốt nhất qua đọc và viết. Bạn thích ghi chú, viết tóm tắt, đọc sách và tài liệu văn bản. Viết giúp bạn tổ chức và ghi nhớ thông tin.',
    N'["Viết ghi chú chi tiết trong lúc học", "Tóm tắt bài học bằng văn bản của riêng mình", "Đọc nhiều sách và tài liệu tham khảo", "Làm bài tập viết và essay để củng cố kiến thức", "Tạo danh sách, outline và checklist khi học"]',
    N'["Khó học từ video không có phụ đề", "Mất nhiều thời gian để ghi chú", "Có thể bỏ lỡ thông tin quan trọng khi chỉ nghe", "Khó ghi nhớ thông tin không có văn bản", "Cần nhiều tài liệu đọc để hiểu sâu"]',
    NULL,
    NULL,
    N'Phát triển kỹ năng ghi chú nhanh và hiệu quả. Tạo thói quen viết tóm tắt sau mỗi buổi học. Đọc nhiều nguồn tài liệu khác nhau về cùng một chủ đề. Sử dụng kỹ thuật Cornell Notes.',
    N'Sử dụng Notion, Evernote, hoặc OneNote để ghi chú. Đọc sách điện tử có chức năng highlight. Viết blog hoặc summary để củng cố kiến thức. Tạo flashcard văn bản.',
    NULL, GETDATE(), GETDATE()
);

-- K - Kinesthetic (Vận động)
INSERT INTO PersonalityTypes (
    TypeId, CategoryId, TypeCode, TypeName, TypeNickname, Description,
    Strengths, Weaknesses, CareerPaths, FamousPersons,
    Advice, LearningTips, TraitsJson, CreatedAt, UpdatedAt
)
VALUES (
    NEWID(), @VARKCatId, 'K', N'Kinesthetic', N'Người Học Qua Thực Hành',
    N'Bạn học tốt nhất qua thực hành, trải nghiệm và vận động. Bạn thích làm việc với tay, thí nghiệm thực tế và học qua hành động. Bạn cần di chuyển và tương tác với môi trường.',
    N'["Thực hành và làm bài tập thực tế ngay lập tức", "Tham gia thí nghiệm, workshop và hoạt động nhóm", "Sử dụng mô hình, đồ vật cụ thể khi học", "Học qua game, simulation và role-play", "Di chuyển, đi bộ khi học thuộc hoặc ôn bài"]',
    N'["Khó học từ bài giảng lý thuyết dài", "Dễ bị chán khi ngồi yên quá lâu", "Cần nhiều thời gian thực hành hơn người khác", "Khó tập trung trong môi trường tĩnh", "Cần không gian để di chuyển khi học"]',
    NULL,
    NULL,
    N'Tìm kiếm cơ hội thực hành và trải nghiệm thực tế. Kết hợp vận động với học tập (học khi đi bộ, tập thể dục). Tham gia các khóa học có thực hành nhiều. Sử dụng công nghệ VR/AR nếu có thể.',
    N'Sử dụng Duolingo, Kahoot cho học tập tương tác. Tham gia lab, workshop thực hành. Học qua làm dự án thực tế. Nghỉ giải lao thường xuyên để vận động.',
    NULL, GETDATE(), GETDATE()
);

PRINT '✅ Successfully inserted 4 VARK Learning Styles';
PRINT '';
PRINT 'V - Visual (Hình ảnh)';
PRINT 'A - Aural (Âm thanh)';
PRINT 'R - Read/Write (Đọc/Viết)';
PRINT 'K - Kinesthetic (Vận động)';

GO
