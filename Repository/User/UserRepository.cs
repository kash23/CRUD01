using CRUD01.Context;
using CRUD01.Models;
using CRUD01.Security;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; 


namespace CRUD01.Repository.User
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;
        

        public UserRepository(AppDbContext context)
        {
            _context = context;
            
        }

        public async Task<List<Models.User>> GetAllAsync()
        {
            return await _context.Users.ToListAsync();
        }
        public async Task<Models.User?> Login(LoginUserDto dto)
        { 
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Username == dto.Username);

        }
        public async Task<Models.User> CreateUser(Models.UserDto dto)
        {
            if (await _context.Users.AnyAsync(u => u.Username == dto.Username))
                throw new Exception("Username already exists");
             

            PasswordHasher.CreatePasswordHash(
                dto.Password,
                out byte[] passwordHash,
                out byte[] passwordSalt
            );
             
            var user = new Models.User
            {
                Name = dto.Name,
                DateOfBirth = dto.DateOfBirth,
                Age = dto.Age,
                Username = dto.Username,
                PasswordHash = passwordHash,
                PasswordSalt = passwordSalt,
                Role = "User"
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return user;
        }

    }
}
