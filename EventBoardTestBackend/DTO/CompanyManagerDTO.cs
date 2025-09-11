using System.ComponentModel.DataAnnotations;

namespace EventBoardTestBackend.DTO
{
    public class CompanyManagerDTO
    {
        [Required]
        public Guid UserId { get; set; }

        [Required]
        public string UserName { get; set; }

        [Required]
        public string UserEmail { get; set; }

        [Required]
        public Guid CompanyId { get; set; }

        [Required]
        public string CompanyName { get; set; }
    }
}
