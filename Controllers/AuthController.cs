using AuthenticationAPI.Dtos;
using AuthenticationAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace AuthenticationAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController
        (IUserService userService, 
        ITokenService tokenService) : ControllerBase
    {
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UserCreateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Username) || string.IsNullOrWhiteSpace(dto.Password))
                return BadRequest("Username and password are required");

            try
            {
                var user = await userService.CreateUserAsync(dto);
                var token = tokenService.GenerateJwtToken(user.Id, user.Username);

                var response = new AuthResponseDto
                {
                    UserId = user.Id,
                    Username = user.Username,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Company = user.Company,
                    Address = user.Address,
                    RoleName = user.RoleName,
                    Token = token,
                    CreatedAt = user.CreatedAt,
                    LastPasswordChanged = user.LastPasswordChanged
                };

                return CreatedAtAction(null, new { id = user.Id }, response);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Username) || string.IsNullOrWhiteSpace(dto.Password))
                return BadRequest("Username and password are required");

            var user = await userService.AuthenticateAsync(dto.Username, dto.Password);
            if (user == null)
                return Unauthorized();

            var token = tokenService.GenerateJwtToken(user.Id, user.Username);

            var response = new AuthResponseDto
            {
                UserId = user.Id,
                Username = user.Username,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Company = user.Company,
                Address = user.Address,
                RoleName = user.RoleName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                CreatedBy = user.CreatedBy,
                Token = token,
                CreatedAt = user.CreatedAt,
                LastPasswordChanged = user.LastPasswordChanged
            };

            return Ok(response);
        }
    }
}
