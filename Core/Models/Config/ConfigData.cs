using System.Text.Json.Serialization;

namespace SeleniumTests.Core.Models.Config
{
    public class ConfigData
    {
        [JsonPropertyName("browser")]
        public string Browser { get; set; }

        [JsonPropertyName("settings")]
        public Settings Settings { get; set; }
        
        [JsonPropertyName("timeouts")]
        public Timeouts Timeouts { get; set; }
        
        [JsonPropertyName("urls")]
        public Urls Urls { get; set; }
    }
}
