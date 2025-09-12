using System.ComponentModel.DataAnnotations;

namespace EventBoardTestBackend.DTO
{
    public class CreateCompanyDTO
    {
        [Required]
        public string Name { get; set; }

        [StringLength(500)]
        public string Description { get; set; }
    }
}
