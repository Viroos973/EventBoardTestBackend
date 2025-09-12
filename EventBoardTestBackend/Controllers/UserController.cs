using EventBoardTestBackend.DTO;
using EventBoardTestBackend.Service.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventBoardTestBackend.Controllers
{
    [ApiController]
    [Route("api/user")]
    [Authorize(Roles = "Deanery")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ITokenService _tokenService;

        public UserController(IUserService userService, ITokenService tokenService)
        {
            _userService = userService;
            _tokenService = tokenService;
        }

        [HttpPost]
        [Route("approve-user")]
        public async Task<IActionResult> ApproveUser([FromQuery] Guid UserId)
        {
            try
            {
                string token = HttpContext.Request.Headers["Authorization"].ToString().Substring("Bearer ".Length);
                await _tokenService.CheckToken(token);

                var result = await _userService.ApproveUser(UserId);
                return Ok("User approved successfully");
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

        [HttpPost]
        [Route("reject-user")]
        public async Task<IActionResult> RejectUser([FromQuery] Guid UserId)
        {
            try
            {
                string token = HttpContext.Request.Headers["Authorization"].ToString().Substring("Bearer ".Length);
                await _tokenService.CheckToken(token);

                var result = await _userService.RejectUser(UserId);
                return Ok("User rejected successfully");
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

        [HttpGet]
        [Route("pending-users")]
        public async Task<ActionResult<List<CompanyManagerDTO>>> GetPendingUsers()
        {
            try
            {
                string token = HttpContext.Request.Headers["Authorization"].ToString().Substring("Bearer ".Length);
                await _tokenService.CheckToken(token);

                var managers = await _userService.GetPendingUsers();
                return Ok(managers);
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
