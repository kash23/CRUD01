using CRUD01.Models;

namespace CRUD01.Service.User
{
    public interface IUserService
    {
        Task<List<Models.User>> GetUsers(); 
        Task<Models.User> Create(Models.UserDto user);

        Task<AuthResult> LoginAsync(LoginUserDto dto);
    }
}
