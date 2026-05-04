using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using FinAI.Services;
using FinAI.ViewModels;
using Markdig;
using Polly;
using Polly.Retry;

namespace FinAI.WebPortal.Services
{
    public class GeminiService : IAIService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private readonly string _modelId;

        public GeminiService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _apiKey = configuration["Gemini:ApiKey"];
            _modelId = configuration["Gemini:Model"] ?? "gemini-2.5-flash";
        }
        public async Task<string> GenerateAnalysisAsync(TestResultViewModel result)
        {
            // 1. Chuẩn bị URL API
            var url = $"https://generativelanguage.googleapis.com/v1beta/models/{_modelId}:generateContent?key={_apiKey}";

            // 2. Tạo Prompt (câu lệnh nhắc)
            var promptText = BuildPrompt(result);

            // 3. Tạo body request theo chuẩn của Gemini
            var requestBody = new GeminiRequest
            {
                contents = new List<GeminiContent>
                {
                    new GeminiContent
                    {
                        role = "user",
                        parts = new List<GeminiPart>
                        {
                            new GeminiPart { text = promptText }
                        }
                    }
                }
            };

            var jsonContent = new StringContent(
                JsonSerializer.Serialize(requestBody),
                Encoding.UTF8,
                "application/json");

            try
            {
                // 4. Gửi Request
                var response = await _httpClient.PostAsync(url, jsonContent);

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    throw new Exception($"Gemini API Error: {response.StatusCode} - {error}");
                }

                var jsonResponse = await response.Content.ReadAsStringAsync();
                var geminiData = JsonSerializer.Deserialize<GeminiResponse>(jsonResponse);

                var text = geminiData?.candidates?.FirstOrDefault()?.content?.parts?.FirstOrDefault()?.text;

                return text ?? "Không thể tạo phân tích lúc này.";
            }
            catch (Exception ex)
            {
                // Log error here
                return $"Lỗi hệ thống AI: {ex.Message}";
            }
        }

        private string BuildPrompt(TestResultViewModel result)
        {
            var sb = new StringBuilder();
            
            // Header chung
            sb.AppendLine("Bạn là chuyên gia tâm lý học và tư vấn hướng nghiệp với hơn 15 năm kinh nghiệm.");
            sb.AppendLine($"Nhiệm vụ: Phân tích kết quả bài test '{result.TestName}' cho người dùng một cách chuyên nghiệp, chính xác và thân thiện.");
            sb.AppendLine();
            sb.AppendLine("=== THÔNG TIN KẾT QUẢ ===");
            sb.AppendLine($"Loại test: {result.CategoryCode}");
            sb.AppendLine($"Mã kết quả: {result.ResultTypeCode}");
            sb.AppendLine($"Tóm tắt: {result.ResultSummary}");
            sb.AppendLine();
            
            // Điểm chi tiết
            if (result.DimensionScores != null && result.DimensionScores.Any())
            {
                sb.AppendLine("Điểm số chi tiết:");
                foreach (var score in result.DimensionScores.OrderByDescending(x => x.Value))
                {
                    sb.AppendLine($"  • {score.Key}: {score.Value} điểm");
                }
                sb.AppendLine();
            }

            // Tùy biến prompt theo từng loại test
            if (result.CategoryCode?.ToUpper() == "HOLLAND" || result.CategoryCode?.ToUpper() == "CAREER")
            {
                sb.AppendLine("=== YÊU CẦU PHÂN TÍCH (HOLLAND CODE - RIASEC) ===");
                sb.AppendLine();
                sb.AppendLine("**Bối cảnh:** Bài test Holland Code (RIASEC) đánh giá 6 loại tính cách nghề nghiệp:");
                sb.AppendLine("- R (Realistic): Thực tế - thích làm việc với đồ vật, máy móc, công cụ");
                sb.AppendLine("- I (Investigative): Nghiên cứu - thích quan sát, phân tích, giải quyết vấn đề");
                sb.AppendLine("- A (Artistic): Nghệ thuật - thích sáng tạo, thể hiện bản thân");
                sb.AppendLine("- S (Social): Xã hội - thích làm việc với người, giúp đỡ, dạy dỗ");
                sb.AppendLine("- E (Enterprising): Doanh nghiệp - thích lãnh đạo, thuyết phục, quản lý");
                sb.AppendLine("- C (Conventional): Truyền thống - thích làm việc với dữ liệu, tổ chức, hệ thống");
                sb.AppendLine();
                sb.AppendLine("**Hãy viết phân tích theo cấu trúc sau (200-250 từ):**");
                sb.AppendLine();
                sb.AppendLine("1. **Giải thích mã Holland** (2-3 câu):");
                sb.AppendLine($"   - Giải thích ý nghĩa của mã '{result.ResultTypeCode}' (3 chữ cái hàng đầu)");
                sb.AppendLine("   - Chữ cái đầu tiên là xu hướng mạnh nhất, 2 chữ sau là xu hướng phụ");
                sb.AppendLine("   - Nêu đặc điểm tính cách nghề nghiệp nổi bật");
                sb.AppendLine();
                sb.AppendLine("2. **Gợi ý nghề nghiệp cụ thể** (4-5 câu):");
                sb.AppendLine("   - Đưa ra 5-7 nghề nghiệp CỤ THỂ phù hợp tại Việt Nam");
                sb.AppendLine("   - Ưu tiên các ngành nghề đang phát triển và có nhu cầu cao");
                sb.AppendLine("   - Giải thích TẠI SAO những nghề này phù hợp với mã Holland của người dùng");
                sb.AppendLine();
                sb.AppendLine("3. **Lời khuyên phát triển sự nghiệp** (2-3 câu):");
                sb.AppendLine("   - Kỹ năng cần phát triển để thành công trong các nghề nghiệp đã gợi ý");
                sb.AppendLine("   - Lộ trình học tập hoặc chứng chỉ nên theo đuổi");
                sb.AppendLine("   - Môi trường làm việc lý tưởng");
                sb.AppendLine();
                sb.AppendLine("**Lưu ý:**");
                sb.AppendLine("- Sử dụng giọng văn thân thiện, động viên, tích cực");
                sb.AppendLine("- Dùng Markdown để format (**, ###, bullet points)");
                sb.AppendLine("- Tránh nói chung chung, phải CỤ THỂ và THỰC TẾ với thị trường Việt Nam");
                sb.AppendLine("- Không đề cập đến điểm số, chỉ tập trung vào ý nghĩa và hướng dẫn");
            }
            else if (result.CategoryCode?.ToUpper() == "VARK")
            {
                sb.AppendLine("=== YÊU CẦU PHÂN TÍCH (VARK - PHONG CÁCH HỌC TẬP) ===");
                sb.AppendLine();
                sb.AppendLine("**Bối cảnh:** Bài test VARK đánh giá 4 phong cách học tập:");
                sb.AppendLine("- V (Visual): Học qua hình ảnh, sơ đồ, biểu đồ, màu sắc");
                sb.AppendLine("- A (Aural): Học qua nghe, thảo luận, giải thích bằng lời");
                sb.AppendLine("- R (Read/Write): Học qua đọc và viết, ghi chú, tài liệu văn bản");
                sb.AppendLine("- K (Kinesthetic): Học qua thực hành, trải nghiệm, vận động");
                sb.AppendLine();
                sb.AppendLine("**Hãy viết phân tích theo cấu trúc sau (200-250 từ):**");
                sb.AppendLine();
                sb.AppendLine("1. **Nhận xét về phong cách học tập** (2-3 câu):");
                sb.AppendLine($"   - Giải thích phong cách '{result.ResultTypeCode}' là gì");
                sb.AppendLine("   - Đặc điểm nổi bật của người học theo phong cách này");
                sb.AppendLine("   - Điểm mạnh khi học tập");
                sb.AppendLine();
                sb.AppendLine("2. **Phương pháp học tập hiệu quả** (4-5 câu):");
                sb.AppendLine("   - Đưa ra 5-7 PHƯƠNG PHÁP HỌC CỤ THỂ phù hợp với phong cách này");
                sb.AppendLine("   - Mỗi phương pháp phải có ví dụ thực tế (VD: 'Vẽ sơ đồ tư duy khi học lịch sử')");
                sb.AppendLine("   - Giải thích TẠI SAO phương pháp này hiệu quả");
                sb.AppendLine();
                sb.AppendLine("3. **Công cụ và ứng dụng hỗ trợ** (2-3 câu):");
                sb.AppendLine("   - Gợi ý 3-5 công cụ/app CỤ THỂ giúp học tập tốt hơn");
                sb.AppendLine("   - Lời khuyên về môi trường học tập lý tưởng");
                sb.AppendLine("   - Mẹo để cải thiện khả năng ghi nhớ");
                sb.AppendLine();
                sb.AppendLine("**Lưu ý:**");
                sb.AppendLine("- Sử dụng giọng văn thân thiện, dễ hiểu, khích lệ");
                sb.AppendLine("- Dùng Markdown để format (**, ###, bullet points)");
                sb.AppendLine("- Phải CỤ THỂ, THỰC TẾ, dễ áp dụng ngay");
                sb.AppendLine("- Tập trung vào HÀNH ĐỘNG người dùng có thể làm ngay");
            }
            else if (result.CategoryCode?.ToUpper() == "MBTI" || result.CategoryCode?.ToUpper() == "PERSONALITY")
            {
                sb.AppendLine("=== YÊU CẦU PHÂN TÍCH (MBTI - TÍNH CÁCH) ===");
                sb.AppendLine();
                sb.AppendLine("**Bối cảnh:** Bài test MBTI đánh giá tính cách qua 4 cặp đối lập:");
                sb.AppendLine("- E (Extrovert) vs I (Introvert): Hướng ngoại vs Hướng nội");
                sb.AppendLine("- S (Sensing) vs N (Intuition): Giác quan vs Trực giác");
                sb.AppendLine("- T (Thinking) vs F (Feeling): Lý trí vs Cảm xúc");
                sb.AppendLine("- J (Judging) vs P (Perceiving): Nguyên tắc vs Linh hoạt");
                sb.AppendLine();
                sb.AppendLine("**Hãy viết phân tích theo cấu trúc sau (200-250 từ):**");
                sb.AppendLine();
                sb.AppendLine("1. **Tổng quan về tính cách** (2-3 câu):");
                sb.AppendLine($"   - Giải thích tính cách '{result.ResultTypeCode}' là gì");
                sb.AppendLine("   - Đặc điểm tính cách nổi bật nhất");
                sb.AppendLine("   - Cách người này thường tương tác với thế giới");
                sb.AppendLine();
                sb.AppendLine("2. **Điểm mạnh và điểm cần phát triển** (4-5 câu):");
                sb.AppendLine("   - Nêu 3-4 ĐIỂM MẠNH cụ thể với ví dụ thực tế");
                sb.AppendLine("   - Nêu 2-3 ĐIỂM CẦN KHẮC PHỤC một cách tế nhị");
                sb.AppendLine("   - Giải thích cách những đặc điểm này ảnh hưởng đến cuộc sống");
                sb.AppendLine();
                sb.AppendLine("3. **Lời khuyên phát triển bản thân** (2-3 câu):");
                sb.AppendLine("   - Gợi ý 3-4 HÀNH ĐỘNG CỤ THỂ để phát triển điểm mạnh");
                sb.AppendLine("   - Cách cải thiện điểm yếu một cách thực tế");
                sb.AppendLine("   - Nghề nghiệp hoặc vai trò phù hợp (nếu có thể)");
                sb.AppendLine();
                sb.AppendLine("**Lưu ý:**");
                sb.AppendLine("- Sử dụng giọng văn thân thiện, tích cực, không phán xét");
                sb.AppendLine("- Dùng Markdown để format (**, ###, bullet points)");
                sb.AppendLine("- Cân bằng giữa khen ngợi và góp ý xây dựng");
                sb.AppendLine("- Tránh định kiến, mỗi tính cách đều có giá trị riêng");
            }
            else
            {
                // Fallback cho các test khác
                sb.AppendLine("=== YÊU CẦU PHÂN TÍCH ===");
                sb.AppendLine("Hãy phân tích kết quả này một cách chuyên nghiệp, thân thiện và hữu ích.");
                sb.AppendLine("Sử dụng Markdown để format, độ dài khoảng 200 từ.");
            }

            return sb.ToString();
        }
    }
}