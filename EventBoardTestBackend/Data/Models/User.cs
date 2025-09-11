using System.ComponentModel.DataAnnotations;

namespace EventBoardTestBackend.Data.Models
{
    public class User
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        [Required]
        public bool IsAproved { get; set; } = false;

        [Required]
        public List<UserRole> UserRoles { get; set; }
        public List<EventRegistration> EventRegistrations { get; set; }

        public CompanyManager CompanyManager { get; set; }
    }
}
