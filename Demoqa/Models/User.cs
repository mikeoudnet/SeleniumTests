using System.Text.Json.Serialization;

namespace SeleniumTests.Demoqa.Models
{
    public record User
    {
        [JsonPropertyName("firstName")]
        public string FirstName { get; set; }
        [JsonPropertyName("lastName")]
        public string LastName { get; set; }
        [JsonPropertyName("age")]
        public int Age { get; set; }
        [JsonPropertyName("email")]
        public string Email { get; set; }
        [JsonPropertyName("salary")]
        public int Salary { get; set; }
        [JsonPropertyName("department")]
        public string Department { get; set; }
    }
}
