using System.Text.Json.Serialization;

namespace CodePulse.API.Models.DTO
{
    public class CategoryDTO
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        [JsonPropertyName("UrlHandle")]
        public string UrlHandle { get; set; }
    }
}
