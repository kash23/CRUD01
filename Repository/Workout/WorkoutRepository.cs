using CRUD01.Context;
using Microsoft.EntityFrameworkCore;

namespace CRUD01.Repository.Workout
{
    public class WorkoutRepository : IWorkoutRepository
    {
        private readonly AppDbContext _context;

        public WorkoutRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<Models.Workout> CreateWorkout(Models.Workout Workout)
        {
            await _context.Workouts.AddAsync(Workout);
            await _context.SaveChangesAsync();
            return Workout;
        }
    }
}
