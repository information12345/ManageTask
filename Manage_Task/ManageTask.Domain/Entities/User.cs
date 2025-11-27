namespace ManageTask.Domain.Entities
{
    public enum UserRole
    {
        USER = 0,
        ADMIN = 1
    }

    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public UserRole Role { get; set; } = UserRole.USER;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        // Navigation property
        public ICollection<Task> Tasks { get; set; } = new List<Task>();
    }
}
