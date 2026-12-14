namespace TechSupport.Server.Models.GigaChat
{
    public class ResponseMessage
    {
        public List<Choice> choices { get; set; } = new();

        public class Choice
        {
            public Message message { get; set; } = new();

            public int index { get; set; }

            public string finish_reason { get; set; } = "";
        }

        public class Message
        {
            public string content { get; set; } = "";

            public string role { get; set; } = "";
        }
    }
}