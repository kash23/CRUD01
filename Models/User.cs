namespace CRUD01.Models
{
    public class User
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;
        public DateOnly DateOfBirth { get; set; }
        public int Age { get; set; }

        public string Username { get; set; } = null!;

        // 🔐 Security fields
        public byte[] PasswordHash { get; set; } = null!;
        public byte[] PasswordSalt { get; set; } = null!;

        public string Role { get; set; } = "User";  
    }
}
