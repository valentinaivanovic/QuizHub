using System.ComponentModel.DataAnnotations;

namespace KvizWebServer.DTO.User.Request
{
    public class LoginRequestDTO
    {
        [Required]
        [MinLength(3)]
        [MaxLength(100)]
        public string Identifier { get; set; }

        [Required]
        [MinLength(8)]
        [MaxLength(100)]
        public string Password { get; set; }
    }
}
