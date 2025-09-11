using System.ComponentModel.DataAnnotations;

namespace EventBoardTestBackend.Data.Models
{
    public class Company
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public string Name { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        public List<CompanyManager> Manager { get; set; }
        public List<Event> Events { get; set; }
    }
}
