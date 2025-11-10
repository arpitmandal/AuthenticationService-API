namespace AuthenticationAPI.Services
{
    public interface ITokenService
    {
        string GenerateJwtToken(int userId, string username);
    }
}