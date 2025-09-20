using Newtonsoft.Json;

namespace ELearning.Models
{
    public class Enrollment
    {
        [JsonProperty("id")]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [JsonProperty("userId")]
        public string UserId { get; set; } = string.Empty;

        [JsonProperty("courseId")]
        public string CourseId { get; set; } = string.Empty;

        [JsonProperty("status")]
        public string Status { get; set; } = "Active";

        [JsonProperty("enrolledAt")]
        public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;
    }
}
