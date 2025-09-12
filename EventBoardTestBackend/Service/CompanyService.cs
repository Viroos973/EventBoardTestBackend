using EventBoardTestBackend.Data;
using EventBoardTestBackend.Data.Models;
using EventBoardTestBackend.DTO;
using EventBoardTestBackend.Service.Interface;
using Microsoft.EntityFrameworkCore;

namespace EventBoardTestBackend.Service
{
    public class CompanyService : ICompanyService
    {
        private readonly AppDbContext _context;

        public CompanyService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<CompanyDTO>> GetAllCompanies()
        {
            return await _context.Companies
                .Select(c => new CompanyDTO
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description
                })
                .ToListAsync();
        }

        public async Task<CompanyDTO> CreateCompany(CreateCompanyDTO companyDto)
        {
            var company = new Company
            {
                Id = Guid.NewGuid(),
                Name = companyDto.Name,
                Description = companyDto.Description
            };

            _context.Companies.Add(company);
            await _context.SaveChangesAsync();

            return new CompanyDTO
            {
                Id = company.Id,
                Name = company.Name,
                Description = company.Description
            };
        }

        public async Task<CompanyDTO> UpdateCompany(Guid id, UpdateCompanyDTO companyDto)
        {
            var company = await _context.Companies.FirstOrDefaultAsync(c => c.Id == id);
            if (company == null)
            {
                throw new KeyNotFoundException(message: "Company not found");
            }

            company.Name = companyDto.Name;
            company.Description = companyDto.Description;

            await _context.SaveChangesAsync();

            return new CompanyDTO
            {
                Id = company.Id,
                Name = company.Name,
                Description = company.Description
            };
        }

        public async Task<bool> DeleteCompany(Guid id)
        {
            var company = await _context.Companies.FirstOrDefaultAsync(c => c.Id == id);
            if (company == null)
            {
                throw new KeyNotFoundException(message: "Company not found");
            }

            var managers = await _context.CompanyManagers
                .Where(cm => cm.CompanyId == id)
                .ToListAsync();

            if (managers.Any())
            {
                _context.CompanyManagers.RemoveRange(managers);
            }

            _context.Companies.Remove(company);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> AssignManagerToCompany(Guid userId, Guid companyId)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId && u.IsAproved);
            if (user == null)
            {
                throw new KeyNotFoundException(message: "User not found");
            }

            var company = await _context.Companies.FirstOrDefaultAsync(c => c.Id == companyId);
            if (company == null)
            {
                throw new KeyNotFoundException(message: "Company not found");
            }

            var existingAssignment = await _context.CompanyManagers
                .FirstOrDefaultAsync(cm => cm.UserId == userId);

            if (existingAssignment != null)
            {
                existingAssignment.CompanyId = companyId;
                existingAssignment.IsAproved = false;
            }
            else
            {
                var companyManager = new CompanyManager
                {
                    UserId = userId,
                    CompanyId = companyId,
                    IsAproved = false
                };
                _context.CompanyManagers.Add(companyManager);
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ApproveManager(Guid userId, Guid myId)
        {
            var manager = await _context.CompanyManagers
                .FirstOrDefaultAsync(cm => cm.UserId == userId);
            if (manager == null)
            {
                throw new KeyNotFoundException(message: "User not found");
            }

            var roles = await GetCurrentUserRoles(myId);
            if (!roles.Contains("Deanery") && roles.Contains("Manager"))
            {
                var companyId = await GetCurrentUserCompanyId(myId);
                if (companyId != manager.CompanyId)
                {
                    throw new BadHttpRequestException("You are not the manager of this company.");
                }
            }

            manager.IsAproved = true;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RejectManager(Guid userId, Guid myId)
        {
            var manager = await _context.CompanyManagers
                .FirstOrDefaultAsync(cm => cm.UserId == userId);
            if (manager == null)
            {
                throw new KeyNotFoundException(message: "User not found");
            }

            var roles = await GetCurrentUserRoles(myId);
            if (!roles.Contains("Deanery") && roles.Contains("Manager"))
            {
                var companyId = await GetCurrentUserCompanyId(myId);
                if (companyId != manager.CompanyId)
                {
                    throw new BadHttpRequestException("You are not the manager of this company.");
                }
            }

            _context.CompanyManagers.Remove(manager);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<CompanyManagerDTO>> GetPendingManagers(Guid myId)
        {
            var query = _context.CompanyManagers.Where(cm => !cm.IsAproved);

            var roles = await GetCurrentUserRoles(myId);
            if (!roles.Contains("Deanery") && roles.Contains("Manager"))
            {
                var companyId = await GetCurrentUserCompanyId(myId);
                if (companyId != null)
                {
                    query = query.Where(cm => cm.CompanyId != companyId.Value);
                }
                else
                {
                    return new List<CompanyManagerDTO>();
                }
            }

            return await query
                .Include(cm => cm.User)
                .Include(cm => cm.Company)
                .Select(cm => new CompanyManagerDTO
                {
                    UserId = cm.UserId,
                    UserName = cm.User.Name,
                    UserEmail = cm.User.Email,
                    CompanyId = cm.CompanyId,
                    CompanyName = cm.Company.Name
                })
                .ToListAsync();
        }

        private async Task<Guid?> GetCurrentUserCompanyId(Guid userId)
        {
            var manager = await _context.CompanyManagers
                .FirstOrDefaultAsync(cm => cm.UserId == userId && cm.IsAproved);

            return manager?.CompanyId;
        }

        private async Task<string[]> GetCurrentUserRoles(Guid userId)
        {
            var roles = await _context.UserRoles
                .Where(ur => ur.UserId == userId)
                .Include(ur => ur.Role)
                .Select(ur => ur.Role.Name)
                .ToArrayAsync();

            return roles;
        }
    }
}
