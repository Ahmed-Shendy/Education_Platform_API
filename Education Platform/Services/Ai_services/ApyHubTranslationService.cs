using System;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Education_Platform.AI_Models;
using Microsoft.Extensions.Configuration;


namespace Education_Platform.Services.Ai_services
{
    public class ApyHubTranslationService : ITranslationService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public ApyHubTranslationService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _apiKey = configuration["ApyHub:ApiKey"];
        }

        public async Task<TranslationResponse> TranslatePdfAsync(string filePath, string languageCode)
        {
            var requestUrl = "https://api.apyhub.com/translate/file?transliteration=true";

            using var request = new HttpRequestMessage(HttpMethod.Post, requestUrl);
            request.Headers.Add("apy-token", _apiKey);

            using var fileStream = File.OpenRead(filePath);
            using var fileContent = new StreamContent(fileStream);
            using var formData = new MultipartFormDataContent
            {
                { fileContent, "file", Path.GetFileName(filePath) },
                { new StringContent(languageCode), "language" }
            };

            request.Content = formData;

            var response = await _httpClient.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                var jsonString = await response.Content.ReadAsStringAsync();

                // --- THIS IS THE FIX ---
                // We now deserialize directly into ApiTranslationData, not the incorrect ApiTranslationWrapper.
                var apiData = JsonSerializer.Deserialize<ApiTranslationData>(jsonString);

                if (apiData == null)
                {
                    // This is a new fallback check in case the response is totally empty.
                    throw new Exception("API returned a success status but the response body was empty or invalid.");
                }

                // Map the direct API data to our simple result class
                return new TranslationResponse
                {
                    Translation = apiData.Translation,
                    Transliteration = apiData.Transliteration,
                    DetectedLanguageInfo = $"Detected: {apiData.DetectedLanguage?.Language} (Score: {apiData.DetectedLanguage?.Score})"
                };
            }
            else
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException($"API call failed to translate PDF. Status: {response.StatusCode}, Content: {errorContent}");
            }
        }
    }
}