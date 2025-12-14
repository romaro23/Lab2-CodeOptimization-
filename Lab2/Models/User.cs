namespace Lab2.Models
{
    public class User
    {
        public int UserID { get; set; }
        public string Username { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public string? Bio { get; set; }
        public byte[]? ProfilePicture { get; set; }
        public DateTime? LastLogin { get; set; }
        public DateTime CreatedAt { get; set; }

        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
    // OptimizedDB
    //public class User
    //{
    //    public int UserID { get; set; }
    //    public string Username { get; set; } = null!;
    //    public string Email { get; set; } = null!;
    //    public string PasswordHash { get; set; } = null!;
    //    public string? Bio { get; set; }
    //    public string? ProfilePicturePath { get; set; }
    //    public DateTime? LastLogin { get; set; }
    //    public DateTime CreatedAt { get; set; }

    //    public ICollection<Order> Orders { get; set; } = new List<Order>();
    //}
}
