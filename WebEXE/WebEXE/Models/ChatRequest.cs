namespace WebEXE.Models
{
    public class ChatRequest
    {
        public string Message { get; set; } = string.Empty;
        public string? ImageBase64 { get; set; }
    }
}
