namespace myAPI.Data.Entity
{
    public class WorkoutRoutine
    {
        public int Id { get; set; }
        public required string Day { get; set ; }
        public int WorkoutId { get; set; }

        public Workout Workout { get; set; }

    }
}