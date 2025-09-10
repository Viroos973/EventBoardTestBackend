using EventBoardTestBackend.Data.Enums;
using System.ComponentModel.DataAnnotations;

namespace EventBoardTestBackend.DTO
{
    public class RegisterModel
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public string Password { get; set; }

        [Required]
        [EmailAddress]
        public string EmailAddress { get; set; }

        [Required]
        public RolesEnum Roles { get; set; } = RolesEnum.Student;
    }
}
