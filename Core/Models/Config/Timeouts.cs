using System.Text.Json.Serialization;

namespace SeleniumTests.Core.Models.Config
{
    public class Timeouts
    {
        [JsonPropertyName("pageLoad")]
        public int? PageLoad { get; set; }
        [JsonPropertyName("implicit")]
        public int? Implicit { get; set; }
        [JsonPropertyName("explicit")]
        public int? Explicit { get; set; }
    }
}
