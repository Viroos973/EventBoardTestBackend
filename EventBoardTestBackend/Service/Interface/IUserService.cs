using EventBoardTestBackend.DTO;

namespace EventBoardTestBackend.Service.Interface
{
    public interface IUserService
    {
        Task<bool> ApproveUser(Guid userId);
        Task<bool> RejectUser(Guid userId);
        Task<List<UserWithRoleDTO>> GetPendingUsers();
    }
}
