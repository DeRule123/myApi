using System.Collections.Generic;
namespace myAPI.Data.Entity
{
    public class Learning
    {
        public int Id { get; set; }

        public required string Day { get; set; }

        public List<string> Subjects { get; set; } = new List<string>();
    }
}