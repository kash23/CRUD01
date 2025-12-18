using CRUD01.Models;
using CRUD01.Service.User;
using CRUD01.Service.Workout;
using Microsoft.AspNetCore.Mvc;


namespace CRUD01.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WorkoutController : ControllerBase
    { 
        private readonly IWorkoutService _workoutService;

        public WorkoutController(IWorkoutService Serv)
        {
            _workoutService = Serv;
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
        public async Task<IActionResult> Create(Workout dto)
        {

            var createdUser = await _workoutService.Create(dto);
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
