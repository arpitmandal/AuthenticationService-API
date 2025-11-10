using AuthenticationAPI.Data;
using AuthenticationAPI.Dtos;
using AuthenticationAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace AuthenticationAPI.Services
{
    public class UserService
        (AppDbContext db, 
        IPasswordHasher hasher, 
        ILogger<UserService> logger) : IUserService
    {
        public async Task<UserReadDto> CreateUserAsync(UserCreateDto dto)
        {
            logger.LogInformation("Creating new user with username: {Username}", dto.Username);

            if (await UserExistsAsync(dto.Username))
            {
                logger.LogWarning("Username already exists: {Username}", dto.Username);
                throw new InvalidOperationException("Username already exists");
            }

            var user = new User
            {
                Username = dto.Username,
                PasswordHash = hasher.Hash(dto.Password),
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                Company = dto.Company,
                Address = dto.Address,
                RoleId = dto.RoleId,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = dto.CreatedBy, // Use CreatedBy from DTO
                LastPasswordChanged = DateTime.UtcNow,
                IsActive = true
            };

            try
            {
                db.Users.Add(user);
                await db.SaveChangesAsync();

                // Reload the user with role information
                await db.Entry(user).Reference(u => u.Role).LoadAsync();

                logger.LogInformation("User {Username} created by {CreatedBy}", user.Username, dto.CreatedBy);

                return new UserReadDto
                {
                    Id = user.Id,
                    Username = user.Username,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Email = user.Email,
                    PhoneNumber = user.PhoneNumber,
                    Company = user.Company,
                    Address = user.Address,
                    RoleName = user.Role.RoleName,
                    CreatedAt = user.CreatedAt,
                    CreatedBy = user.CreatedBy,
                    ModifiedOn = user.ModifiedOn,
                    LastPasswordChanged = user.LastPasswordChanged
                };
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error creating user: {Username}", dto.Username);
                throw;
            }
        }

        public async Task<UserReadDto?> AuthenticateAsync(string username, string password)
        {
            var user = await db.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Username == username && u.IsActive);

            if (user == null)
            {
                logger.LogWarning("Authentication failed: User not found or inactive - {Username}", username);
                return null;
            }

            if (!hasher.Verify(user.PasswordHash, password))
            {
                logger.LogWarning("Authentication failed: Invalid password for user {Username}", username);
                return null;
            }

            logger.LogInformation("User authenticated successfully: {Username}", username);

            return new UserReadDto
            {
                Id = user.Id,
                Username = user.Username,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Company = user.Company,
                Address = user.Address,
                RoleName = user.Role.RoleName,
                CreatedAt = user.CreatedAt,
                CreatedBy = user.CreatedBy,
                ModifiedOn = user.ModifiedOn,
                LastPasswordChanged = user.LastPasswordChanged
            };
        }

        public async Task<bool> UserExistsAsync(string username)
        {
            return await db.Users.AnyAsync(u => u.Username == username);
        }
    }
}
