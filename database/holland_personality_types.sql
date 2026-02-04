-- =============================================
-- Holland Test (RIASEC) Personality Types
-- SQL Server (MSSQL) Script
-- =============================================

-- Declare variable for Holland Category ID
DECLARE @HollandCatId UNIQUEIDENTIFIER;

-- Get or Create Holland Test Category
IF NOT EXISTS (SELECT 1 FROM TestCategories WHERE CategoryCode = 'HOLLAND')
BEGIN
    SET @HollandCatId = NEWID();
    INSERT INTO TestCategories (CategoryId, CategoryCode, CategoryName, Description, IsActive, DisplayOrder, CreatedAt, UpdatedAt)
    VALUES (
        @HollandCatId,
        'HOLLAND',
        N'Holland Code (RIASEC)',
        N'Bài test Holland Code đánh giá sở thích nghề nghiệp dựa trên 6 loại tính cách: Realistic, Investigative, Artistic, Social, Enterprising, Conventional',
        1,
        3,
        GETDATE(),
        GETDATE()
    );
    PRINT 'Created Holland Test Category';
END
ELSE
BEGIN
    SELECT @HollandCatId = CategoryId FROM TestCategories WHERE CategoryCode = 'HOLLAND';
    PRINT 'Holland Test Category already exists';
END

-- =============================================
-- Insert 6 Holland Personality Types (RIASEC)
-- =============================================

-- R - Realistic (Người Thực Tế)
INSERT INTO PersonalityTypes (
    TypeId, CategoryId, TypeCode, TypeName, TypeNickname, Description,
    Strengths, Weaknesses, CareerPaths, FamousPersons,
    Advice, LearningTips, TraitsJson, CreatedAt, UpdatedAt
)
VALUES (
    NEWID(),
    @HollandCatId,
    'R',
    N'Realistic',
    N'Người Thực Tế',
    N'Người có xu hướng thích làm việc với đồ vật, máy móc, công cụ và động vật. Thích các hoạt động thực tế, cụ thể và có kết quả rõ ràng. Thường thích làm việc ngoài trời và ít quan tâm đến các hoạt động xã hội.',
    N'["Khéo tay, khéo léo với công cụ", "Có khả năng kỹ thuật tốt", "Thực tế và logic", "Kiên nhẫn với công việc chi tiết", "Thích làm việc độc lập", "Có thể lực tốt"]',
    N'["Ít quan tâm đến cảm xúc người khác", "Khó khăn trong giao tiếp xã hội", "Không thích công việc văn phòng", "Thiếu sự linh hoạt trong tư duy trừu tượng", "Có thể thiếu kỹ năng lãnh đạo"]',
    N'["Kỹ sư cơ khí", "Thợ điện", "Thợ mộc", "Kỹ thuật viên", "Nông dân", "Phi công", "Thợ sửa chữa ô tô", "Kiến trúc sư xây dựng", "Thợ hàn", "Kỹ sư xây dựng"]',
    NULL,
    N'Tập trung phát triển kỹ năng kỹ thuật chuyên sâu. Tìm kiếm các khóa học thực hành và chứng chỉ nghề. Cân nhắc học thêm kỹ năng giao tiếp để mở rộng cơ hội nghề nghiệp. Tham gia các dự án thực tế để tích lũy kinh nghiệm.',
    N'Môi trường làm việc lý tưởng: Xưởng sản xuất, công trường, phòng thí nghiệm kỹ thuật, ngoài trời. Thích làm việc với tay, sử dụng công cụ và máy móc. Ưa thích kết quả cụ thể và đo lường được.',
    NULL,
    GETDATE(),
    GETDATE()
);

-- I - Investigative (Người Nghiên Cứu)
INSERT INTO PersonalityTypes (
    TypeId, CategoryId, TypeCode, TypeName, TypeNickname, Description,
    Strengths, Weaknesses, CareerPaths, FamousPersons,
    Advice, LearningTips, TraitsJson, CreatedAt, UpdatedAt
)
VALUES (
    NEWID(),
    @HollandCatId,
    'I',
    N'Investigative',
    N'Người Nghiên Cứu',
    N'Người thích quan sát, học hỏi, điều tra, phân tích và giải quyết vấn đề. Có xu hướng làm việc với ý tưởng và tư duy hơn là con người. Thích khám phá kiến thức mới và hiểu sâu về các vấn đề phức tạp.',
    N'["Tư duy phân tích mạnh mẽ", "Khả năng giải quyết vấn đề xuất sắc", "Tò mò và ham học hỏi", "Tư duy logic và có hệ thống", "Độc lập trong công việc", "Kiên nhẫn với nghiên cứu dài hạn"]',
    N'["Có thể quá lý thuyết", "Thiếu kỹ năng giao tiếp xã hội", "Khó khăn trong việc thuyết phục người khác", "Có thể thiếu tính thực tế", "Ít quan tâm đến cảm xúc"]',
    N'["Nhà khoa học", "Nhà nghiên cứu", "Bác sĩ", "Dược sĩ", "Nhà sinh học", "Nhà hóa học", "Nhà vật lý", "Nhà toán học", "Lập trình viên", "Nhà phân tích dữ liệu", "Kỹ sư phần mềm"]',
    NULL,
    N'Tiếp tục phát triển chuyên môn sâu trong lĩnh vực quan tâm. Tham gia các hội nghị khoa học và mạng lưới chuyên gia. Cân nhắc học thêm kỹ năng trình bày và giao tiếp để chia sẻ nghiên cứu hiệu quả hơn.',
    N'Môi trường làm việc lý tưởng: Phòng thí nghiệm, thư viện, văn phòng nghiên cứu, trường đại học. Thích làm việc độc lập hoặc nhóm nhỏ. Cần không gian yên tĩnh để tập trung suy nghĩ.',
    NULL,
    GETDATE(),
    GETDATE()
);

-- A - Artistic (Người Nghệ Sĩ)
INSERT INTO PersonalityTypes (
    TypeId, CategoryId, TypeCode, TypeName, TypeNickname, Description,
    Strengths, Weaknesses, CareerPaths, FamousPersons,
    Advice, LearningTips, TraitsJson, CreatedAt, UpdatedAt
)
VALUES (
    NEWID(),
    @HollandCatId,
    'A',
    N'Artistic',
    N'Người Nghệ Sĩ',
    N'Người có xu hướng sáng tạo, thích thể hiện bản thân qua nghệ thuật, âm nhạc, văn học hoặc thiết kế. Thích làm việc trong môi trường tự do, không bị ràng buộc bởi quy tắc cứng nhắc. Đánh giá cao vẻ đẹp và sự độc đáo.',
    N'["Sáng tạo và giàu trí tưởng tượng", "Khả năng thể hiện cảm xúc tốt", "Tư duy độc đáo và khác biệt", "Linh hoạt và thích nghi", "Nhạy cảm với thẩm mỹ", "Đam mê và nhiệt huyết"]',
    N'["Thiếu tính kỷ luật", "Khó chịu với quy tắc cứng nhắc", "Có thể thiếu tính thực tế", "Dễ bị tổn thương về cảm xúc", "Khó khăn với công việc lặp đi lặp lại"]',
    N'["Họa sĩ", "Nhạc sĩ", "Nhà thiết kế đồ họa", "Nhà văn", "Diễn viên", "Nhiếp ảnh gia", "Kiến trúc sư", "Nhà thiết kế thời trang", "Đạo diễn phim", "Nhà thiết kế nội thất", "Biên tập viên"]',
    NULL,
    N'Xây dựng portfolio chuyên nghiệp để thể hiện tác phẩm. Tham gia cộng đồng nghệ sĩ và triển lãm. Học thêm kỹ năng kinh doanh và marketing để quảng bá tác phẩm. Cân bằng giữa đam mê nghệ thuật và thu nhập ổn định.',
    N'Môi trường làm việc lý tưởng: Studio nghệ thuật, văn phòng thiết kế, nhà hát, không gian sáng tạo tự do. Thích làm việc linh hoạt về thời gian. Cần môi trường truyền cảm hứng và tự do sáng tạo.',
    NULL,
    GETDATE(),
    GETDATE()
);

-- S - Social (Người Xã Hội)
INSERT INTO PersonalityTypes (
    TypeId, CategoryId, TypeCode, TypeName, TypeNickname, Description,
    Strengths, Weaknesses, CareerPaths, FamousPersons,
    Advice, LearningTips, TraitsJson, CreatedAt, UpdatedAt
)
VALUES (
    NEWID(),
    @HollandCatId,
    'S',
    N'Social',
    N'Người Xã Hội',
    N'Người thích làm việc với con người, giúp đỡ, dạy dạy, chăm sóc và hỗ trợ người khác. Có khả năng giao tiếp tốt và quan tâm đến phúc lợi của cộng đồng. Thích môi trường làm việc hợp tác và tương tác xã hội.',
    N'["Kỹ năng giao tiếp xuất sắc", "Đồng cảm và thấu hiểu người khác", "Khả năng làm việc nhóm tốt", "Kiên nhẫn và chu đáo", "Khả năng lắng nghe tích cực", "Tạo động lực cho người khác"]',
    N'["Dễ bị ảnh hưởng bởi cảm xúc người khác", "Khó từ chối yêu cầu", "Có thể thiếu tính quyết đoán", "Dễ bị kiệt sức về mặt cảm xúc", "Khó khăn với xung đột"]',
    N'["Giáo viên", "Nhà tâm lý học", "Nhân viên xã hội", "Y tá", "Cố vấn", "Nhân viên nhân sự", "Huấn luyện viên", "Nhà trị liệu", "Nhân viên chăm sóc khách hàng", "Tình nguyện viên", "Nhà tổ chức sự kiện"]',
    NULL,
    N'Phát triển kỹ năng quản lý cảm xúc và đặt ranh giới cá nhân. Học cách nói không khi cần thiết. Tham gia các khóa đào tạo về tư vấn và hỗ trợ chuyên nghiệp. Tìm kiếm sự cân bằng giữa giúp đỡ người khác và chăm sóc bản thân.',
    N'Môi trường làm việc lý tưởng: Trường học, bệnh viện, tổ chức phi lợi nhuận, văn phòng tư vấn. Thích làm việc trực tiếp với con người. Cần môi trường hỗ trợ và hợp tác.',
    NULL,
    GETDATE(),
    GETDATE()
);

-- E - Enterprising (Người Doanh Nghiệp)
INSERT INTO PersonalityTypes (
    TypeId, CategoryId, TypeCode, TypeName, TypeNickname, Description,
    Strengths, Weaknesses, CareerPaths, FamousPersons,
    Advice, LearningTips, TraitsJson, CreatedAt, UpdatedAt
)
VALUES (
    NEWID(),
    @HollandCatId,
    'E',
    N'Enterprising',
    N'Người Doanh Nghiệp',
    N'Người thích lãnh đạo, thuyết phục, quản lý và ảnh hưởng đến người khác. Có tham vọng, tự tin và thích chấp nhận rủi ro. Hướng đến mục tiêu và thành công trong kinh doanh hoặc chính trị.',
    N'["Khả năng lãnh đạo mạnh mẽ", "Tự tin và quyết đoán", "Kỹ năng thuyết phục xuất sắc", "Tham vọng và hướng đến mục tiêu", "Dám chấp nhận rủi ro", "Khả năng tổ chức và quản lý tốt"]',
    N'["Có thể quá tập trung vào quyền lực", "Thiếu kiên nhẫn", "Có thể bỏ qua chi tiết", "Dễ trở nên độc đoán", "Khó chấp nhận thất bại"]',
    N'["Doanh nhân", "Giám đốc điều hành", "Nhà quản lý", "Nhân viên bán hàng", "Luật sư", "Chính trị gia", "Nhà tiếp thị", "Nhà môi giới bất động sản", "Nhà đầu tư", "Giám đốc kinh doanh", "Nhà tư vấn quản lý"]',
    NULL,
    N'Phát triển kỹ năng lắng nghe và làm việc nhóm. Học cách cân bằng giữa tham vọng và đạo đức kinh doanh. Tham gia các khóa đào tạo lãnh đạo và quản lý. Xây dựng mạng lưới quan hệ rộng rãi trong ngành.',
    N'Môi trường làm việc lý tưởng: Văn phòng công ty, phòng họp, sự kiện networking, môi trường cạnh tranh. Thích làm việc với mục tiêu rõ ràng và thưởng dựa trên hiệu suất. Cần quyền tự chủ và cơ hội thăng tiến.',
    NULL,
    GETDATE(),
    GETDATE()
);

-- C - Conventional (Người Truyền Thống)
INSERT INTO PersonalityTypes (
    TypeId, CategoryId, TypeCode, TypeName, TypeNickname, Description,
    Strengths, Weaknesses, CareerPaths, FamousPersons,
    Advice, LearningTips, TraitsJson, CreatedAt, UpdatedAt
)
VALUES (
    NEWID(),
    @HollandCatId,
    'C',
    N'Conventional',
    N'Người Truyền Thống',
    N'Người thích làm việc với dữ liệu, số liệu, hồ sơ và theo quy trình rõ ràng. Có tính tổ chức cao, chú ý đến chi tiết và thích môi trường có cấu trúc. Đánh giá cao sự chính xác và hiệu quả.',
    N'["Tổ chức và có hệ thống", "Chú ý đến chi tiết", "Đáng tin cậy và trách nhiệm", "Khả năng làm việc với số liệu tốt", "Tuân thủ quy trình và quy định", "Kiên nhẫn với công việc lặp đi lặp lại"]',
    N'["Thiếu sự linh hoạt", "Khó thích nghi với thay đổi", "Có thể quá cứng nhắc", "Thiếu sáng tạo", "Khó khăn trong môi trường không có cấu trúc"]',
    N'["Kế toán", "Thư ký", "Nhân viên hành chính", "Kiểm toán viên", "Nhân viên ngân hàng", "Thủ quỹ", "Nhân viên kho", "Chuyên viên phân tích tài chính", "Nhân viên văn phòng", "Quản lý hồ sơ", "Chuyên viên thuế"]',
    NULL,
    N'Học thêm các công cụ và phần mềm quản lý hiện đại. Phát triển kỹ năng phân tích dữ liệu nâng cao. Cân nhắc học thêm về tự động hóa để tăng hiệu suất. Tham gia các khóa đào tạo về quản lý thay đổi để thích nghi tốt hơn.',
    N'Môi trường làm việc lý tưởng: Văn phòng có cấu trúc rõ ràng, ngân hàng, phòng kế toán, cơ quan chính phủ. Thích làm việc theo quy trình và lịch trình cố định. Cần môi trường ổn định và có thứ tự.',
    NULL,
    GETDATE(),
    GETDATE()
);

PRINT '✅ Successfully inserted 6 Holland (RIASEC) Personality Types';
PRINT 'R - Realistic (Người Thực Tế)';
PRINT 'I - Investigative (Người Nghiên Cứu)';
PRINT 'A - Artistic (Người Nghệ Sĩ)';
PRINT 'S - Social (Người Xã Hội)';
PRINT 'E - Enterprising (Người Doanh Nghiệp)';
PRINT 'C - Conventional (Người Truyền Thống)';

GO
