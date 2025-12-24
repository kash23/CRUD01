using CRUD01.Models;
using Microsoft.EntityFrameworkCore;

namespace CRUD01.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
        {

        }


        public DbSet<User> Users { get; set; }

        public DbSet<Workout> Workouts { get; set; }

        public DbSet<ExerciseSet> ExerciseSets { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ExerciseSet>()
                .HasOne(es => es.Workout)
                .WithMany(w => w.Sets)
                .HasForeignKey(es => es.WorkoutId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
