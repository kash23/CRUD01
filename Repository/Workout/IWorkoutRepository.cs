using CRUD01.Models;

namespace CRUD01.Repository.Workout
{
    public interface IWorkoutRepository
    {
        Task<List<Models.Workout>> GetWorkOut(int userid);
        Task<Models.Workout> CreateWorkout(Models.Workout Workout);

        Task<List<Models.Workout>> GetAllWorkoutOfUser(int userid);   
    }
}
