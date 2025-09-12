namespace EventBoardTestBackend.Service.Interface
{
    public interface ITokenService
    {
        Task CheckToken(string token);
    }
}
