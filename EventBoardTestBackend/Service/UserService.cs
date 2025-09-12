using EventBoardTestBackend.Data;
using EventBoardTestBackend.DTO;
using EventBoardTestBackend.Service.Interface;
using Microsoft.EntityFrameworkCore;

namespace EventBoardTestBackend.Service
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;

        public UserService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> ApproveUser(Guid userId)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(cm => cm.Id == userId);
            if (user == null)
            {
                throw new KeyNotFoundException(message: "User not found");
            }

            user.IsAproved = true;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RejectUser(Guid userId)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(cm => cm.Id == userId);
            if (user == null)
            {
                throw new KeyNotFoundException(message: "User not found");
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<UserWithRoleDTO>> GetPendingUsers()
        {
            return await _context.Users
                .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                .Where(cm => !cm.IsAproved)
                .Select(cm => new UserWithRoleDTO
                {
                    Id = cm.Id,
                    Name = cm.Name,
                    Email = cm.Email,
                    IsAproved = cm.IsAproved,
                    Roles = cm.UserRoles.Select(u => u.Role.Name).ToList()
                })
                .ToListAsync();
        }
    }
}
