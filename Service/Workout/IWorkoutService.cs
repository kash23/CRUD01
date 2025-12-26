namespace CRUD01.Service.Workout
{
    public interface IWorkoutService
    {
        Task<List<Models.Workout>> GetWorkoutsByID(int userid);

        Task<Models.Workout> Create(Models.Workout Workout);

        Task<Models.Workout> UpdateWorkoutSet(Models.Workout updatedWorkout);
    }
}
