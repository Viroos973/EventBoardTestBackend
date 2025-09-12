using System.ComponentModel.DataAnnotations;

namespace EventBoardTestBackend.DTO
{
    public class LoginCredintials
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }
    }
}
