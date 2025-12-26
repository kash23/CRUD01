using CRUD01.Models;

namespace CRUD01.Repository.Workout
{
    public interface IWorkoutRepository
    { 
        Task<Models.Workout> CreateWorkout(Models.Workout Workout);

        Task<List<Models.Workout>> GetAllWorkoutOfUser(int userid);

        Task<Models.Workout> UpdateWorkout(Models.Workout updatedWorkout);
    }
}
