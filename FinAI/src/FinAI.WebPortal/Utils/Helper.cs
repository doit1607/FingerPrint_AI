using System.Text.Json;

namespace FinAI.WebPortal.Utils
{
    public class Helper
    {
        public static string ConvertFeaturesToJson(List<string> features)
        {
            if (features == null || !features.Any())
                return "[]";

            return JsonSerializer.Serialize(features);
        }

        public static List<string> ParseFeaturesFromJson(string? json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return new List<string>();

            try
            {
                return JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>();
            }
            catch
            {
                return new List<string>();
            }
        }

        public static string GenerateSlug(string text)
        {
            text = text.ToLower().Trim();

            // Remove Vietnamese accents
            text = System.Text.RegularExpressions.Regex.Replace(text, "[áàảãạăắằẳẵặâấầẩẫậ]", "a");
            text = System.Text.RegularExpressions.Regex.Replace(text, "[éèẻẽẹêếềểễệ]", "e");
            text = System.Text.RegularExpressions.Regex.Replace(text, "[íìỉĩị]", "i");
            text = System.Text.RegularExpressions.Regex.Replace(text, "[óòỏõọôốồổỗộơớờởỡợ]", "o");
            text = System.Text.RegularExpressions.Regex.Replace(text, "[úùủũụưứừửữự]", "u");
            text = System.Text.RegularExpressions.Regex.Replace(text, "[ýỳỷỹỵ]", "y");
            text = System.Text.RegularExpressions.Regex.Replace(text, "đ", "d");

            text = System.Text.RegularExpressions.Regex.Replace(text, @"\s+", "-");
            text = System.Text.RegularExpressions.Regex.Replace(text, @"[^a-z0-9\-]", "");
            text = System.Text.RegularExpressions.Regex.Replace(text, @"-+", "-");

            return text.Trim('-');
        }

        public static string FormatPrice(decimal price, string? currency)
        {
            var currencyUpper = (currency ?? "VND").ToUpper();

            return currencyUpper switch
            {
                "VND" or "VNĐ" => $"{price:N0}".Replace(",", ".") + " VNĐ",
                "USD" or "$" => $"${price:N2}",
                "EUR" or "€" => $"€{price:N2}",
                _ => $"{price:N2} {currency}"
            };
        }

        public static string ConvertJsonArrayToText(string? json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return string.Empty;

            try
            {
                var array = JsonSerializer.Deserialize<List<string>>(json);
                return array != null ? string.Join(Environment.NewLine, array) : string.Empty;
            }
            catch
            {
                return json;
            }
        }
    }
}
