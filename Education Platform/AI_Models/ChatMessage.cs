// In Models/ChatMessage.cs
using System.Text.Json.Serialization;

namespace Education_Platform.AI_Models
{
    public class ChatMessage
    {
        [JsonPropertyName("role")]
        public string Role { get; set; }

        [JsonPropertyName("content")]
        public string Content { get; set; }
    }
}