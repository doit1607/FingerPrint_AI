namespace FinAI.Services
{
    // Dùng để gửi Request đi
    public class GeminiRequest
    {
        public List<GeminiContent>? contents { get; set; }
    }

    public class GeminiContent
    {
        public string? role { get; set; } // "user" hoặc "model"
        public List<GeminiPart>? parts { get; set; }
    }

    public class GeminiPart
    {
        public string? text { get; set; }
    }

    // Dùng để nhận Response về
    public class GeminiResponse
    {
        public List<GeminiCandidate>? candidates { get; set; }
    }

    public class GeminiCandidate
    {
        public GeminiContent? content { get; set; }
        public string? finishReason { get; set; }
    }
    public class GenerateAIRequest
    {
        public Guid SessionId { get; set; }
    }
}