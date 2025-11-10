using AuthenticationAPI.Dtos;

namespace AuthenticationAPI.Services
{
    public interface IUserService
    {
        Task<UserReadDto> CreateUserAsync(UserCreateDto dto);
        Task<UserReadDto?> AuthenticateAsync(string username, string password);
        Task<bool> UserExistsAsync(string username);
    }
}
