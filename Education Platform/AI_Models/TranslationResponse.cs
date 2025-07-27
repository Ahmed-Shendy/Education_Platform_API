// In Models/TranslationResponse.cs
using System.Text.Json.Serialization;

namespace Education_Platform.AI_Models
{
    // This class holds the final, clean results.
    public class TranslationResponse
    {
        public string? Translation { get; set; }
        public string? DetectedLanguageInfo { get; set; }
        public string? Transliteration { get; set; }
    }

    // --- Internal classes to match the API's JSON structure ---
    // These are used only for deserialization.

    internal class ApiTranslationWrapper
    {
        [JsonPropertyName("data")]
        public ApiTranslationData? Data { get; set; }
    }

    internal class ApiTranslationData
    {
        [JsonPropertyName("translation")]
        public string? Translation { get; set; }

        [JsonPropertyName("transliteration")]
        public string? Transliteration { get; set; }

        [JsonPropertyName("detected_language")]
        public DetectedLanguage? DetectedLanguage { get; set; }
    }

    internal class DetectedLanguage
    {
        [JsonPropertyName("language")]
        public string? Language { get; set; }

        [JsonPropertyName("score")]
        public double Score { get; set; }
    }
}