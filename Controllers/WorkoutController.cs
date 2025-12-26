using System.Security.Claims;
using CRUD01.Models;
using CRUD01.Security;
using CRUD01.Service.User;
using CRUD01.Service.Workout;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace CRUD01.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class WorkoutController : ControllerBase
    { 
        private readonly IWorkoutService _workoutService; 
        public WorkoutController(IWorkoutService Serv)
        {
            _workoutService = Serv;
        }

        [Authorize(Roles = "User")]
        [HttpGet]
        public async Task<IActionResult> GetWorkoutsAsync()
        {
            int userId = User.GetUserId();

            var createdUser = await _workoutService.GetWorkoutsByID(userId);
            return Ok(createdUser);
        }


        [Authorize(Roles = "User")]
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var userId = User.GetUserId();
            return Ok(userId);
        }

        [Authorize(Roles = "User")]
        [HttpPost]
        public async Task<IActionResult> Create(Workout dto)
        {
            var userId = User.GetUserId();


            dto.UserId = userId;
            var createdUser = await _workoutService.Create(dto);
            return CreatedAtAction(nameof(GetById), new { id = createdUser.Id }, createdUser);
        }


        [Authorize(Roles = "User")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(Workout dto)
        {
            var userId = User.GetUserId();


            dto.UserId = userId;
            var update = await _workoutService.UpdateWorkoutSet(dto);

            return Ok(update);


        }


        [Authorize(Roles = "User")]
        [HttpDelete("{id}")]
        public void Delete(int id)
        {

        }
    }
}
