using System.Text.Json.Serialization;

namespace CRUD01.Models
{
    public class ExerciseSet
    {
        public int Id { get; set; }
        public int WorkoutId { get; set; }

        [JsonIgnore]  
        public virtual Workout? Workout { get; set; }
        public int SetNumber { get; set; }
        public int Repetitions { get; set; }
        public string? Notes { get; set; }
    }
}