// MBTI Test Questions Data - 60 câu hỏi đầy đủ
const mbtiQuestions = [
    // E vs I questions (15 câu)
    { text: "Bạn thích tham gia các buổi gặp mặt xã giao?", dimension: "EI", answers: ["Rất đồng ý", "Đồng ý", "Không đồng ý", "Rất không đồng ý"] },
    { text: "Bạn cảm thấy năng lượng sau khi giao lưu với nhiều người?", dimension: "EI", answers: ["Rất đồng ý", "Đồng ý", "Không đồng ý", "Rất không đồng ý"] },
    { text: "Bạn thích làm việc một mình hơn là làm việc nhóm?", dimension: "IE", answers: ["Rất đồng ý", "Đồng ý", "Không đồng ý", "Rất không đồng ý"] },
    { text: "Bạn dễ dàng chia sẻ suy nghĩ của mình với người lạ?", dimension: "EI", answers: ["Rất đồng ý", "Đồng ý", "Không đồng ý", "Rất không đồng ý"] },
    { text: "Bạn thích suy ngẫm một mình trước khi hành động?", dimension: "IE", answers: ["Rất đồng ý", "Đồng ý", "Không đồng ý", "Rất không đồng ý"] },
    { text: "Bạn cảm thấy thoải mái khi là trung tâm của sự chú ý?", dimension: "EI", answers: ["Rất đồng ý", "Đồng ý", "Không đồng ý", "Rất không đồng ý"] },
    { text: "Bạn cần thời gian riêng để nạp lại năng lượng?", dimension: "IE", answers: ["Rất đồng ý", "Đồng ý", "Không đồng ý", "Rất không đồng ý"] },
    { text: "Bạn thích gặp gỡ nhiều người mới?", dimension: "EI", answers: ["Rất đồng ý", "Đồng ý", "Không đồng ý", "Rất không đồng ý"] },
    { text: "Bạn thích hoạt động trong môi trường yên tĩnh?", dimension: "IE", answers: ["Rất đồng ý", "Đồng ý", "Không đồng ý", "Rất không đồng ý"] },
    { text: "Bạn dễ dàng bắt chuyện với người lạ?", dimension: "EI", answers: ["Rất đồng ý", "Đồng ý", "Không đồng ý", "Rất không đồng ý"] },
    { text: "Bạn thích có nhiều bạn bè hơn là vài bạn thân?", dimension: "EI", answers: ["Rất đồng ý", "Đồng ý", "Không đồng ý", "Rất không đồng ý"] },
    { text: "Bạn cảm thấy mệt mỏi sau các buổi gặp mặt đông người?", dimension: "IE", answers: ["Rất đồng ý", "Đồng ý", "Không đồng ý", "Rất không đồng ý"] },
    { text: "Bạn thích chia sẻ ý tưởng ngay khi nghĩ ra?", dimension: "EI", answers: ["Rất đồng ý", "Đồng ý", "Không đồng ý", "Rất không đồng ý"] },
    { text: "Bạn thích dành thời gian suy nghĩ một mình?", dimension: "IE", answers: ["Rất đồng ý", "Đồng ý", "Không đồng ý", "Rất không đồng ý"] },
    { text: "Bạn thích làm việc trong nhóm năng động?", dimension: "EI", answers: ["Rất đồng ý", "Đồng ý", "Không đồng ý", "Rất không đồng ý"] },

    // S vs N questions (15 câu)
    { text: "Bạn chú trọng vào các chi tiết cụ thể hơn là bức tranh tổng thể?", dimension: "SN", answers: ["Rất đồng ý", "Đồng ý", "Không đồng ý", "Rất không đồng ý"] },
    { text: "Bạn thích làm việc với các ý tưởng trừu tượng?", dimension: "NS", answers: ["Rất đồng ý", "Đồng ý", "Không đồng ý", "Rất không đồng ý"] },
    { text: "Bạn tin vào kinh nghiệm thực tế hơn là lý thuyết?", dimension: "SN", answers: ["Rất đồng ý", "Đồng ý", "Không đồng ý", "Rất không đồng ý"] },
    { text: "Bạn thích suy nghĩ về tương lai hơn là hiện tại?", dimension: "NS", answers: ["Rất đồng ý", "Đồng ý", "Không đồng ý", "Rất không đồng ý"] },
    { text: "Bạn thích làm theo hướng dẫn chi tiết?", dimension: "SN", answers: ["Rất đồng ý", "Đồng ý", "Không đồng ý", "Rất không đồng ý"] },
    { text: "Bạn thích khám phá các khả năng mới?", dimension: "NS", answers: ["Rất đồng ý", "Đồng ý", "Không đồng ý", "Rất không đồng ý"] },
    { text: "Bạn tập trung vào sự thật và dữ liệu?", dimension: "SN", answers: ["Rất đồng ý", "Đồng ý", "Không đồng ý", "Rất không đồng ý"] },
    { text: "Bạn thích tưởng tượng về những điều mới lạ?", dimension: "NS", answers: ["Rất đồng ý", "Đồng ý", "Không đồng ý", "Rất không đồng ý"] },
    { text: "Bạn thích làm việc với dữ liệu cụ thể?", dimension: "SN", answers: ["Rất đồng ý", "Đồng ý", "Không đồng ý", "Rất không đồng ý"] },
    { text: "Bạn thích suy nghĩ về ý nghĩa sâu xa của sự vật?", dimension: "NS", answers: ["Rất đồng ý", "Đồng ý", "Không đồng ý", "Rất không đồng ý"] },
    { text: "Bạn tin vào các phương pháp đã được chứng minh?", dimension: "SN", answers: ["Rất đồng ý", "Đồng ý", "Không đồng ý", "Rất không đồng ý"] },
    { text: "Bạn thích đổi mới và sáng tạo?", dimension: "NS", answers: ["Rất đồng ý", "Đồng ý", "Không đồng ý", "Rất không đồng ý"] },
    { text: "Bạn chú ý đến những gì đang xảy ra xung quanh?", dimension: "SN", answers: ["Rất đồng ý", "Đồng ý", "Không đồng ý", "Rất không đồng ý"] },
    { text: "Bạn thích suy nghĩ về các khả năng trong tương lai?", dimension: "NS", answers: ["Rất đồng ý", "Đồng ý", "Không đồng ý", "Rất không đồng ý"] },
    { text: "Bạn thích làm việc với thông tin cụ thể và rõ ràng?", dimension: "SN", answers: ["Rất đồng ý", "Đồng ý", "Không đồng ý", "Rất không đồng ý"] },

    // T vs F questions (15 câu)
    { text: "Bạn đưa ra quyết định dựa trên logic hơn là cảm xúc?", dimension: "TF", answers: ["Rất đồng ý", "Đồng ý", "Không đồng ý", "Rất không đồng ý"] },
    { text: "Bạn quan tâm đến cảm xúc của người khác khi đưa ra quyết định?", dimension: "FT", answers: ["Rất đồng ý", "Đồng ý", "Không đồng ý", "Rất không đồng ý"] },
    { text: "Bạn ưu tiên sự công bằng hơn là lòng trắc ẩn?", dimension: "TF", answers: ["Rất đồng ý", "Đồng ý", "Không đồng ý", "Rất không đồng ý"] },
    { text: "Bạn dễ dàng thấu hiểu cảm xúc người khác?", dimension: "FT", answers: ["Rất đồng ý", "Đồng ý", "Không đồng ý", "Rất không đồng ý"] },
    { text: "Bạn thích phân tích vấn đề một cách khách quan?", dimension: "TF", answers: ["Rất đồng ý", "Đồng ý", "Không đồng ý", "Rất không đồng ý"] },
    { text: "Bạn đánh giá cao sự hòa hợp trong nhóm?", dimension: "FT", answers: ["Rất đồng ý", "Đồng ý", "Não đồng ý", "Rất không đồng ý"] },
    { text: "Bạn thích tranh luận dựa trên lý lẽ?", dimension: "TF", answers: ["Rất đồng ý", "Đồng ý", "Não đồng ý", "Rất không đồng ý"] },
    { text: "Bạn thường cân nhắc cảm giác của người khác trước khi nói?", dimension: "FT", answers: ["Rất đồng ý", "Đồng ý", "Não đồng ý", "Rất không đồng ý"] },
    { text: "Bạn đưa ra phê bình một cách trực tiếp?", dimension: "TF", answers: ["Rất đồng ý", "Đồng ý", "Não đồng ý", "Rất không đồng ý"] },
    { text: "Bạn thích giúp đỡ người khác giải quyết vấn đề cảm xúc?", dimension: "FT", answers: ["Rất đồng ý", "Đồng ý", "Não đồng ý", "Rất không đồng ý"] },
    { text: "Bạn ưu tiên hiệu quả hơn là quan hệ cá nhân?", dimension: "TF", answers: ["Rất đồng ý", "Đồng ý", "Não đồng ý", "Rất không đồng ý"] },
    { text: "Bạn dễ dàng thể hiện sự đồng cảm?", dimension: "FT", answers: ["Rất đồng ý", "Đồng ý", "Não đồng ý", "Rất không đồng ý"] },
    { text: "Bạn thích giải quyết vấn đề bằng phân tích logic?", dimension: "TF", answers: ["Rất đồng ý", "Đồng ý", "Não đồng ý", "Rất không đồng ý"] },
    { text: "Bạn thường đặt mình vào vị trí của người khác?", dimension: "FT", answers: ["Rất đồng ý", "Đồng ý", "Não đồng ý", "Rất không đồng ý"] },
    { text: "Bạn đánh giá cao sự chính xác và rõ ràng?", dimension: "TF", answers: ["Rất đồng ý", "Đồng ý", "Não đồng ý", "Rất không đồng ý"] },

    // J vs P questions (15 câu)
    { text: "Bạn thích lập kế hoạch trước cho mọi việc?", dimension: "JP", answers: ["Rất đồng ý", "Đồng ý", "Không đồng ý", "Rất không đồng ý"] },
    { text: "Bạn thích tùy cơ ứng biến hơn là làm theo kế hoạch?", dimension: "PJ", answers: ["Rất đồng ý", "Đồng ý", "Không đồng ý", "Rất không đồng ý"] },
    { text: "Bạn thích hoàn thành công việc trước hạn?", dimension: "JP", answers: ["Rất đồng ý", "Đồng ý", "Không đồng ý", "Rất không đồng ý"] },
    { text: "Bạn cảm thấy thoải mái khi để công việc đến phút cuối?", dimension: "PJ", answers: ["Rất đồng ý", "Đồng ý", "Không đồng ý", "Rất không đồng ý"] },
    { text: "Bạn thích có danh sách việc cần làm rõ ràng?", dimension: "JP", answers: ["Rất đồng ý", "Đồng ý", "Không đồng ý", "Rất không đồng ý"] },
    { text: "Bạn thích giữ cho các lựa chọn mở?", dimension: "PJ", answers: ["Rất đồng ý", "Đồng ý", "Không đồng ý", "Rất không đồng ý"] },
    { text: "Bạn thích làm việc theo lịch trình cố định?", dimension: "JP", answers: ["Rất đồng ý", "Đồng ý", "Không đồng ý", "Rất không đồng ý"] },
    { text: "Bạn thích linh hoạt trong công việc?", dimension: "PJ", answers: ["Rất đồng ý", "Đồng ý", "Không đồng ý", "Rất không đồng ý"] },
    { text: "Bạn cảm thấy thoải mái khi có kế hoạch rõ ràng?", dimension: "JP", answers: ["Rất đồng ý", "Đồng ý", "Không đồng ý", "Rất không đồng ý"] },
    { text: "Bạn thích khám phá các cơ hội mới khi chúng xuất hiện?", dimension: "PJ", answers: ["Rất đồng ý", "Đồng ý", "Không đồng ý", "Rất không đồng ý"] },
    { text: "Bạn thích sắp xếp và tổ chức mọi thứ?", dimension: "JP", answers: ["Rất đồng ý", "Đồng ý", "Không đồng ý", "Rất không đồng ý"] },
    { text: "Bạn thích để mọi thứ tự nhiên diễn ra?", dimension: "PJ", answers: ["Rất đồng ý", "Đồng ý", "Không đồng ý", "Rất không đồng ý"] },
    { text: "Bạn thích đưa ra quyết định nhanh chóng?", dimension: "JP", answers: ["Rất đồng ý", "Đồng ý", "Không đồng ý", "Rất không đồng ý"] },
    { text: "Bạn thích cân nhắc nhiều lựa chọn trước khi quyết định?", dimension: "PJ", answers: ["Rất đồng ý", "Đồng ý", "Không đồng ý", "Rất không đồng ý"] },
    { text: "Bạn cảm thấy thoải mái với cấu trúc và trật tự?", dimension: "JP", answers: ["Rất đồng ý", "Đồng ý", "Không đồng ý", "Rất không đồng ý"] }
];

// MBTI Types Data - 16 loại tính cách
const mbtiTypes = {
    INTJ: {
        name: "INTJ - The Architect",
        description: "Bạn là người có tư duy chiến lược, sáng tạo và độc lập",
        strengths: ["Tư duy phân tích sắc bén", "Tầm nhìn chiến lược dài hạn", "Độc lập và tự tin", "Luôn học hỏi và cải thiện"],
        weaknesses: ["Có thể quá lý trí", "Khó thể hiện cảm xúc", "Thiếu kiên nhẫn với người khác", "Có xu hướng hoàn hảo"],
        careers: ["Kỹ sư phần mềm", "Nhà khoa học", "Chiến lược gia doanh nghiệp", "Nhà nghiên cứu"],
        workStyle: ["Làm việc độc lập", "Tập trung vào kết quả", "Ưu tiên hiệu quả", "Tư duy dài hạn"]
    },
    INTP: {
        name: "INTP - The Logician",
        description: "Bạn là người suy nghĩ logic, sáng tạo và đầy trí tưởng tượng",
        strengths: ["Tư duy logic xuất sắc", "Sáng tạo và đổi mới", "Tò mò và ham học hỏi", "Khách quan trong phân tích"],
        weaknesses: ["Khó áp dụng lý thuyết vào thực tế", "Thiếu tổ chức", "Hay trì hoãn", "Khó hiểu cảm xúc người khác"],
        careers: ["Nhà nghiên cứu", "Lập trình viên", "Nhà phân tích dữ liệu", "Giáo sư đại học"],
        workStyle: ["Tư duy độc lập", "Linh hoạt trong công việc", "Tập trung vào ý tưởng", "Thích giải quyết vấn đề phức tạp"]
    },
    ENTJ: {
        name: "ENTJ - The Commander",
        description: "Bạn là nhà lãnh đạo tự nhiên, quyết đoán và có tầm nhìn",
        strengths: ["Kỹ năng lãnh đạo xuất sắc", "Quyết đoán và tự tin", "Tư duy chiến lược", "Giao tiếp hiệu quả"],
        weaknesses: ["Có thể quá áp đặt", "Thiếu kiên nhẫn", "Quá tập trung vào công việc", "Khó thể hiện cảm xúc"],
        careers: ["CEO/Giám đốc", "Nhà tư vấn quản lý", "Luật sư", "Doanh nhân"],
        workStyle: ["Lãnh đạo nhóm", "Định hướng mục tiêu", "Ra quyết định nhanh", "Tập trung vào hiệu quả"]
    },
    ENTP: {
        name: "ENTP - The Debater",
        description: "Bạn là người thông minh, năng động và thích thách thức",
        strengths: ["Tư duy nhanh nhạy", "Sáng tạo và đổi mới", "Giao tiếp xuất sắc", "Linh hoạt và thích nghi"],
        weaknesses: ["Hay tranh luận", "Thiếu tập trung", "Khó duy trì dự án dài hạn", "Có thể bất chấp quy tắc"],
        careers: ["Nhà sáng lập startup", "Marketing Manager", "Nhà tư vấn", "Nhà báo"],
        workStyle: ["Thích thử thách mới", "Làm việc linh hoạt", "Tập trung vào ý tưởng lớn", "Thích tranh luận và thảo luận"]
    },
    INFJ: {
        name: "INFJ - The Advocate",
        description: "Bạn là người lý tưởng, nhạy cảm và có tầm nhìn xa",
        strengths: ["Đồng cảm sâu sắc", "Tầm nhìn và lý tưởng cao", "Sáng tạo", "Cam kết với giá trị"],
        weaknesses: ["Quá nhạy cảm", "Hay tự trách", "Khó từ chối", "Dễ kiệt sức"],
        careers: ["Nhà tâm lý học", "Tư vấn viên", "Nhà văn", "Giáo viên"],
        workStyle: ["Làm việc độc lập", "Tập trung vào ý nghĩa", "Giúp đỡ người khác", "Sáng tạo giải pháp"]
    },
    INFP: {
        name: "INFP - The Mediator",
        description: "Bạn là người lý tưởng, sáng tạo và trung thành với giá trị",
        strengths: ["Sáng tạo và giàu trí tưởng tượng", "Đồng cảm cao", "Linh hoạt", "Trung thành với giá trị"],
        weaknesses: ["Quá lý tưởng hóa", "Khó đối mặt với thực tế", "Hay tự trách", "Tránh xung đột"],
        careers: ["Nhà văn", "Nghệ sĩ", "Nhà tâm lý trị liệu", "Giáo viên"],
        workStyle: ["Làm việc độc lập", "Tập trung vào giá trị", "Sáng tạo", "Linh hoạt"]
    },
    ENFJ: {
        name: "ENFJ - The Protagonist",
        description: "Bạn là nhà lãnh đạo truyền cảm hứng và quan tâm đến người khác",
        strengths: ["Giao tiếp xuất sắc", "Truyền cảm hứng", "Đồng cảm cao", "Tổ chức tốt"],
        weaknesses: ["Quá quan tâm người khác", "Khó nói không", "Quá lý tưởng", "Nhạy cảm với phê bình"],
        careers: ["Giáo viên", "HR Manager", "Nhà tư vấn", "Huấn luyện viên"],
        workStyle: ["Lãnh đạo nhóm", "Tập trung vào con người", "Truyền cảm hứng", "Xây dựng quan hệ"]
    },
    ENFP: {
        name: "ENFP - The Campaigner",
        description: "Bạn là người nhiệt tình, sáng tạo và tự do",
        strengths: ["Nhiệt tình và tích cực", "Sáng tạo", "Giao tiếp tốt", "Linh hoạt"],
        weaknesses: ["Thiếu tập trung", "Khó quản lý thời gian", "Quá lạc quan", "Tránh xung đột"],
        careers: ["Marketing", "PR Specialist", "Nhà tư vấn", "Nghệ sĩ"],
        workStyle: ["Làm việc nhóm", "Sáng tạo ý tưởng", "Linh hoạt", "Thích môi trường năng động"]
    },
    ISTJ: {
        name: "ISTJ - The Logistician",
        description: "Bạn là người thực tế, có trách nhiệm và đáng tin cậy",
        strengths: ["Đáng tin cậy", "Có trách nhiệm", "Tổ chức tốt", "Chú ý chi tiết"],
        weaknesses: ["Cứng nhắc", "Khó thích nghi", "Thiếu linh hoạt", "Khó thể hiện cảm xúc"],
        careers: ["Kế toán", "Quản lý dự án", "Kỹ sư", "Công chức"],
        workStyle: ["Làm việc có hệ thống", "Tuân thủ quy trình", "Tập trung vào chi tiết", "Đáng tin cậy"]
    },
    ISFJ: {
        name: "ISFJ - The Defender",
        description: "Bạn là người tận tâm, chu đáo và bảo vệ người khác",
        strengths: ["Chu đáo và quan tâm", "Đáng tin cậy", "Làm việc chăm chỉ", "Trung thành"],
        weaknesses: ["Khó từ chối", "Quá khiêm tốn", "Tránh thay đổi", "Dễ bị lợi dụng"],
        careers: ["Y tá", "Giáo viên", "HR Specialist", "Thư ký"],
        workStyle: ["Hỗ trợ người khác", "Làm việc cẩn thận", "Tuân thủ quy trình", "Tận tâm"]
    },
    ESTJ: {
        name: "ESTJ - The Executive",
        description: "Bạn là người quản lý xuất sắc, thực tế và có tổ chức",
        strengths: ["Tổ chức tốt", "Quyết đoán", "Có trách nhiệm", "Thực tế"],
        weaknesses: ["Cứng nhắc", "Khó chấp nhận ý kiến khác", "Quá tập trung vào quy tắc", "Thiếu linh hoạt"],
        careers: ["Quản lý", "Giám đốc điều hành", "Quân đội", "Luật sư"],
        workStyle: ["Quản lý và tổ chức", "Ra quyết định nhanh", "Tuân thủ quy trình", "Hiệu quả"]
    },
    ESFJ: {
        name: "ESFJ - The Consul",
        description: "Bạn là người quan tâm, hòa đồng và hỗ trợ người khác",
        strengths: ["Quan tâm người khác", "Giao tiếp tốt", "Tổ chức", "Trung thành"],
        weaknesses: ["Quá quan tâm người khác", "Nhạy cảm với phê bình", "Khó nói không", "Cần được công nhận"],
        careers: ["Giáo viên", "Y tá", "Event Manager", "Sales"],
        workStyle: ["Làm việc nhóm", "Hỗ trợ người khác", "Tạo môi trường hòa đồng", "Tổ chức sự kiện"]
    },
    ISTP: {
        name: "ISTP - The Virtuoso",
        description: "Bạn là người thực tế, linh hoạt và thích khám phá",
        strengths: ["Thực tế", "Linh hoạt", "Giải quyết vấn đề tốt", "Bình tĩnh"],
        weaknesses: ["Khó cam kết dài hạn", "Thiếu kế hoạch", "Khó thể hiện cảm xúc", "Thích rủi ro"],
        careers: ["Kỹ sư cơ khí", "Kỹ thuật viên", "Phi công", "Vận động viên"],
        workStyle: ["Thực hành", "Linh hoạt", "Giải quyết vấn đề", "Làm việc độc lập"]
    },
    ISFP: {
        name: "ISFP - The Adventurer",
        description: "Bạn là người nghệ sĩ, nhạy cảm và linh hoạt",
        strengths: ["Sáng tạo", "Nhạy cảm", "Linh hoạt", "Thực tế"],
        weaknesses: ["Tránh xung đột", "Khó lập kế hoạch", "Quá nhạy cảm", "Thiếu quyết đoán"],
        careers: ["Nghệ sĩ", "Nhà thiết kế", "Nhà nhiếp ảnh", "Chef"],
        workStyle: ["Sáng tạo", "Linh hoạt", "Làm việc độc lập", "Tập trung vào hiện tại"]
    },
    ESTP: {
        name: "ESTP - The Entrepreneur",
        description: "Bạn là người năng động, thực tế và thích hành động",
        strengths: ["Năng động", "Thực tế", "Quyết đoán", "Giao tiếp tốt"],
        weaknesses: ["Thiếu kiên nhẫn", "Thích rủi ro", "Khó tập trung dài hạn", "Bất chấp quy tắc"],
        careers: ["Doanh nhân", "Sales Manager", "Nhà đầu tư", "Cảnh sát"],
        workStyle: ["Hành động nhanh", "Thực tế", "Linh hoạt", "Thích thách thức"]
    },
    ESFP: {
        name: "ESFP - The Entertainer",
        description: "Bạn là người vui vẻ, năng động và thích giao lưu",
        strengths: ["Vui vẻ và tích cực", "Giao tiếp xuất sắc", "Linh hoạt", "Thực tế"],
        weaknesses: ["Thiếu tập trung", "Tránh xung đột", "Khó lập kế hoạch", "Dễ bị phân tâm"],
        careers: ["Event Planner", "Diễn viên", "Sales", "Du lịch"],
        workStyle: ["Làm việc nhóm", "Năng động", "Tương tác nhiều", "Linh hoạt"]
    }
};

// Test State
let currentQuestion = 0;
let answers = {};
let scores = { E: 0, I: 0, S: 0, N: 0, T: 0, F: 0, J: 0, P: 0 };
let startTime = null;
let timerInterval = null;

// Initialize Test
function initTest() {
    currentQuestion = 0;
    answers = {};
    scores = { E: 0, I: 0, S: 0, N: 0, T: 0, F: 0, J: 0, P: 0 };

    // Hide result section
    document.getElementById('resultSection').style.display = 'none';
    document.getElementById('test').scrollIntoView({ behavior: 'smooth' });

    // Initialize questions grid
    initQuestionsGrid();

    // Load first question
    loadQuestion();

    // Start timer
    startTimer();

    // Update stats
    updateStats();
}

// Initialize Questions Grid in Sidebar
function initQuestionsGrid() {
    const grid = document.getElementById('questionsGrid');
    grid.innerHTML = '';

    for (let i = 0; i < mbtiQuestions.length; i++) {
        const dot = document.createElement('div');
        dot.className = 'question-dot';
        dot.textContent = i + 1;
        dot.onclick = () => goToQuestion(i);
        grid.appendChild(dot);
    }

    updateQuestionsGrid();
}

// Update Questions Grid
function updateQuestionsGrid() {
    const dots = document.querySelectorAll('.question-dot');

    dots.forEach((dot, index) => {
        dot.classList.remove('current', 'answered');

        if (index === currentQuestion) {
            dot.classList.add('current');
        } else if (answers[index] !== undefined) {
            dot.classList.add('answered');
        }
    });
}

// Go to specific question
function goToQuestion(index) {
    currentQuestion = index;
    loadQuestion();
    updateQuestionsGrid();
    updateStats();
}

// Load Question
function loadQuestion() {
    const question = mbtiQuestions[currentQuestion];
    document.getElementById('questionNumber').textContent = `Câu hỏi ${currentQuestion + 1}`;
    document.getElementById('questionText').textContent = question.text;

    const answersContainer = document.getElementById('answersContainer');
    answersContainer.innerHTML = '';

    question.answers.forEach((answer, index) => {
        const answerDiv = document.createElement('div');
        answerDiv.className = 'answer-option';
        if (answers[currentQuestion] === index) {
            answerDiv.classList.add('selected');
        }

        answerDiv.innerHTML = `
            <div class="answer-radio"></div>
            <span>${answer}</span>
        `;

        answerDiv.onclick = () => selectAnswer(index);
        answersContainer.appendChild(answerDiv);
    });

    // Update progress
    const progress = ((currentQuestion + 1) / mbtiQuestions.length) * 100;
    document.getElementById('progressFill').style.width = `${progress}%`;
    document.getElementById('progressText').textContent = `Câu ${currentQuestion + 1} / ${mbtiQuestions.length}`;

    // Update buttons
    document.getElementById('btnPrev').disabled = currentQuestion === 0;
    
    // ✅ NÚT "CÂU TIẾP" LUÔN ENABLED - Ở câu 60 sẽ quay về câu 1
    document.getElementById('btnNext').disabled = false;
    
    // ✅ NÚT "XEM KẾT QUẢ" LUÔN HIỂN THỊ - Không ẩn nữa
    // Bỏ phần if-else ẩn/hiện nút submit
}

// Navigation - ✅ Ở CÂU CUỐI THÌ QUAY VỀ CÂU 1
function nextQuestion() {
    if (currentQuestion < mbtiQuestions.length - 1) {
        // Chuyển sang câu tiếp theo
        currentQuestion++;
    } else {
        // ✅ Đã ở câu cuối -> QUAY VỀ CÂU 1
        currentQuestion = 0;
    }
    
    loadQuestion();
    updateQuestionsGrid();
    updateStats();
}

function previousQuestion() {
    if (currentQuestion > 0) {
        currentQuestion--;
        loadQuestion();
        updateQuestionsGrid();
        updateStats();
    }
}

// Update Stats
function updateStats() {
    const answeredCount = Object.keys(answers).length;
    const remainingCount = mbtiQuestions.length - answeredCount;

    document.getElementById('answeredCount').textContent = answeredCount;
    document.getElementById('remainingCount').textContent = remainingCount;
}

// Timer Functions
function startTimer() {
    startTime = new Date();

    timerInterval = setInterval(() => {
        const now = new Date();
        const diff = Math.floor((now - startTime) / 1000);
        const minutes = Math.floor(diff / 60);
        const seconds = diff % 60;

        document.getElementById('timerValue').textContent =
            `${String(minutes).padStart(2, '0')}:${String(seconds).padStart(2, '0')}`;
    }, 1000);
}

function stopTimer() {
    if (timerInterval) {
        clearInterval(timerInterval);
    }
}

// Calculate Result
function calculateResult() {
    // Reset scores
    scores = { E: 0, I: 0, S: 0, N: 0, T: 0, F: 0, J: 0, P: 0 };

    // Calculate scores based on answers
    mbtiQuestions.forEach((question, index) => {
        const answer = answers[index];
        if (answer !== undefined) {
            const dimension = question.dimension;
            const score = 3 - answer; // 3, 2, 1, 0

            if (dimension.length === 2) {
                scores[dimension[0]] += score;
                scores[dimension[1]] += (3 - score);
            }
        }
    });

    // Determine MBTI type
    const type =
        (scores.E > scores.I ? 'E' : 'I') +
        (scores.S > scores.N ? 'S' : 'N') +
        (scores.T > scores.F ? 'T' : 'F') +
        (scores.J > scores.P ? 'J' : 'P');

    return type;
}

// Submit Test - CHỈ CẢNH BÁO NHƯNG VẪN CHO SUBMIT
function submitTest() {
    // Check if all questions are answered
    const unanswered = mbtiQuestions.length - Object.keys(answers).length;
    
    if (unanswered > 0) {
        // ✅ CẢNH BÁO NHƯNG VẪN CHO PHÉP TIẾP TỤC
        const confirmSubmit = confirm(
            `⚠️ Bạn còn ${unanswered} câu chưa trả lời.\n\n` +
            `Kết quả có thể không chính xác nếu bạn chưa trả lời đủ câu hỏi.\n\n` +
            `Bạn có chắc muốn xem kết quả ngay?`
        );
        
        if (!confirmSubmit) {
            return; // Người dùng chọn Cancel -> quay lại làm tiếp
        }
    }

    stopTimer();

    const type = calculateResult();
    const result = mbtiTypes[type] || mbtiTypes['INTJ'];

    // Display result
    document.getElementById('resultType').textContent = result.name;
    document.getElementById('resultDescription').textContent = result.description;

    // Fill strengths
    const strengthsList = document.getElementById('strengths');
    strengthsList.innerHTML = '';
    result.strengths.forEach(strength => {
        const li = document.createElement('li');
        li.textContent = strength;
        strengthsList.appendChild(li);
    });

    // Fill weaknesses
    const weaknessesList = document.getElementById('weaknesses');
    weaknessesList.innerHTML = '';
    result.weaknesses.forEach(weakness => {
        const li = document.createElement('li');
        li.textContent = weakness;
        weaknessesList.appendChild(li);
    });

    // Fill careers
    const careersList = document.getElementById('careers');
    careersList.innerHTML = '';
    result.careers.forEach(career => {
        const li = document.createElement('li');
        li.textContent = career;
        careersList.appendChild(li);
    });

    // Fill work style
    const workStyleList = document.getElementById('workStyle');
    workStyleList.innerHTML = '';
    result.workStyle.forEach(style => {
        const li = document.createElement('li');
        li.textContent = style;
        workStyleList.appendChild(li);
    });

    // Show result section
    document.getElementById('resultSection').style.display = 'block';
    document.getElementById('resultSection').scrollIntoView({ behavior: 'smooth' });
}

// Helper Functions
function downloadResult() {
    alert('Tính năng tải xuống kết quả đang được phát triển!');
}

function retakeTest() {
    if (confirm('Bạn có chắc muốn làm lại bài test?')) {
        initTest();
    }
}

function shareResult() {
    alert('Tính năng chia sẻ kết quả đang được phát triển!');
}

// Initialize on page load
document.addEventListener('DOMContentLoaded', () => {
    initTest();
});