using System;

namespace Interview.Models
{
    public class ChatMessage
    {
        public string Role { get; set; }   // ai | candidate | system
        public string Type { get; set; }   // text | code
        public string Content { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
