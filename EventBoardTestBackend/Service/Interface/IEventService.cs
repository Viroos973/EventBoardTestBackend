using EventBoardTestBackend.DTO;

namespace EventBoardTestBackend.Service.Interface
{
    public interface IEventService
    {
        Task<List<EventDTO>> GetAllEvents();
        Task<EventDTO?> GetEventById(Guid id);
        Task<ResEventDTO> CreateEvent(CreateEventDTO eventDto, Guid managerUserId);
        Task<ResEventDTO> UpdateEventAsync(Guid id, CreateEventDTO eventDto, Guid myId);
        Task<bool> DeleteEventAsync(Guid id, Guid myId);
        Task<bool> RegisterForEventAsync(Guid eventId, Guid myId);
        Task<bool> UnregisterFromEventAsync(Guid eventId, Guid studentId);
    }
}
