namespace Lab2.Models.Optimized
{
    public class User
    {
        public int UserID { get; set; }
        public string Username { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public string? Bio { get; set; }
        public string? ProfilePicturePath { get; set; }  // Changed from byte[]
        public DateTime? LastLogin { get; set; }
        public DateTime CreatedAt { get; set; }

        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}


