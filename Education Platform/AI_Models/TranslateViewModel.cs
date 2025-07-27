// In Models/TranslateViewModel.cs
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Education_Platform.AI_Models
{
    public class TranslateViewModel
    {
        // This will hold the path to the uploaded file.
        public string UploadedFilePath { get; set; }

        [Required(ErrorMessage = "Please select a target language.")]
        [Display(Name = "Target Language")]
        public string SelectedLanguageCode { get; set; }

        // This dictionary holds the languages for the dropdown.
        public Dictionary<string, string> Languages { get; set; }

        // --- Result properties ---
        public string? Translation { get; set; }
        public string? DetectedLanguageInfo { get; set; }
        public string? Transliteration { get; set; }

        public TranslateViewModel()
        {
            // Populate the language list, just like in the Flutter code
            Languages = new Dictionary<string, string>
            {
                { "Arabic", "ar" }, { "Chinese (Simplified)", "zh-Hans" },
                { "Chinese (Traditional)", "zh-Hant" }, { "English", "en" },
                { "French", "fr" }, { "German", "de" }, { "Hindi", "hi" },
                { "Italian", "it" }, { "Japanese", "ja" }, { "Korean", "ko" },
                { "Portuguese", "pt" }, { "Russian", "ru" }, { "Spanish", "es" },
                { "Turkish", "tr" }, { "Urdu", "ur" }
            };
        }
    }
}