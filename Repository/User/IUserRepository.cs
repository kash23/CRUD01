using CRUD01.Models;
using Microsoft.AspNetCore.Mvc;

namespace CRUD01.Repository.User
{
    public interface IUserRepository
    {
        Task<List<Models.User>> GetAllAsync(); 
        Task<Models.User> Login(LoginUserDto dto);
        Task<Models.User> CreateUser(Models.UserDto user);
    }
}
