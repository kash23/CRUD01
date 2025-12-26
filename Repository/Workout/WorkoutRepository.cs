using CRUD01.Context;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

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
            var query =
                        from m in _context.Workouts
                        join e in _context.ExerciseSets
                            on m.Id equals e.WorkoutId into gj
                        from e in gj.DefaultIfEmpty()
                        where m.UserId == userId
                        select new
                        {
                            Workout = m,
                            ExerciseSet = e
                        };

            var results = await query.ToListAsync();

            return results
            .GroupBy(x => x.Workout.Id)
            .Select(g =>
            {
                var workout = g.First().Workout; 
                workout.Sets = g.Select(x => x.ExerciseSet).Where(e => e != null).ToList();
                return workout;
            })
            .ToList();
        }

        public async Task<Models.Workout> CreateWorkout(Models.Workout Workout)
        {
            await _context.Workouts.AddAsync(Workout);

            await _context.SaveChangesAsync();
            return Workout;
        }

        public async Task<Models.Workout> UpdateWorkout(Models.Workout updatedWorkout)
        {
            var existingWorkout = await _context.Workouts
                .Include(w => w.Sets)
                .FirstOrDefaultAsync(w => w.Id == updatedWorkout.Id);

            if (existingWorkout == null) return null;

            
            _context.Entry(existingWorkout).CurrentValues.SetValues(updatedWorkout);

            // Sync Child Sets:
            // 1. Delete sets that are no longer in the updated list
            foreach (var existingSet in existingWorkout.Sets.ToList())
            {
                if (!updatedWorkout.Sets.Any(s => s.Id == existingSet.Id))
                    _context.ExerciseSets.Remove(existingSet);
            }

            // 2. Update existing sets or Add new ones
            foreach (var updatedSet in updatedWorkout.Sets)
            {
                var existingSet = existingWorkout.Sets.FirstOrDefault(s => s.Id == updatedSet.Id);
                if (existingSet != null)
                    _context.Entry(existingSet).CurrentValues.SetValues(updatedSet); // Update
                else
                    existingWorkout.Sets.Add(updatedSet); // Add new
            }

            await _context.SaveChangesAsync();
            return existingWorkout;
        }
    }
}
