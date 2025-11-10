namespace AuthenticationAPI.Models
{
    public class Role
    {
        public int Id { get; set; }
        public string RoleName { get; set; } = null!;
        public string RoleType { get; set; } = null!;
        public string RoleDescription { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; } = "system";
        public DateTime? ModifiedOn { get; set; }
        public string? ModifiedBy { get; set; }
        public bool IsActive { get; set; } = true;

        // Navigation property
        public virtual ICollection<User> Users { get; set; } = new List<User>();
    }
}