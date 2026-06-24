using System.Text.Json.Serialization;

namespace SeleniumTests.Core.Models.Config
{
    public class Settings
    {   
        [JsonPropertyName("arguments")]
        public List<string> Arguments { get; set; }
        
        [JsonPropertyName("maximize")]
        public bool Maximize { get; set; }
    }
}
