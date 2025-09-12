using EventBoardTestBackend.Data;
using EventBoardTestBackend.Data.Models;
using EventBoardTestBackend.DTO;
using EventBoardTestBackend.Service.Interface;
using Microsoft.EntityFrameworkCore;

namespace EventBoardTestBackend.Service
{
    public class EventService : IEventService
    {
        private readonly AppDbContext _context;

        public EventService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<EventDTO>> GetAllEvents()
        {
            return await _context.Events
                .Include(e => e.Company)
                .Include(e => e.Registration)
                .ThenInclude(er => er.Student)
                .Select(e => new EventDTO
                {
                    Id = e.Id,
                    Title = e.Title,
                    Description = e.Description,
                    EventDate = e.EventDate,
                    Location = e.Location,
                    RegistrationDeadline = e.RegistrationDeadline,
                    CompanyId = e.CompanyId,
                    CompanyName = e.Company.Name,
                    RegisteredStudents = e.Registration
                    .Select(er => new UserDTO
                    {
                        Id = er.Student.Id,
                        Name = er.Student.Name,
                        Email = er.Student.Email,
                        IsAproved = er.Student.IsAproved
                    }).ToList()
                })
                .ToListAsync();
        }

        public async Task<EventDTO?> GetEventById(Guid id)
        {
            var events = await _context.Events
                .Include(e => e.Company)
                .Include(e => e.Registration)
                .ThenInclude(er => er.Student)
                .Where(e => e.Id == id)
                .Select(e => new EventDTO
                {
                    Id = e.Id,
                    Title = e.Title,
                    Description = e.Description,
                    EventDate = e.EventDate,
                    Location = e.Location,
                    RegistrationDeadline = e.RegistrationDeadline,
                    CompanyId = e.CompanyId,
                    CompanyName = e.Company.Name,
                    RegisteredStudents = e.Registration
                        .Select(er => new UserDTO
                        {
                            Id = er.Student.Id,
                            Name = er.Student.Name,
                            Email = er.Student.Email,
                            IsAproved = er.Student.IsAproved
                        }).ToList()
                })
                .FirstOrDefaultAsync();

            if (events == null)
            {
                throw new KeyNotFoundException(message: "Event not found");
            }

            return events;
        }

        public async Task<ResEventDTO> CreateEvent(CreateEventDTO eventDto, Guid managerUserId)
        {
            var manager = await _context.CompanyManagers
                .Include(e => e.Company)
                .FirstOrDefaultAsync(cm => cm.UserId == managerUserId && cm.IsAproved);
            if (manager == null)
            {
                throw new KeyNotFoundException(message: "User not found");
            }

            var eventEntity = new Event
            {
                Id = Guid.NewGuid(),
                Title = eventDto.Title,
                Description = eventDto.Description,
                EventDate = eventDto.EventDate,
                Location = eventDto.Location,
                RegistrationDeadline = eventDto.RegistrationDeadline,
                CompanyId = manager.CompanyId
            };

            _context.Events.Add(eventEntity);
            await _context.SaveChangesAsync();

            return new ResEventDTO() { 
                Id = eventEntity.Id,
                Title = eventEntity.Title,
                Description = eventEntity.Description,
                EventDate = eventEntity.EventDate,
                Location = eventEntity.Location,
                RegistrationDeadline = eventEntity.RegistrationDeadline,
                CompanyId = manager.CompanyId,
                CompanyName = manager.Company.Name
            };
        }

        public async Task<ResEventDTO> UpdateEventAsync(Guid id, CreateEventDTO eventDto, Guid myId)
        {
            var eventEntity = await _context.Events
                .Include(e => e.Company)
                .Include(e => e.Registration)
                .FirstOrDefaultAsync(e => e.Id == id);
            if (eventEntity == null)
            {
                throw new KeyNotFoundException(message: "Event not found");
            }

            var manager = await _context.CompanyManagers
                .FirstOrDefaultAsync(cm => cm.UserId == myId && cm.CompanyId == eventEntity.CompanyId && cm.IsAproved);
            if (manager == null)
            {
                throw new BadHttpRequestException("You can only update events for your company");
            }

            eventEntity.Title = eventDto.Title;
            eventEntity.Description = eventDto.Description;
            eventEntity.EventDate = eventDto.EventDate;
            eventEntity.Location = eventDto.Location;
            eventEntity.RegistrationDeadline = eventDto.RegistrationDeadline;

            await _context.SaveChangesAsync();

            return new ResEventDTO()
            {
                Id = eventEntity.Id,
                Title = eventEntity.Title,
                Description = eventEntity.Description,
                EventDate = eventEntity.EventDate,
                Location = eventEntity.Location,
                RegistrationDeadline = eventEntity.RegistrationDeadline,
                CompanyId = eventEntity.CompanyId,
                CompanyName = eventEntity.Company.Name
            };
        }

        public async Task<bool> DeleteEventAsync(Guid id, Guid myId)
        {
            var eventEntity = await _context.Events
                .Include(e => e.Registration)
                .FirstOrDefaultAsync(e => e.Id == id);
            if (eventEntity == null)
            {
                throw new KeyNotFoundException(message: "Event not found");
            }

            var manager = await _context.CompanyManagers
                .FirstOrDefaultAsync(cm => cm.UserId == myId && cm.CompanyId == eventEntity.CompanyId && cm.IsAproved);
            if (manager == null)
            {
                throw new BadHttpRequestException("You can only update events for your company");
            }

            if (eventEntity.Registration.Any())
            {
                _context.EventsRegistrations.RemoveRange(eventEntity.Registration);
            }

            _context.Events.Remove(eventEntity);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> RegisterForEventAsync(Guid eventId, Guid myId)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == myId && u.IsAproved);
            if (user == null) {
                throw new KeyNotFoundException(message: "User not found");
            }

            var eventEntity = await _context.Events.FirstOrDefaultAsync(e => e.Id == eventId);
            if (eventEntity == null)
            {
                throw new KeyNotFoundException(message: "Event not found");
            }

            if (eventEntity.RegistrationDeadline.HasValue && DateTime.UtcNow > eventEntity.RegistrationDeadline.Value)
            {
                throw new BadHttpRequestException("Registration deadline has passed");
            }

            var existingRegistration = await _context.EventsRegistrations
                .FirstOrDefaultAsync(er => er.EventId == eventId && er.StudentId == myId);
            if (existingRegistration != null)
            {
                throw new BadHttpRequestException("Already registered for this event");
            }

            var registration = new EventRegistration
            {
                EventId = eventId,
                StudentId = myId
            };

            _context.EventsRegistrations.Add(registration);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> UnregisterFromEventAsync(Guid eventId, Guid studentId)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == studentId && u.IsAproved);
            if (user == null)
            {
                throw new KeyNotFoundException(message: "User not found");
            }

            var registration = await _context.EventsRegistrations
                .FirstOrDefaultAsync(er => er.EventId == eventId && er.StudentId == studentId);
            if (registration == null)
            {
                throw new KeyNotFoundException(message: "Registration not found");
            }

            _context.EventsRegistrations.Remove(registration);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
