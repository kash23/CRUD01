using CRUD01.Context;
using CRUD01.Models;
using CRUD01.Repository.User;
using CRUD01.Service.User;
using Microsoft.AspNetCore.Mvc;
 

namespace CRUD01.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;

        public AuthController(IUserService Serv)
        {
            _userService = Serv;
        }


        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }
         
        [HttpGet("{id}")]
        public string GetById(int id)
        {
            return "value";
        }

        [HttpPost]
        public async Task<IActionResult> Create(User dto)
        {

            var createdUser = await _userService.Create(dto);
            return CreatedAtAction(nameof(GetById), new { id = createdUser.Id }, createdUser);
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
