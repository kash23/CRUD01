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

        public async Task<List<Models.Workout>> GetAllWorkoutOfUser(int userId)
        {
            var result =
                        from m in _context.Workouts
                        join e in _context.ExerciseSets
                            on m.Id equals e.WorkoutId into gj
                        from e in gj.DefaultIfEmpty()
                        where m.UserId == 3
                        select new
                        {
                            Workout = m,
                            ExerciseSet = e
                        };
            return await _context.Workouts.Where(w => w.UserId == userId).ToListAsync();
        }

        public async Task<List<Models.Workout>> GetWorkOut(int userId)
        {
            return await _context.Workouts.Where(w => w.UserId == userId).ToListAsync();
        }
        public async Task<Models.Workout> CreateWorkout(Models.Workout Workout)
        {
            await _context.Workouts.AddAsync(Workout);
            foreach(var set in Workout.Sets)
            {
                await _context.ExerciseSets.AddAsync(set);
            }
            await _context.SaveChangesAsync();
            return Workout;
        }
    }
}
