using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using HTQL_DU_LICH.Models;

namespace HTQL_DU_LICH.Services
{
    // Gọi OpenRouter để sinh lộ trình du lịch. Key đọc từ appsettings.json (không lộ ra client).
    public class AiPlannerService
    {
        private readonly IHttpClientFactory _httpFactory;
        private readonly IConfiguration _config;

        public AiPlannerService(IHttpClientFactory httpFactory, IConfiguration config)
        {
            _httpFactory = httpFactory;
            _config = config;
        }

        public async Task<AiPlanResult> GeneratePlanAsync(AiPlanRequest req)
        {
            var apiKey = _config["OpenRouter:ApiKey"];
            var model = _config["OpenRouter:Model"] ?? "openai/gpt-oss-20b:free";
            var siteUrl = _config["OpenRouter:SiteUrl"] ?? "http://localhost";
            var appName = _config["OpenRouter:AppName"] ?? "TRIPPLACE";

            if (string.IsNullOrWhiteSpace(apiKey))
                return new AiPlanResult { Success = false, Error = "Chưa cấu hình OpenRouter:ApiKey trong appsettings.json." };

            string systemPrompt =
                "Bạn là chuyên gia tư vấn du lịch Việt Nam. " +
                "Luôn trả về DUY NHẤT một object JSON hợp lệ theo schema, KHÔNG kèm giải thích, KHÔNG markdown, KHÔNG dùng dấu ```. " +
                "Mọi số tiền là số nguyên VND (không dấu phẩy, không đơn vị). Dùng tiếng Việt cho các chuỗi. " +
                "Schema: {\"summary\":string, \"totalEstimatedCost\":number, " +
                "\"days\":[{\"day\":number,\"title\":string,\"stops\":[{\"time\":string,\"place\":string,\"activity\":string,\"estimatedCost\":number,\"durationHours\":number}]}], " +
                "\"hotels\":[{\"name\":string,\"area\":string,\"pricePerNight\":number,\"note\":string}], \"budgetNote\":string}";

            var sb = new StringBuilder();
            sb.AppendLine($"Hãy lập lộ trình du lịch chi tiết cho điểm đến: {req.Destination}.");
            sb.AppendLine($"Số ngày: {req.Days}. Số người: {req.People}.");
            sb.AppendLine($"Tổng ngân sách tối đa: {req.Budget:0} VND cho cả nhóm.");
            if (!string.IsNullOrWhiteSpace(req.Interests))
                sb.AppendLine($"Sở thích/yêu cầu thêm: {req.Interests}.");
            if (req.ExistingPlaces.Count > 0)
                sb.AppendLine($"Ưu tiên đưa các địa điểm người dùng đã chọn vào lộ trình: {string.Join(", ", req.ExistingPlaces)}.");
            sb.AppendLine("Yêu cầu: vạch tuyến đường hợp lý theo từng ngày, ghi giờ bắt đầu (time) và thời lượng (durationHours) cho mỗi điểm, ước tính chi phí (estimatedCost) từng hoạt động.");
            sb.AppendLine("Gợi ý 3-5 khách sạn có giá mỗi đêm (pricePerNight) phù hợp để TỔNG chi phí (gồm khách sạn) KHÔNG vượt ngân sách. Tính tổng vào totalEstimatedCost và nhận xét ở budgetNote.");

            var requestBody = new
            {
                model,
                messages = new[]
                {
                    new { role = "system", content = systemPrompt },
                    new { role = "user", content = sb.ToString() }
                }
            };

            try
            {
                var client = _httpFactory.CreateClient();
                client.Timeout = TimeSpan.FromSeconds(90);

                using var httpReq = new HttpRequestMessage(HttpMethod.Post, "https://openrouter.ai/api/v1/chat/completions");
                httpReq.Headers.TryAddWithoutValidation("Authorization", "Bearer " + apiKey);
                httpReq.Headers.TryAddWithoutValidation("HTTP-Referer", siteUrl);
                httpReq.Headers.TryAddWithoutValidation("X-Title", appName);
                httpReq.Content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");

                var resp = await client.SendAsync(httpReq);
                var respText = await resp.Content.ReadAsStringAsync();

                if (!resp.IsSuccessStatusCode)
                    return new AiPlanResult { Success = false, Error = $"OpenRouter lỗi {(int)resp.StatusCode}: {Truncate(respText, 300)}" };

                string content = ExtractContent(respText);
                if (string.IsNullOrWhiteSpace(content))
                    return new AiPlanResult { Success = false, Error = "AI không trả về nội dung.", RawText = Truncate(respText, 500) };

                content = CleanJson(content);

                var opts = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    NumberHandling = JsonNumberHandling.AllowReadingFromString
                };

                try
                {
                    var result = JsonSerializer.Deserialize<AiPlanResult>(content, opts);
                    if (result == null)
                        return new AiPlanResult { Success = true, RawText = content };
                    result.Success = true;
                    return result;
                }
                catch
                {
                    // Không parse được JSON -> trả nguyên văn để vẫn hiển thị được
                    return new AiPlanResult { Success = true, RawText = content };
                }
            }
            catch (Exception ex)
            {
                return new AiPlanResult { Success = false, Error = "Lỗi gọi AI: " + ex.Message };
            }
        }

        private static string ExtractContent(string respText)
        {
            try
            {
                using var doc = JsonDocument.Parse(respText);
                var choices = doc.RootElement.GetProperty("choices");
                if (choices.GetArrayLength() == 0) return "";
                return choices[0].GetProperty("message").GetProperty("content").GetString() ?? "";
            }
            catch { return ""; }
        }

        private static string CleanJson(string s)
        {
            s = s.Trim();
            if (s.StartsWith("```"))
            {
                int nl = s.IndexOf('\n');
                if (nl >= 0) s = s.Substring(nl + 1);
                if (s.EndsWith("```")) s = s.Substring(0, s.Length - 3);
            }
            int start = s.IndexOf('{');
            int end = s.LastIndexOf('}');
            if (start >= 0 && end > start) s = s.Substring(start, end - start + 1);
            return s.Trim();
        }

        private static string Truncate(string s, int n) => s.Length <= n ? s : s.Substring(0, n) + "...";
    }
}
