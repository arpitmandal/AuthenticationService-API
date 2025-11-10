namespace AuthenticationAPI.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? PhoneNumber { get; set; }
        public string? Company { get; set; }
        public string? Address { get; set; }
        public int RoleId { get; set; }
        public string CreatedBy { get; set; } = "system";
        public DateTime CreatedAt { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime? LastPasswordChanged { get; set; }
        public bool IsActive { get; set; } = true;

        // Navigation property
        public virtual Role Role { get; set; } = null!;
    }
}
