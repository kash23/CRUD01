namespace CRUD01.Models
{
    public class UserDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;
        public DateTime DateOfBirth { get; set; }
        public int Age { get; set; }
        public string Username { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string Role { get; set; } = "User";
    }
}
