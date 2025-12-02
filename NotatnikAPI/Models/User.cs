using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace NotatnikAPI.Models
{
    public class User
    {
        public int Id { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        [JsonIgnore] // Ukrywamy hasło
        public string Password { get; set; }
    }
}