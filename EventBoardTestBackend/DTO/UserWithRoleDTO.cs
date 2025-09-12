using System.ComponentModel.DataAnnotations;

namespace EventBoardTestBackend.DTO
{
    public class UserWithRoleDTO : UserDTO
    {
        [Required]
        public List<string> Roles { get; set; }
    }
}
