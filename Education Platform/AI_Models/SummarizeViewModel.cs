// In Models/SummarizeViewModel.cs
using System.ComponentModel.DataAnnotations;

namespace Education_Platform.AI_Models
{
    public class SummarizeViewModel
    {
        public string SourceId { get; set; }

        [Required]
        [Range(20, 500, ErrorMessage = "Please enter a word count between 20 and 500.")]
        [Display(Name = "Desired Word Count")]
        public int WordCount { get; set; } = 100; // Default value

        public string? Summary { get; set; } // The result from the API
    }
}