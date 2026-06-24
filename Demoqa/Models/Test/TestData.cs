using System.Text.Json.Serialization;

namespace SeleniumTests.Demoqa.Models.Test
{
    public class TestData
    {
        [JsonPropertyName("testLineLength")]
        public int TestLineLength { get; set; }
        [JsonPropertyName("users")]
        public List<User> Users { get; set; }
    }
}
