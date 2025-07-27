// In Models/QuizModels.cs
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Education_Platform.AI_Models
{
    // --- Classes to match the JSON structure from the AI ---
    public class McqQuestion
    {
        [JsonPropertyName("question")]
        public string Question { get; set; }

        [JsonPropertyName("options")]
        public List<string> Options { get; set; }

        [JsonPropertyName("correct_answer")]
        public string CorrectAnswer { get; set; }

        // This will hold the user's submitted answer
        public string UserAnswer { get; set; }
    }

    public class TrueFalseQuestion
    {
        [JsonPropertyName("question")]
        public string Question { get; set; }

        [JsonPropertyName("correct_answer")]
        public bool CorrectAnswer { get; set; }

        // A nullable bool is perfect for True/False/Unanswered
        public bool? UserAnswer { get; set; }
    }

    // The root object for deserializing the AI's JSON response
    public class QuizData
    {
        [JsonPropertyName("mcq_questions")]
        public List<McqQuestion> McqQuestions { get; set; } = [];

        [JsonPropertyName("true_false_questions")]
        public List<TrueFalseQuestion> TrueFalseQuestions { get; set; } = [];
    }

    // --- The ViewModel for our Razor Page ---
    public class QuizViewModel
    {
        public string SourceId { get; set; }
        public List<McqQuestion> McqQuestions { get; set; }
        public List<TrueFalseQuestion> TrueFalseQuestions { get; set; }

        // Properties to show results
        public bool IsSubmitted { get; set; } = false;
        public int Score { get; set; }
        public int TotalQuestions => (McqQuestions?.Count ?? 0) + (TrueFalseQuestions?.Count ?? 0);
    }
}