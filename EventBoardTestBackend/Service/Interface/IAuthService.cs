using EventBoardTestBackend.DTO;

namespace EventBoardTestBackend.Service.Interface
{
    public interface IAuthService
    {
        Task<TokenResponseModel> Login(LoginCredintials credintials);
        Task<TokenResponseModel> RegisterUser(RegisterModel registerModel);
        Task LogOut(string token);
        Task<UserWithRoleDTO> GetUserProfile(Guid userId);
    }
}
