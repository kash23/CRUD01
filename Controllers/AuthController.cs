using CRUD01.Context;
using CRUD01.Models;
using CRUD01.Repository.User;
using CRUD01.Security;
using CRUD01.Service.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
 

namespace CRUD01.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IJwtTokenService _jwtService;

        public AuthController(IUserService Serv, IJwtTokenService jwtService)
        {
            _userService = Serv;
            _jwtService = jwtService;
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginUserDto dto)
        {
            var result = await _userService.LoginAsync(dto);

            if (!result.IsSuccess)
                return Unauthorized(result.Message);

            return Ok(new { token = result.Token });
        }

        [HttpGet("{id}")]
        public string GetById(int id)
        {
            return "value";
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create(UserDto dto)
        {

            var user = await _userService.Create(dto);
            return CreatedAtAction(
                 nameof(GetById),
                 new { id = user.Id },
                 new
                 {
                     user.Id,
                     user.Username,
                     user.Role
                 }
             );
        }

        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }
         
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
