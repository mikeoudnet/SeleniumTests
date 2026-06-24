using System.Text.Json.Serialization;

namespace SeleniumTests.Core.Models.Config
{
    public class Urls
    {
        
        [JsonPropertyName("home")]
        public string Home { get; set; }
    }
}
