using Azure;
using EventBoardTestBackend.DTO;
using EventBoardTestBackend.Service.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventBoardTestBackend.Controllers
{
    [ApiController]
    [Route("api/company")]
    public class CompanyController : ControllerBase
    {
        private readonly ICompanyService _companyService;
        private readonly ITokenService _tokenService;

        public CompanyController(ICompanyService companyService, ITokenService tokenService)
        {
            _companyService = companyService;
            _tokenService = tokenService;
        }

        [HttpGet]
        public async Task<ActionResult<List<CompanyDTO>>> GetAllCompanies()
        {
            try
            {
                var companies = await _companyService.GetAllCompanies();

                return Ok(companies);
            }
            catch (Exception ex) {
                return StatusCode(500, new Responce
                {
                    Status = "Error",
                    Message = ex.Message
                });
            }
        }

        [HttpPost]
        [Authorize(Roles = "Deanery")]
        public async Task<ActionResult<CompanyDTO>> CreateCompany(CreateCompanyDTO companyDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                string token = HttpContext.Request.Headers["Authorization"].ToString().Substring("Bearer ".Length);
                await _tokenService.CheckToken(token);

                var company = await _companyService.CreateCompany(companyDto);
                return Ok(company);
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
        [Authorize(Roles = "Deanery")]
        public async Task<ActionResult<CompanyDTO>> UpdateCompany(Guid id, [FromBody] UpdateCompanyDTO companyDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                string token = HttpContext.Request.Headers["Authorization"].ToString().Substring("Bearer ".Length);
                await _tokenService.CheckToken(token);

                var company = await _companyService.UpdateCompany(id, companyDto);
                return Ok(company);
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

        [HttpDelete("{id}")]
        [Authorize(Roles = "Deanery")]
        public async Task<IActionResult> DeleteCompany(Guid id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                string token = HttpContext.Request.Headers["Authorization"].ToString().Substring("Bearer ".Length);
                await _tokenService.CheckToken(token);

                var result = await _companyService.DeleteCompany(id);
                return Ok(result);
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
        [Authorize(Roles = "Manager")]
        [Route("assign-manager")]
        public async Task<IActionResult> AssignManagerToCompany([FromQuery] Guid CompanyId)
        {
            try
            {
                string token = HttpContext.Request.Headers["Authorization"].ToString().Substring("Bearer ".Length);
                await _tokenService.CheckToken(token);

                var result = await _companyService.AssignManagerToCompany(Guid.Parse(User.Identity.Name), CompanyId);
                return Ok("Manager assigned successfully. Waiting for approval.");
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
        [Authorize(Roles = "Deanery,Manager")]
        [Route("approve-manager")]
        public async Task<IActionResult> ApproveManager([FromQuery] Guid UserId)
        {
            try
            {
                string token = HttpContext.Request.Headers["Authorization"].ToString().Substring("Bearer ".Length);
                await _tokenService.CheckToken(token);

                var result = await _companyService.ApproveManager(UserId, Guid.Parse(User.Identity.Name));
                return Ok("Manager approved successfully");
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
        [Authorize(Roles = "Deanery,Manager")]
        [Route("reject-manager")]
        public async Task<IActionResult> RejectManager([FromQuery] Guid UserId)
        {
            try
            {
                string token = HttpContext.Request.Headers["Authorization"].ToString().Substring("Bearer ".Length);
                await _tokenService.CheckToken(token);

                var result = await _companyService.RejectManager(UserId, Guid.Parse(User.Identity.Name));
                return Ok("Manager rejected successfully");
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
        [Authorize(Roles = "Deanery,Manager")]
        [Route("pending-managers")]
        public async Task<ActionResult<List<CompanyManagerDTO>>> GetPendingManagers()
        {
            try
            {
                string token = HttpContext.Request.Headers["Authorization"].ToString().Substring("Bearer ".Length);
                await _tokenService.CheckToken(token);

                var managers = await _companyService.GetPendingManagers(Guid.Parse(User.Identity.Name));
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
