namespace EventBoardTestBackend.DTO
{
    public class EventDTO
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime EventDate { get; set; }
        public string Location { get; set; }
        public DateTime? RegistrationDeadline { get; set; }
        public Guid CompanyId { get; set; }
        public string CompanyName { get; set; }
        public List<UserDTO> RegisteredStudents { get; set; }
    }
}
