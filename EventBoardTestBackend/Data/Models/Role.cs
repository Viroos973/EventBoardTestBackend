using System.ComponentModel.DataAnnotations;

namespace EventBoardTestBackend.Data.Models
{
    public class Role
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public List<UserRole> UserRoles { get; set; }
    }
}
