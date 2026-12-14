namespace TechSupport.Server.Models.GigaChat
{
    public class ResponseToken
    {
        public string access_token { get; set; } = "";

        public long expires_at { get; set; }
    }
}