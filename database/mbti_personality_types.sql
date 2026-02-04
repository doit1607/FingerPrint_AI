-- =============================================
-- MBTI Personality Types (16 Types)
-- SQL Server (MSSQL) Script
-- =============================================

-- Declare variable for MBTI Category ID
DECLARE @MBTICatId UNIQUEIDENTIFIER;

-- Get MBTI Test Category
SELECT @MBTICatId = CategoryId FROM TestCategories WHERE CategoryCode = 'MBTI';

IF @MBTICatId IS NULL
BEGIN
    PRINT 'ERROR: MBTI Test Category not found. Please create it first.';
    RETURN;
END

PRINT 'Found MBTI Category ID: ' + CAST(@MBTICatId AS NVARCHAR(50));

-- =============================================
-- ANALYSTS GROUP (NT)
-- =============================================

-- INTJ - The Architect
INSERT INTO PersonalityTypes (
    TypeId, CategoryId, TypeCode, TypeName, TypeNickname, Description,
    Strengths, Weaknesses, CareerPaths, FamousPersons,
    Advice, LearningTips, TraitsJson, CreatedAt, UpdatedAt
)
VALUES (
    NEWID(), @MBTICatId, 'INTJ', N'The Architect', N'Kiến Trúc Sư',
    N'Người có tầm nhìn chiến lược, sáng tạo và độc lập. Luôn tìm kiếm sự hoàn hảo trong mọi việc và có khả năng nhìn xa trông rộng.',
    N'["Tư duy logic và phân tích mạnh mẽ", "Khả năng lập kế hoạch dài hạn xuất sắc", "Độc lập và tự tin trong quyết định", "Sáng tạo trong giải quyết vấn đề phức tạp", "Kiên định với mục tiêu", "Học hỏi nhanh và hiệu quả"]',
    N'["Có thể quá phê phán bản thân và người khác", "Khó khăn trong thể hiện cảm xúc", "Cầu toàn đến mức khắt khe", "Thiếu kiên nhẫn với người chậm hiểu", "Có thể bỏ qua chi tiết nhỏ", "Khó làm việc nhóm nếu không được tôn trọng"]',
    N'["Kỹ sư phần mềm", "Kiến trúc sư", "Nhà khoa học", "Chuyên gia phân tích dữ liệu", "Nhà tư vấn chiến lược", "Giáo sư đại học", "Nhà nghiên cứu", "Lập trình viên", "Nhà thiết kế hệ thống"]',
    N'["Elon Musk", "Mark Zuckerberg", "Isaac Newton", "Nikola Tesla", "Stephen Hawking"]',
    N'Tập trung phát triển kỹ năng giao tiếp và làm việc nhóm. Học cách lắng nghe ý kiến người khác và thể hiện cảm xúc một cách tự nhiên hơn. Cân bằng giữa hoàn hảo và thực tế.',
    N'Thích học qua nghiên cứu độc lập và tư duy logic. Cần môi trường yên tĩnh để tập trung. Học tốt qua sách, tài liệu chuyên sâu và giải quyết vấn đề thực tế.',
    NULL, GETDATE(), GETDATE()
);

-- INTP - The Thinker
INSERT INTO PersonalityTypes (
    TypeId, CategoryId, TypeCode, TypeName, TypeNickname, Description,
    Strengths, Weaknesses, CareerPaths, FamousPersons,
    Advice, LearningTips, TraitsJson, CreatedAt, UpdatedAt
)
VALUES (
    NEWID(), @MBTICatId, 'INTP', N'The Thinker', N'Nhà Tư Duy',
    N'Người tư duy logic, sáng tạo và tò mò. Thích khám phá ý tưởng và lý thuyết mới, luôn đặt câu hỏi về mọi thứ xung quanh.',
    N'["Tư duy phân tích và logic xuất sắc", "Sáng tạo và đổi mới", "Linh hoạt trong tư duy", "Khách quan và công bằng", "Khả năng giải quyết vấn đề phức tạp", "Tò mò và ham học hỏi"]',
    N'["Thiếu tính thực tế trong thực hiện", "Khó khăn trong việc hoàn thành công việc", "Tránh né xung đột và đối đầu", "Có thể quá lý thuyết", "Thiếu kỹ năng tổ chức", "Dễ bị phân tâm"]',
    N'["Nhà nghiên cứu", "Nhà phát minh", "Lập trình viên", "Nhà triết học", "Nhà toán học", "Nhà phân tích dữ liệu", "Nhà vật lý", "Kỹ sư phần mềm", "Nhà thiết kế game"]',
    N'["Albert Einstein", "Bill Gates", "Ada Lovelace", "Charles Darwin", "Marie Curie"]',
    N'Học cách biến ý tưởng thành hành động cụ thể. Phát triển kỹ năng quản lý thời gian và tổ chức công việc. Tham gia các dự án thực tế để áp dụng kiến thức.',
    N'Học tốt qua tự nghiên cứu và khám phá. Thích lý thuyết và khái niệm trừu tượng. Cần thời gian để suy ngẫm và kết nối các ý tưởng.',
    NULL, GETDATE(), GETDATE()
);

-- ENTJ - The Commander
INSERT INTO PersonalityTypes (
    TypeId, CategoryId, TypeCode, TypeName, TypeNickname, Description,
    Strengths, Weaknesses, CareerPaths, FamousPersons,
    Advice, LearningTips, TraitsJson, CreatedAt, UpdatedAt
)
VALUES (
    NEWID(), @MBTICatId, 'ENTJ', N'The Commander', N'Người Chỉ Huy',
    N'Lãnh đạo tự nhiên, quyết đoán và tham vọng. Giỏi tổ chức và điều phối mọi người để đạt được mục tiêu chung.',
    N'["Khả năng lãnh đạo và quản lý mạnh mẽ", "Tư duy chiến lược dài hạn", "Quyết đoán và tự tin", "Hiệu quả trong tổ chức", "Khả năng thuyết phục cao", "Hướng đến kết quả"]',
    N'["Có thể quá độc đoán và áp đặt", "Thiếu kiên nhẫn với người chậm", "Khó chấp nhận cảm xúc", "Có thể quá khắt khe", "Thiếu sự đồng cảm", "Dễ bỏ qua chi tiết"]',
    N'["Giám đốc điều hành (CEO)", "Doanh nhân", "Luật sư", "Quản lý dự án", "Nhà tư vấn chiến lược", "Chính trị gia", "Giám đốc kinh doanh", "Nhà đầu tư", "Quản lý cấp cao"]',
    N'["Steve Jobs", "Margaret Thatcher", "Napoleon Bonaparte", "Franklin D. Roosevelt", "Gordon Ramsay"]',
    N'Phát triển kỹ năng lắng nghe và đồng cảm. Học cách đánh giá cao đóng góp của người khác. Cân bằng giữa hiệu quả và quan hệ con người.',
    N'Học tốt qua thảo luận và tranh luận. Thích môi trường cạnh tranh và thử thách. Học nhanh khi có mục tiêu rõ ràng.',
    NULL, GETDATE(), GETDATE()
);

-- ENTP - The Debater
INSERT INTO PersonalityTypes (
    TypeId, CategoryId, TypeCode, TypeName, TypeNickname, Description,
    Strengths, Weaknesses, CareerPaths, FamousPersons,
    Advice, LearningTips, TraitsJson, CreatedAt, UpdatedAt
)
VALUES (
    NEWID(), @MBTICatId, 'ENTP', N'The Debater', N'Người Tranh Luận',
    N'Người đổi mới sáng tạo, thích thách thức và tranh luận. Luôn tìm kiếm cơ hội mới và không ngại phá vỡ quy tắc.',
    N'["Sáng tạo và đổi mới", "Khả năng giao tiếp và tranh luận xuất sắc", "Linh hoạt và thích nghi nhanh", "Tư duy nhanh nhạy", "Dám chấp nhận rủi ro", "Nhiệt huyết với ý tưởng mới"]',
    N'["Thiếu tính kiên trì và nhất quán", "Có thể gây tranh cãi không cần thiết", "Khó tập trung lâu dài", "Thiếu tính thực tế", "Dễ bỏ dở công việc", "Không thích chi tiết"]',
    N'["Doanh nhân", "Nhà sáng tạo nội dung", "Marketing và quảng cáo", "Nhà tư vấn", "Luật sư", "Nhà phát minh", "Nhà báo", "Diễn giả", "Nhà thiết kế sản phẩm"]',
    N'["Mark Twain", "Thomas Edison", "Leonardo da Vinci", "Walt Disney", "Steve Wozniak"]',
    N'Học cách hoàn thành những gì đã bắt đầu. Phát triển kỹ năng quản lý thời gian. Tập trung vào một vài dự án thay vì lan man nhiều ý tưởng.',
    N'Học tốt qua tranh luận và thảo luận. Thích môi trường năng động và đa dạng. Cần sự tự do để khám phá và thử nghiệm.',
    NULL, GETDATE(), GETDATE()
);

-- =============================================
-- DIPLOMATS GROUP (NF)
-- =============================================

-- INFJ - The Advocate
INSERT INTO PersonalityTypes (
    TypeId, CategoryId, TypeCode, TypeName, TypeNickname, Description,
    Strengths, Weaknesses, CareerPaths, FamousPersons,
    Advice, LearningTips, TraitsJson, CreatedAt, UpdatedAt
)
VALUES (
    NEWID(), @MBTICatId, 'INFJ', N'The Advocate', N'Người Bảo Vệ',
    N'Người lý tưởng hóa, sâu sắc và có trực giác mạnh. Luôn tìm kiếm ý nghĩa và mục đích trong cuộc sống, muốn giúp đỡ người khác.',
    N'["Trực giác và thấu hiểu sâu sắc", "Đồng cảm và quan tâm người khác", "Sáng tạo và có tầm nhìn", "Kiên định với giá trị", "Khả năng truyền cảm hứng", "Tư duy chiến lược"]',
    N'["Dễ bị kiệt sức về mặt cảm xúc", "Quá lý tưởng hóa", "Khó mở lòng với người khác", "Dễ bị tổn thương", "Cầu toàn với bản thân", "Tránh xung đột"]',
    N'["Nhà tâm lý học", "Cố vấn", "Nhà văn", "Giáo viên", "Nhân viên xã hội", "Nhà trị liệu", "Nhà hoạt động xã hội", "Nghệ sĩ", "Nhà tư vấn"]',
    N'["Martin Luther King Jr.", "Nelson Mandela", "Mother Teresa", "Plato", "Carl Jung"]',
    N'Học cách đặt ranh giới và chăm sóc bản thân. Không cần phải cứu mọi người. Tìm kiếm sự cân bằng giữa lý tưởng và thực tế.',
    N'Học tốt qua kết nối ý nghĩa và giá trị. Thích môi trường yên tĩnh và sâu sắc. Cần thời gian để suy ngẫm và nội tâm hóa.',
    NULL, GETDATE(), GETDATE()
);

-- INFP - The Mediator
INSERT INTO PersonalityTypes (
    TypeId, CategoryId, TypeCode, TypeName, TypeNickname, Description,
    Strengths, Weaknesses, CareerPaths, FamousPersons,
    Advice, LearningTips, TraitsJson, CreatedAt, UpdatedAt
)
VALUES (
    NEWID(), @MBTICatId, 'INFP', N'The Mediator', N'Người Hòa Giải',
    N'Người lý tưởng, sáng tạo và trung thành với giá trị của mình. Luôn tìm kiếm sự hài hòa và ý nghĩa trong cuộc sống.',
    N'["Sáng tạo và giàu trí tưởng tượng", "Đồng cảm và thấu hiểu", "Trung thành với giá trị", "Linh hoạt và cởi mở", "Khả năng viết và thể hiện tốt", "Tư duy độc đáo"]',
    N'["Quá lý tưởng hóa", "Dễ bị tổn thương về cảm xúc", "Khó đưa ra quyết định", "Tránh xung đột", "Thiếu tính thực tế", "Dễ bị phân tâm"]',
    N'["Nhà văn", "Nghệ sĩ", "Nhà tâm lý học", "Giáo viên", "Nhà thiết kế đồ họa", "Nhà trị liệu", "Nhà tư vấn", "Nhạc sĩ", "Nhiếp ảnh gia"]',
    N'["William Shakespeare", "J.R.R. Tolkien", "Vincent van Gogh", "Johnny Depp", "Audrey Hepburn"]',
    N'Học cách biến ý tưởng thành hành động. Phát triển kỹ năng ra quyết định. Cân bằng giữa lý tưởng và thực tế.',
    N'Học tốt qua sáng tạo và thể hiện cá nhân. Thích môi trường tự do và linh hoạt. Cần kết nối cảm xúc với nội dung học.',
    NULL, GETDATE(), GETDATE()
);

-- ENFJ - The Protagonist
INSERT INTO PersonalityTypes (
    TypeId, CategoryId, TypeCode, TypeName, TypeNickname, Description,
    Strengths, Weaknesses, CareerPaths, FamousPersons,
    Advice, LearningTips, TraitsJson, CreatedAt, UpdatedAt
)
VALUES (
    NEWID(), @MBTICatId, 'ENFJ', N'The Protagonist', N'Người Dẫn Dắt',
    N'Người lãnh đạo tự nhiên, nhiệt tình và truyền cảm hứng. Giỏi động viên và phát triển người khác.',
    N'["Khả năng lãnh đạo và truyền cảm hứng", "Đồng cảm và thấu hiểu", "Giao tiếp xuất sắc", "Tổ chức và lập kế hoạch tốt", "Nhiệt tình và tích cực", "Quan tâm đến người khác"]',
    N'["Quá quan tâm đến ý kiến người khác", "Dễ bị kiệt sức", "Khó nói không", "Có thể quá lý tưởng", "Thiếu sự khách quan", "Dễ bị tổn thương"]',
    N'["Giáo viên", "Huấn luyện viên", "Nhà tư vấn", "Nhân viên nhân sự", "Nhà tổ chức sự kiện", "Nhà hoạt động xã hội", "Giám đốc phi lợi nhuận", "Diễn giả", "Quản lý nhóm"]',
    N'["Barack Obama", "Oprah Winfrey", "Martin Luther King Jr.", "Maya Angelou", "Nelson Mandela"]',
    N'Học cách đặt ranh giới và nói không. Chăm sóc bản thân trước khi giúp người khác. Cân bằng giữa cho đi và nhận lại.',
    N'Học tốt qua tương tác và thảo luận nhóm. Thích môi trường hợp tác. Cần kết nối với người khác để học hiệu quả.',
    NULL, GETDATE(), GETDATE()
);

-- ENFP - The Campaigner
INSERT INTO PersonalityTypes (
    TypeId, CategoryId, TypeCode, TypeName, TypeNickname, Description,
    Strengths, Weaknesses, CareerPaths, FamousPersons,
    Advice, LearningTips, TraitsJson, CreatedAt, UpdatedAt
)
VALUES (
    NEWID(), @MBTICatId, 'ENFP', N'The Campaigner', N'Người Vận Động',
    N'Người nhiệt tình, sáng tạo và xã hội. Luôn tìm kiếm khả năng mới và kết nối với người khác.',
    N'["Nhiệt tình và tràn đầy năng lượng", "Sáng tạo và đổi mới", "Giao tiếp xuất sắc", "Linh hoạt và thích nghi", "Lạc quan và tích cực", "Khả năng kết nối con người"]',
    N'["Dễ bị phân tâm", "Thiếu tính kiên trì", "Khó tập trung vào chi tiết", "Quá lý tưởng", "Dễ bị kiệt sức", "Khó đưa ra quyết định"]',
    N'["Nhà sáng tạo nội dung", "Marketing", "Nhà tư vấn", "Giáo viên", "Diễn viên", "Nhà tổ chức sự kiện", "Nhà báo", "Nhà thiết kế", "Huấn luyện viên"]',
    N'["Robin Williams", "Ellen DeGeneres", "Walt Disney", "Mark Twain", "Robert Downey Jr."]',
    N'Học cách hoàn thành công việc đã bắt đầu. Phát triển kỹ năng quản lý thời gian. Tập trung vào ít mục tiêu hơn nhưng sâu hơn.',
    N'Học tốt qua trải nghiệm và tương tác. Thích môi trường năng động và đa dạng. Cần sự tự do và sáng tạo.',
    NULL, GETDATE(), GETDATE()
);

-- =============================================
-- SENTINELS GROUP (SJ)
-- =============================================

-- ISTJ - The Logistician
INSERT INTO PersonalityTypes (
    TypeId, CategoryId, TypeCode, TypeName, TypeNickname, Description,
    Strengths, Weaknesses, CareerPaths, FamousPersons,
    Advice, LearningTips, TraitsJson, CreatedAt, UpdatedAt
)
VALUES (
    NEWID(), @MBTICatId, 'ISTJ', N'The Logistician', N'Người Hậu Cần',
    N'Người thực tế, có trách nhiệm và đáng tin cậy. Luôn tuân thủ quy tắc và hoàn thành nhiệm vụ một cách chính xác.',
    N'["Đáng tin cậy và có trách nhiệm", "Tổ chức và có hệ thống", "Chú ý đến chi tiết", "Kiên nhẫn và kiên định", "Thực tế và logic", "Tuân thủ quy tắc"]',
    N'["Thiếu sự linh hoạt", "Khó thích nghi với thay đổi", "Có thể quá cứng nhắc", "Thiếu sự sáng tạo", "Khó thể hiện cảm xúc", "Quá tập trung vào chi tiết"]',
    N'["Kế toán", "Kiểm toán viên", "Quản lý dự án", "Luật sư", "Bác sĩ", "Kỹ sư", "Quản lý hành chính", "Nhà phân tích", "Quân đội"]',
    N'["George Washington", "Warren Buffett", "Angela Merkel", "Natalie Portman", "Denzel Washington"]',
    N'Học cách linh hoạt và cởi mở với thay đổi. Phát triển kỹ năng sáng tạo. Cân bằng giữa quy tắc và sự linh hoạt.',
    N'Học tốt qua cấu trúc và hệ thống rõ ràng. Thích môi trường có tổ chức. Cần thời gian để tiếp thu từng bước.',
    NULL, GETDATE(), GETDATE()
);

-- ISFJ - The Defender
INSERT INTO PersonalityTypes (
    TypeId, CategoryId, TypeCode, TypeName, TypeNickname, Description,
    Strengths, Weaknesses, CareerPaths, FamousPersons,
    Advice, LearningTips, TraitsJson, CreatedAt, UpdatedAt
)
VALUES (
    NEWID(), @MBTICatId, 'ISFJ', N'The Defender', N'Người Bảo Vệ',
    N'Người chu đáo, tận tâm và bảo vệ. Luôn quan tâm đến nhu cầu của người khác và duy trì truyền thống.',
    N'["Chu đáo và quan tâm", "Đáng tin cậy và trung thành", "Kiên nhẫn và cần cù", "Chú ý đến chi tiết", "Hỗ trợ và bảo vệ người khác", "Có trách nhiệm"]',
    N'["Khó nói không", "Dễ bị lợi dụng", "Quá khiêm tốn", "Tránh xung đột", "Khó thích nghi với thay đổi", "Quá quan tâm đến ý kiến người khác"]',
    N'["Y tá", "Giáo viên", "Nhân viên xã hội", "Thư ký", "Nhà tâm lý học", "Nhân viên hành chính", "Nhà trị liệu", "Kế toán", "Thủ thư"]',
    N'["Mother Teresa", "Queen Elizabeth II", "Kate Middleton", "Rosa Parks", "Jimmy Carter"]',
    N'Học cách đặt ranh giới và ưu tiên bản thân. Phát triển kỹ năng nói không. Cân bằng giữa cho đi và nhận lại.',
    N'Học tốt qua thực hành và ví dụ cụ thể. Thích môi trường ổn định và hỗ trợ. Cần thấy ứng dụng thực tế.',
    NULL, GETDATE(), GETDATE()
);

-- ESTJ - The Executive
INSERT INTO PersonalityTypes (
    TypeId, CategoryId, TypeCode, TypeName, TypeNickname, Description,
    Strengths, Weaknesses, CareerPaths, FamousPersons,
    Advice, LearningTips, TraitsJson, CreatedAt, UpdatedAt
)
VALUES (
    NEWID(), @MBTICatId, 'ESTJ', N'The Executive', N'Người Điều Hành',
    N'Người quản lý tự nhiên, có tổ chức và quyết đoán. Giỏi điều hành và duy trì trật tự.',
    N'["Khả năng quản lý và tổ chức xuất sắc", "Quyết đoán và hiệu quả", "Trung thực và trực tiếp", "Có trách nhiệm", "Thực tế và logic", "Tuân thủ quy tắc"]',
    N'["Có thể quá cứng nhắc", "Thiếu sự linh hoạt", "Khó chấp nhận ý kiến khác", "Quá tập trung vào quy tắc", "Thiếu sự đồng cảm", "Không thích thay đổi"]',
    N'["Quản lý cấp cao", "Giám đốc điều hành", "Luật sư", "Quân đội", "Cảnh sát", "Quản lý dự án", "Kế toán trưởng", "Giám đốc vận hành", "Chính trị gia"]',
    N'["Judge Judy", "John D. Rockefeller", "Sonia Sotomayor", "Frank Sinatra", "Lyndon B. Johnson"]',
    N'Học cách lắng nghe và cởi mở với ý kiến khác. Phát triển kỹ năng đồng cảm. Cân bằng giữa hiệu quả và quan hệ.',
    N'Học tốt qua cấu trúc rõ ràng và mục tiêu cụ thể. Thích môi trường có tổ chức. Cần thấy kết quả thực tế.',
    NULL, GETDATE(), GETDATE()
);

-- ESFJ - The Consul
INSERT INTO PersonalityTypes (
    TypeId, CategoryId, TypeCode, TypeName, TypeNickname, Description,
    Strengths, Weaknesses, CareerPaths, FamousPersons,
    Advice, LearningTips, TraitsJson, CreatedAt, UpdatedAt
)
VALUES (
    NEWID(), @MBTICatId, 'ESFJ', N'The Consul', N'Người Lãnh Sự',
    N'Người quan tâm, hỗ trợ và xã hội. Luôn muốn giúp đỡ và tạo sự hài hòa trong cộng đồng.',
    N'["Quan tâm và hỗ trợ người khác", "Giao tiếp và xã hội tốt", "Có tổ chức và có trách nhiệm", "Trung thành và tận tâm", "Tạo không khí tích cực", "Thực tế và chu đáo"]',
    N'["Quá quan tâm đến ý kiến người khác", "Dễ bị tổn thương", "Khó nói không", "Tránh xung đột", "Cần được công nhận", "Khó thích nghi với thay đổi"]',
    N'["Giáo viên", "Y tá", "Nhân viên xã hội", "Nhân viên chăm sóc khách hàng", "Nhà tổ chức sự kiện", "Nhân viên nhân sự", "Quản lý văn phòng", "Tư vấn viên", "Nhà trị liệu"]',
    N'["Taylor Swift", "Jennifer Garner", "Sally Field", "Danny Glover", "Bill Clinton"]',
    N'Học cách đặt ranh giới và ưu tiên bản thân. Phát triển sự tự tin nội tại. Không cần phải làm hài lòng mọi người.',
    N'Học tốt qua tương tác xã hội và làm việc nhóm. Thích môi trường hỗ trợ. Cần kết nối với người khác.',
    NULL, GETDATE(), GETDATE()
);

-- =============================================
-- EXPLORERS GROUP (SP)
-- =============================================

-- ISTP - The Virtuoso
INSERT INTO PersonalityTypes (
    TypeId, CategoryId, TypeCode, TypeName, TypeNickname, Description,
    Strengths, Weaknesses, CareerPaths, FamousPersons,
    Advice, LearningTips, TraitsJson, CreatedAt, UpdatedAt
)
VALUES (
    NEWID(), @MBTICatId, 'ISTP', N'The Virtuoso', N'Người Nghệ Nhân',
    N'Người thực tế, khéo tay và linh hoạt. Thích khám phá cách thức hoạt động của mọi thứ và giải quyết vấn đề thực tế.',
    N'["Khéo tay và thực tế", "Giải quyết vấn đề nhanh", "Linh hoạt và thích nghi", "Logic và phân tích", "Bình tĩnh trong khủng hoảng", "Độc lập"]',
    N'["Khó thể hiện cảm xúc", "Có thể quá liều lĩnh", "Thiếu cam kết dài hạn", "Khó lập kế hoạch", "Tránh trách nhiệm", "Dễ bị chán"]',
    N'["Kỹ sư cơ khí", "Thợ điện", "Phi công", "Kỹ thuật viên", "Thợ sửa chữa", "Vận động viên", "Nhà phân tích", "Kỹ sư phần mềm", "Thợ mộc"]',
    N'["Clint Eastwood", "Tom Cruise", "Bruce Lee", "Michael Jordan", "Bear Grylls"]',
    N'Học cách cam kết và lập kế hoạch dài hạn. Phát triển kỹ năng giao tiếp cảm xúc. Cân bằng giữa hành động và suy nghĩ.',
    N'Học tốt qua thực hành và làm việc với tay. Thích môi trường linh hoạt. Cần thấy ứng dụng thực tế ngay lập tức.',
    NULL, GETDATE(), GETDATE()
);

-- ISFP - The Adventurer
INSERT INTO PersonalityTypes (
    TypeId, CategoryId, TypeCode, TypeName, TypeNickname, Description,
    Strengths, Weaknesses, CareerPaths, FamousPersons,
    Advice, LearningTips, TraitsJson, CreatedAt, UpdatedAt
)
VALUES (
    NEWID(), @MBTICatId, 'ISFP', N'The Adventurer', N'Người Phiêu Lưu',
    N'Người nghệ sĩ, nhạy cảm và linh hoạt. Thích sống trong hiện tại và thể hiện bản thân qua nghệ thuật.',
    N'["Sáng tạo và nghệ thuật", "Nhạy cảm và đồng cảm", "Linh hoạt và cởi mở", "Thực tế và quan sát", "Trung thành và tận tâm", "Yêu thiên nhiên"]',
    N'["Dễ bị tổn thương", "Tránh xung đột", "Khó lập kế hoạch dài hạn", "Quá nhạy cảm với phê bình", "Thiếu tính quyết đoán", "Dễ bị căng thẳng"]',
    N'["Nghệ sĩ", "Nhạc sĩ", "Nhiếp ảnh gia", "Nhà thiết kế", "Đầu bếp", "Nhà tạo mẫu tóc", "Nhà trị liệu", "Y tá", "Thú y"]',
    N'["Michael Jackson", "Britney Spears", "Lana Del Rey", "Kevin Costner", "Jimi Hendrix"]',
    N'Học cách lập kế hoạch và cam kết. Phát triển sự tự tin. Cân bằng giữa cảm xúc và lý trí.',
    N'Học tốt qua trải nghiệm và sáng tạo. Thích môi trường tự do và thẩm mỹ. Cần kết nối cảm xúc với nội dung.',
    NULL, GETDATE(), GETDATE()
);

-- ESTP - The Entrepreneur
INSERT INTO PersonalityTypes (
    TypeId, CategoryId, TypeCode, TypeName, TypeNickname, Description,
    Strengths, Weaknesses, CareerPaths, FamousPersons,
    Advice, LearningTips, TraitsJson, CreatedAt, UpdatedAt
)
VALUES (
    NEWID(), @MBTICatId, 'ESTP', N'The Entrepreneur', N'Người Doanh Nhân',
    N'Người năng động, thực tế và dám chấp nhận rủi ro. Thích hành động và giải quyết vấn đề ngay lập tức.',
    N'["Năng động và hành động", "Thực tế và logic", "Dám chấp nhận rủi ro", "Giao tiếp tốt", "Linh hoạt và thích nghi", "Giải quyết vấn đề nhanh"]',
    N'["Thiếu kiên nhẫn", "Có thể quá liều lĩnh", "Khó tập trung lâu dài", "Tránh cam kết", "Thiếu sự nhạy cảm", "Không thích lý thuyết"]',
    N'["Doanh nhân", "Nhân viên bán hàng", "Vận động viên", "Cảnh sát", "Lính cứu hỏa", "Nhà môi giới", "Marketing", "Quản lý kinh doanh", "Diễn viên"]',
    N'["Donald Trump", "Madonna", "Eddie Murphy", "Bruce Willis", "Ernest Hemingway"]',
    N'Học cách lập kế hoạch dài hạn. Phát triển kỹ năng lắng nghe. Cân bằng giữa hành động và suy nghĩ.',
    N'Học tốt qua hành động và thực hành. Thích môi trường năng động. Cần thử nghiệm và trải nghiệm thực tế.',
    NULL, GETDATE(), GETDATE()
);

-- ESFP - The Entertainer
INSERT INTO PersonalityTypes (
    TypeId, CategoryId, TypeCode, TypeName, TypeNickname, Description,
    Strengths, Weaknesses, CareerPaths, FamousPersons,
    Advice, LearningTips, TraitsJson, CreatedAt, UpdatedAt
)
VALUES (
    NEWID(), @MBTICatId, 'ESFP', N'The Entertainer', N'Người Giải Trí',
    N'Người vui vẻ, tự phát và xã hội. Thích sống trong hiện tại và mang niềm vui đến cho người khác.',
    N'["Vui vẻ và tích cực", "Giao tiếp xuất sắc", "Thực tế và quan sát", "Linh hoạt và tự phát", "Đồng cảm và quan tâm", "Sáng tạo"]',
    N'["Dễ bị phân tâm", "Tránh xung đột", "Khó lập kế hoạch dài hạn", "Quá nhạy cảm với phê bình", "Thiếu tính kỷ luật", "Dễ bị căng thẳng"]',
    N'["Diễn viên", "Ca sĩ", "Nhà tổ chức sự kiện", "Nhân viên bán hàng", "Giáo viên", "Nhà thiết kế", "Hướng dẫn viên du lịch", "Nhà tạo mẫu", "Huấn luyện viên"]',
    N'["Marilyn Monroe", "Elvis Presley", "Jamie Oliver", "Adele", "Will Smith"]',
    N'Học cách lập kế hoạch và quản lý thời gian. Phát triển sự tập trung. Cân bằng giữa vui chơi và trách nhiệm.',
    N'Học tốt qua tương tác và trải nghiệm. Thích môi trường vui vẻ và năng động. Cần hoạt động và giải trí.',
    NULL, GETDATE(), GETDATE()
);

PRINT '✅ Successfully inserted 16 MBTI Personality Types';
PRINT '';
PRINT 'ANALYSTS (NT): INTJ, INTP, ENTJ, ENTP';
PRINT 'DIPLOMATS (NF): INFJ, INFP, ENFJ, ENFP';
PRINT 'SENTINELS (SJ): ISTJ, ISFJ, ESTJ, ESFJ';
PRINT 'EXPLORERS (SP): ISTP, ISFP, ESTP, ESFP';

GO
