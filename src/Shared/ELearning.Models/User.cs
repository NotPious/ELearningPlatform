using System;
using Newtonsoft.Json;

namespace ELearning.Models
{
    public class User
    {
        [JsonProperty("id")]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [JsonProperty("Username")]
        public string Username { get; set; } = string.Empty;

        [JsonProperty("PasswordHash")]
        public string PasswordHash { get; set; } = string.Empty;

        [JsonProperty("Email")]
        public string Email { get; set; } = string.Empty;

        [JsonProperty("CreatedAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
