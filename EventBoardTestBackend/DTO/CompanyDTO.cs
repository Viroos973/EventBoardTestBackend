using System.ComponentModel.DataAnnotations;

namespace EventBoardTestBackend.DTO
{
    public class CompanyDTO
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        public string Name { get; set; }

        [StringLength(500)]
        public string Description { get; set; }
    }
}
