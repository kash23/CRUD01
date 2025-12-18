using CRUD01.Models;

namespace CRUD01.Repository.User
{
    public interface IUserRepository
    {
        Task<List<Models.User>> GetAllAsync();


        Task<Models.User> CreateUser(Models.User user);
    }
}
