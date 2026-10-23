using System.Collections.Generic;

namespace myAPI.Data.Entity
{
    public class Workout
    {
        public int Id { get; set; }
        public required string Variant { get; set; }

        public List<string> Exercises { get; set; } = new List<string>();

    }
}