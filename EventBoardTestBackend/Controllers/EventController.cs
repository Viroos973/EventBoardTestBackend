using EventBoardTestBackend.DTO;
using EventBoardTestBackend.Service.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventBoardTestBackend.Controllers
{
    [ApiController]
    [Route("api/event")]
    public class EventController : ControllerBase
    {
        private readonly IEventService _eventService;
        private readonly ITokenService _tokenService;

        public EventController(IEventService eventService, ITokenService tokenService)
        {
            _eventService = eventService;
            _tokenService = tokenService;
        }

        [HttpGet]
        public async Task<ActionResult<List<EventDTO>>> GetAllEvents()
        {
            try
            {
                var events = await _eventService.GetAllEvents();
                return Ok(events);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new Responce
                {
                    Status = "Error",
                    Message = ex.Message
                });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<List<EventDTO>>> GetEventById(Guid id)
        {
            try
            {
                var events = await _eventService.GetEventById(id);
                return Ok(events);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new Responce
                {
                    Status = "Error",
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new Responce
                {
                    Status = "Error",
                    Message = ex.Message
                });
            }
        }

        [HttpPost]
        [Authorize(Roles = "Manager")]
        public async Task<ActionResult<ResEventDTO>> CreateEvent(CreateEventDTO eventDto)
        {
            try
            {
                string token = HttpContext.Request.Headers["Authorization"].ToString().Substring("Bearer ".Length);
                await _tokenService.CheckToken(token);

                var createdEvent = await _eventService.CreateEvent(eventDto, Guid.Parse(User.Identity.Name));
                return Ok(createdEvent);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new Responce
                {
                    Status = "Error",
                    Message = ex.Message
                });
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(new Responce
                {
                    Status = "Error",
                    Message = "User is not authorized"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new Responce
                {
                    Status = "Error",
                    Message = ex.Message
                });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Manager")]
        public async Task<ActionResult<ResEventDTO>> UpdateEvent(Guid id, [FromBody] CreateEventDTO eventDto)
        {
            try
            {
                string token = HttpContext.Request.Headers["Authorization"].ToString().Substring("Bearer ".Length);
                await _tokenService.CheckToken(token);

                var updatedEvent = await _eventService.UpdateEventAsync(id, eventDto, Guid.Parse(User.Identity.Name));
                return Ok(updatedEvent);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new Responce
                {
                    Status = "Error",
                    Message = ex.Message
                });
            }
            catch (BadHttpRequestException ex)
            {
                return BadRequest(new Responce
                {
                    Status = "Error",
                    Message = ex.Message
                });
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(new Responce
                {
                    Status = "Error",
                    Message = "User is not authorized"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new Responce
                {
                    Status = "Error",
                    Message = ex.Message
                });
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> DeleteEvent(Guid id)
        {
            try
            {
                string token = HttpContext.Request.Headers["Authorization"].ToString().Substring("Bearer ".Length);
                await _tokenService.CheckToken(token);

                var result = await _eventService.DeleteEventAsync(id, Guid.Parse(User.Identity.Name));
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new Responce
                {
                    Status = "Error",
                    Message = ex.Message
                });
            }
            catch (BadHttpRequestException ex)
            {
                return BadRequest(new Responce
                {
                    Status = "Error",
                    Message = ex.Message
                });
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(new Responce
                {
                    Status = "Error",
                    Message = "User is not authorized"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new Responce
                {
                    Status = "Error",
                    Message = ex.Message
                });
            }
        }

        [HttpPost]
        [Authorize(Roles = "Student")]
        [Route("register")]
        public async Task<IActionResult> RegisterForEvent([FromQuery] Guid eventId)
        {
            try
            {
                string token = HttpContext.Request.Headers["Authorization"].ToString().Substring("Bearer ".Length);
                await _tokenService.CheckToken(token);

                var result = await _eventService.RegisterForEventAsync(eventId, Guid.Parse(User.Identity.Name));
                return Ok("Successfully registered for the event");
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new Responce
                {
                    Status = "Error",
                    Message = ex.Message
                });
            }
            catch (BadHttpRequestException ex)
            {
                return BadRequest(new Responce
                {
                    Status = "Error",
                    Message = ex.Message
                });
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(new Responce
                {
                    Status = "Error",
                    Message = "User is not authorized"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new Responce
                {
                    Status = "Error",
                    Message = ex.Message
                });
            }
        }

        [HttpPost("unregister")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> UnregisterFromEvent([FromQuery] Guid eventId)
        {
            try
            {
                string token = HttpContext.Request.Headers["Authorization"].ToString().Substring("Bearer ".Length);
                await _tokenService.CheckToken(token);

                var result = await _eventService.UnregisterFromEventAsync(eventId, Guid.Parse(User.Identity.Name));
                return Ok("Successfully unregistered from the event");
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new Responce
                {
                    Status = "Error",
                    Message = ex.Message
                });
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(new Responce
                {
                    Status = "Error",
                    Message = "User is not authorized"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new Responce
                {
                    Status = "Error",
                    Message = ex.Message
                });
            }
        }
    }
}
