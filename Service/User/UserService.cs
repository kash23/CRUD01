using CRUD01.Models;
using CRUD01.Repository.User;
using Microsoft.EntityFrameworkCore;

namespace CRUD01.Service.User
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;

        public UserService(IUserRepository repo)
        {
            _repo = repo;
        }
        public async Task<List<Models.User>> GetUsers()
        {
            return await _repo.GetAllAsync();
        }

        public async Task<Models.User> Create(Models.User user)
        {
            return await _repo.CreateUser(user);
        }

    }
}
