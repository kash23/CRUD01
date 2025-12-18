using CRUD01.Models;

namespace CRUD01.Repository.Workout
{
    public interface IWorkoutRepository
    {

        Task<Models.Workout> CreateWorkout(Models.Workout Workout);
    }
}
