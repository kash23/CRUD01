using CRUD01.Repository.User;
using CRUD01.Repository.Workout;
using CRUD01.Models; 
using Microsoft.EntityFrameworkCore;

namespace CRUD01.Service.Workout
{
    public class WorkoutService : IWorkoutService
    {
        private readonly IWorkoutRepository _repo;

        public WorkoutService(IWorkoutRepository repo)
        {
            _repo = repo;
        }
        

        public async Task<List<Models.Workout>> GetWorkoutsByID(int userid)
        {
            return await _repo.GetAllWorkoutOfUser(userid);
        }

        public async Task<Models.Workout> Create(Models.Workout Workout)
        {
            return await _repo.CreateWorkout(Workout);
        }

        public async Task<Models.Workout> UpdateWorkoutSet(Models.Workout updatedWorkout)
        {
            return await _repo.UpdateWorkout(updatedWorkout);
        } 
    }
}
