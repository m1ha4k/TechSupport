namespace TechSupport.Server.Models.GigaChat
{
    public class ModelsResponse
    {
        public List<Model> data { get; set; } = new();

        public class Model
        {
            public string id { get; set; } = "";

            public string owned_by { get; set; } = "";
        }
    }
}