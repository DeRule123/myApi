using myAPI.Data.Entity;
using Microsoft.EntityFrameworkCore;

namespace myAPI.Data
{
    public class DataContext : DbContext
    {
        public DataContext()
        {
            
        }

        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {
            
        }

        public DbSet<DiaryEntry> DiaryEntries { get; set; }
        public DbSet<Learning> Learnings { get; set; }
        public DbSet<ToDo> ToDos { get; set; }
        public DbSet<Workout> Workouts { get; set; }
        public DbSet<WorkoutRoutine> WorkoutRoutines { get; set; }
    }
}