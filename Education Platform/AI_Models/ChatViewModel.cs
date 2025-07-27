// In Models/ChatViewModel.cs
using System.Collections.Generic;

namespace Education_Platform.AI_Models
{
    public class ChatViewModel
    {
        public string SourceId { get; set; }
        public List<ChatMessage> Messages { get; set; } = [];
        public string NewMessage { get; set; } // This will hold the text from the input box

        
    }
}