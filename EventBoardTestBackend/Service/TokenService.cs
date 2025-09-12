using EventBoardTestBackend.Data;
using EventBoardTestBackend.Service.Interface;

namespace EventBoardTestBackend.Service
{
    public class TokenService : ITokenService
    {
        private readonly AppDbContext _context;

        public TokenService(AppDbContext context)
        {
            _context = context;
        }

        public async Task CheckToken(string token)
        {
            var invalidToken = _context.Tokens.Where(x => x.InvalideToken == token).FirstOrDefault();

            if (invalidToken != null)
            {
                throw new UnauthorizedAccessException();
            }
        }
    }
}
