namespace CRUD01.Models
{
    public class Workout
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public int DurationMinutes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public int UserId { get; set; } 

        public List<ExerciseSet> Sets { get; set; } = new();
    }
}
