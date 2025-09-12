using Azure;
using EventBoardTestBackend.DTO;
using EventBoardTestBackend.Service.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventBoardTestBackend.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ITokenService _tokenService;

        public AuthController(IAuthService authService, ITokenService tokenService)
        {
            _authService = authService;
            _tokenService = tokenService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginCredintials credintials)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var token = await _authService.Login(credintials);
                return Ok(token);
            }
            catch (BadHttpRequestException ex)
            {
                return BadRequest(new Responce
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

        [HttpPost("registration")]
        public async Task<IActionResult> Registration(RegisterModel registration)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var token = await _authService.RegisterUser(registration);
                return Ok(token);
            }
            catch (BadHttpRequestException ex)
            {
                return BadRequest(new Responce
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
        [Authorize]
        [Route("logout")]
        public async Task<IActionResult> LogOut()
        {
            try
            {
                string token = HttpContext.Request.Headers["Authorization"].ToString().Substring("Bearer ".Length);
                await _tokenService.CheckToken(token);

                await _authService.LogOut(token);

                return Ok();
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
        [Authorize]
        [Route("profile")]
        public async Task<IActionResult> GetProfile()
        {
            try
            {
                string token = HttpContext.Request.Headers["Authorization"].ToString().Substring("Bearer ".Length);
                await _tokenService.CheckToken(token);

                var profile = await _authService.GetUserProfile(Guid.Parse(User.Identity.Name));

                return Ok(profile);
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
