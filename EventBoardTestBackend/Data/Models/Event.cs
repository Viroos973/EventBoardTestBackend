using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventBoardTestBackend.Data.Models
{
    public class Event
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public string Title { get; set; }


        [StringLength(1000)]
        public string Description { get; set; }


        [Required]
        public DateTime EventDate { get; set; }


        [Required]
        public string Location { get; set; }


        public DateTime? RegistrationDeadline { get; set; }

        [Required]
        public Guid CompanyId { get; set; }
        [ForeignKey("CompanyId")]
        public Company Company { get; set; }

        public List<EventRegistration> Registration { get; set; }
    }
}
