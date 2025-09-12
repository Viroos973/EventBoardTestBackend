using EventBoardTestBackend.Data;
using EventBoardTestBackend.Data.Enums;
using EventBoardTestBackend.Data.Models;
using EventBoardTestBackend.DTO;
using EventBoardTestBackend.Service.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace EventBoardTestBackend.Service
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;

        public AuthService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<TokenResponseModel> Login(LoginCredintials credintials)
        {
            var passwordHash = await PasswordHashing(credintials.Password);

            var user = await _context.Users
                .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                .FirstOrDefaultAsync(u => u.Email == credintials.Email && u.Password == passwordHash);

            if (user == null)
            {
                throw new BadHttpRequestException("Invalid credentials.");
            }

            var roles = user.UserRoles.Select(ur => ur.Role.Name).ToArray();
            var userProfile = new UserDTO
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                IsAproved = user.IsAproved
            };

            var accessToken = GenerateAccessToken(userProfile, roles);

            return new TokenResponseModel
            {
                Token = accessToken
            };
        }

        public async Task<TokenResponseModel> RegisterUser(RegisterModel registerModel)
        {
            var roleName = registerModel.Roles == RolesEnum.Manager ? "Manager" : "Student";
            var role = _context.Roles.FirstOrDefault(x => x.Name == roleName);

            var user = _context.Users.FirstOrDefault(x => x.Email == registerModel.EmailAddress);
            if (user != null)
            {
                throw new BadHttpRequestException(message: $"Email {registerModel.EmailAddress} is already taken");
            }

            var passwordHash = await PasswordHashing(registerModel.Password);

            var newUser = new User()
            {
                Id = Guid.NewGuid(),
                Name = registerModel.Name,
                Email = registerModel.EmailAddress,
                Password = passwordHash,
                IsAproved = false
            };

            await _context.Users.AddAsync(newUser);
            _context.UserRoles.Add(new UserRole()
            {
                UserId = newUser.Id,
                RoleId = role.Id
            });

            await _context.SaveChangesAsync();

            return await Login(new LoginCredintials
            {
                Email = registerModel.EmailAddress, 
                Password = registerModel.Password
            });
        }

        public async Task LogOut(string token)
        {
            string invalideToken = token;
            DateTime expires = new JwtSecurityTokenHandler().ReadJwtToken(token).ValidTo;

            await _context.Tokens.AddAsync(new Token
            {
                InvalideToken = invalideToken,
                ExpiredDate = expires
            });

            await _context.SaveChangesAsync();
        }

        public async Task<UserWithRoleDTO> GetUserProfile(Guid userId)
        {
            var user = await _context.Users
                .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
            {
                throw new BadHttpRequestException("User not found.");
            }

            return new UserWithRoleDTO
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                IsAproved = user.IsAproved,
                Roles = user.UserRoles.Select(ur => ur.Role.Name).ToList()
            };
        }

        private async Task<string> PasswordHashing(string password)
        {
            var md5 = MD5.Create();
            var hash = md5.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hash);
        }

        private string GenerateAccessToken(UserDTO user, string[] roles)
        {
            var handler = new JwtSecurityTokenHandler();
            var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("jAoRAj9kzVPykFATzV1Ye0LJNmdcuB123456"));
            var signinCredentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);
            var now = DateTime.UtcNow;

            var claims = new List<Claim>
            {
                new Claim("UserId", user.Id.ToString()),
                new Claim("email", user.Email),
                new Claim("name", user.Name),
                new Claim("isAproved", user.IsAproved.ToString()),
                new Claim(ClaimTypes.Name, user.Id.ToString())
            };

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                NotBefore = now,
                Expires = now.AddHours(1),
                Subject = new ClaimsIdentity(claims),
                SigningCredentials = signinCredentials
            };

            var token = handler.CreateToken(tokenDescriptor);
            return handler.WriteToken(token);
        }
    }
}
