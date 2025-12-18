namespace CRUD01.Service.Workout
{
    public interface IWorkoutService
    {

        Task<Models.Workout> Create(Models.Workout Workout);
    }
}
