using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace NotatnikAPI.Models
{
    public class Note
    {
        public int Id { get; set; }
        [Required]
        public string Content { get; set; }

        [JsonIgnore] // Użytkownik nie musi widzieć swojego ID w JSON notatki
        public int UserId { get; set; }
    }
}