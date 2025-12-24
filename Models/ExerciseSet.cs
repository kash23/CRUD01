namespace CRUD01.Models
{
    public class ExerciseSet
    {
        public int Id { get; set; }

        public int WorkoutId { get; set; }     // FK
        public Workout Workout { get; set; } = null!;

        public int SetNumber { get; set; }
        public int Repetitions { get; set; }
        public string? Notes { get; set; }
    }
}
