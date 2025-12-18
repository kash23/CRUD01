using CRUD01.Context;
using CRUD01.Models;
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

        public async Task<Models.User> CreateUser(Models.User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
            return user;
        }

    }
}
