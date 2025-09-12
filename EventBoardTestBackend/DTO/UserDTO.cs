using EventBoardTestBackend.Data.Models;
using System.ComponentModel.DataAnnotations;

namespace EventBoardTestBackend.DTO
{
    public class UserDTO
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public bool IsAproved { get; set; } = false;
    }
}
