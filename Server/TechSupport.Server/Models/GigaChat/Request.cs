namespace TechSupport.Server.Models.GigaChat
{
    public class Request
    {
        public string model { get; set; } = "";

        public bool stream { get; set; }

        public double repetition_penalty { get; set; }

        public List<Message> messages { get; set; } = new();

        public class Message
        {
            public string role { get; set; } = "";

            public string content { get; set; } = "";
        }
    }
}