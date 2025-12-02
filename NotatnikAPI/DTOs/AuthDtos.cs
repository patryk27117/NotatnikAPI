using System.ComponentModel.DataAnnotations;

namespace NotatnikAPI.DTOs
{
    // Wszystkie DTO w jednym pliku dla wygody
    public class RegisterDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
    }

    public class LoginDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
    }

    public class CreateNoteDto
    {
        [Required]
        public string Content { get; set; }
    }
}