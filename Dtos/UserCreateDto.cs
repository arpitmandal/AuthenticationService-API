namespace AuthenticationAPI.Dtos
{
    public class UserCreateDto
    {
        public string Username { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? PhoneNumber { get; set; }
        public string? Company { get; set; }
        public string? Address { get; set; }
        public int RoleId { get; set; } = 1;
        public string CreatedBy { get; set; } = "system";
    }
}
