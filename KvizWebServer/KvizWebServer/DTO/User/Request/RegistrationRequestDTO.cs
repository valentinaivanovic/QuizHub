using Microsoft.AspNetCore.Http;
using KvizWebServer.ValidationAttributes;
using System.ComponentModel.DataAnnotations;

namespace QuizWebServer.DTO.User.Request
{
    public class RegistrationRequestDTO
    {
        [Required]
        [MinLength(3)]
        [MaxLength(100)]
        [RegularExpression(@"^[^@]*$", ErrorMessage = "Username cannot contain '@'.")]
        public string Username { get; set; }

        [Required]
        [MinLength(3)]
        [MaxLength(100)]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [MinLength(8)]
        [MaxLength(100)]
        public string Password { get; set; }

        [Required]
        [MaxFileSize(4 * 1024 * 1024)]
        [AllowedExtensions(new string[] { ".jpg", ".png", ".jpeg" })]
        public IFormFile Image { get; set; }
    }
}