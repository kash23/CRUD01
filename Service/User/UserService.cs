using CRUD01.Models;
using CRUD01.Repository.User;
using CRUD01.Security;
using Microsoft.EntityFrameworkCore;

namespace CRUD01.Service.User
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;

        private readonly IJwtTokenService _jwtService;

        public UserService(IUserRepository repo, IJwtTokenService jwtService)
        {
            _repo = repo;
            _jwtService = jwtService;
        }
        public async Task<List<Models.User>> GetUsers()
        {
            return await _repo.GetAllAsync();
        }
        public async Task<AuthResult> LoginAsync(LoginUserDto dto)
        {
            var user = await _repo.Login(dto);

            if (user == null)
                return AuthResult.Fail("Invalid username or password");

            bool isPasswordValid = PasswordHasher.VerifyPassword(
                dto.Password,
                user.PasswordHash,
                user.PasswordSalt
            );

            if (!isPasswordValid)
                return AuthResult.Fail("Invalid username or password");

            var token = _jwtService.GenerateToken(user);
            return AuthResult.Success(token);
        }
        public async Task<Models.User> Create(Models.UserDto user)
        {
            return await _repo.CreateUser(user);
        }

    }
}
