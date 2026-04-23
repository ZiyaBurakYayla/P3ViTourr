using Microsoft.Extensions.Configuration;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace P3ViTourr.Services.OpenAIServices
{
    public class OpenAIToxicityService : IOpenAIToxicityService
    {
        private readonly IConfiguration _configuration;
        private readonly HttpClient _httpClient;

        public OpenAIToxicityService(IConfiguration configuration, HttpClient httpClient)
        {
            _configuration = configuration;
            _httpClient = httpClient;
        }

        public async Task<bool> IsTextToxicAsync(string text)
        {
            var apiKey = _configuration["OpenAI:ApiKey"];
            if (string.IsNullOrEmpty(apiKey)) return false;

            _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", apiKey);

            var requestBody = new
            {
                model = "gpt-4o-mini", 
                messages = new[]
                {
                    new { role = "system", content = "Sen bir moderasyon asistanısın. Gönderilen metni analiz et. Eğer metin küfür, hakaret, nefret söylemi veya toksik içerik barındırıyorsa SADECE 'true' yaz. Eğer metin temizse SADECE 'false' yaz. Başka hiçbir açıklama yapma." },
                    new { role = "user", content = text }
                },
                temperature = 0.0
            };

            var content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("https://api.openai.com/v1/chat/completions", content);

            if (response.IsSuccessStatusCode)
            {
                var responseString = await response.Content.ReadAsStringAsync();
                using var jsonDocument = JsonDocument.Parse(responseString);
                var aiResponse = jsonDocument.RootElement.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString();

                return aiResponse?.Trim().ToLower() == "true";
            }

            return false;
        }
    }
}