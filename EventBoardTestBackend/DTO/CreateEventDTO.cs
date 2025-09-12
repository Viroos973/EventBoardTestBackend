using System.ComponentModel.DataAnnotations;

namespace EventBoardTestBackend.DTO
{
    public class CreateEventDTO
    {
        [Required]
        public string Title { get; set; }

        [StringLength(1000)]
        public string Description { get; set; }

        [Required]
        public DateTime EventDate { get; set; }

        [Required]
        public string Location { get; set; }

        public DateTime? RegistrationDeadline { get; set; }
    }
}
