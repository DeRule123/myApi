using System.Diagnostics.Tracing;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ActionConstraints;
using Microsoft.EntityFrameworkCore;
using myAPI.Data;
using myAPI.Data.Entity;

namespace myAPI.API.Controllers
{
    [ApiController]
    [Route("home/[controller]")]
    public class WorkoutController : ControllerBase
    {
        private readonly DataContext _context;

        public WorkoutController(DataContext context)
        {
            _context = context;
        }

        [HttpGet("all")]
        public async Task<ActionResult<IEnumerable<Workout>>> GetAllWorkouts()
        {
            try
            {
                var workouts = await _context.Workouts.ToListAsync();
                if (workouts == null || workouts.Count == 0)
                    return new List<Workout>();

                return workouts;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Encountered exception when trying to get all workouts: {ex.Message}");
                return new List<Workout>();
            }
        }

        [HttpGet("{variant}/allExercises")]
        public async Task<ActionResult<IEnumerable<string>>> GetAllExcersiesForVariant(string variant)
        {
            try
            {
                var allWorkoutsOfVaraint = await _context.Workouts.Where(w => w.Variant == variant).ToListAsync();
                if (allWorkoutsOfVaraint == null || allWorkoutsOfVaraint.Count == 0)
                    return new List<string>();

                List<string> allExercises = new List<string>();

                if (allWorkoutsOfVaraint.Count == 1)
                {
                    allExercises = allWorkoutsOfVaraint[0].Exercises;
                    return allExercises;
                }
                allExercises = allWorkoutsOfVaraint.SelectMany(w => w.Exercises).ToList();
                return allExercises;
            }
            catch (Exception ex)
            {
                return new List<string> { ex.Message };
            }
        }

        [HttpGet("{id}/exercises")]
        public async Task<ActionResult<IEnumerable<string>>> GetAllExercisesForWorkout(int id)
        {
            try
            {
                var workout = await _context.Workouts.FirstOrDefaultAsync(w => w.Id == id);
                if (workout == null)
                    return new List<string>();

                return workout.Exercises;
            }
            catch (Exception ex)
            {
                return new List<string> { ex.Message };
            }
        }

        [HttpGet("{id}/variant")]
        public async Task<ActionResult<string>> GetWorkoutVariantForId(int id)
        {
            try
            {
                var workout = await _context.Workouts.FirstOrDefaultAsync(w => w.Id == id);
                if (workout == null)
                    return string.Empty;

                return workout.Variant;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        [HttpPost("workout/add")]
        public async Task<IActionResult> AddWorkout([FromBody] Workout workout)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest();

                var workoutDBEntry = await _context.Workouts.FirstOrDefaultAsync(w => w.Id == workout.Id);
                if (workoutDBEntry != null)
                    return StatusCode(417, new { error = "A workout with that Id already exists"});

                _context.Workouts.Add(workout);
                await _context.SaveChangesAsync();
                return CreatedAtAction(nameof(Workout), new { id = workout.Id }, workout);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Unable to complete request due to exception: {ex.Message}"});
            }
        }

        [HttpPut("{id}/{exercise}/add")]
        public async Task<IActionResult> AddExerciseForWorkout(int id, string exercise)
        {
            try
            {
                var workoutDBEntry = await _context.Workouts.FindAsync(id);
                if (workoutDBEntry == null)
                    return NotFound($"workout with id {id} not found");

                workoutDBEntry.Exercises.Add(exercise);
                await _context.SaveChangesAsync();
                return Ok(new { message = $"{exercise} added to workout"});
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Unable to complete request due to exception: {ex.Message}"});
            }
        }

        [HttpDelete("{id}/{exercise}/remove")]
        public async Task<IActionResult> DeleteExerciseFromWorkout(int id, string exercise)
        {
            try
            {
                var workoutDBEntry = await _context.Workouts.FindAsync(id);
                if (workoutDBEntry == null)
                    return NotFound($"Workout with id {id} not found");

                if (!workoutDBEntry.Exercises.Contains(exercise))
                    return StatusCode(417, new { error = "That workout does not contain that exercise" });

                workoutDBEntry.Exercises.Remove(exercise);
                await _context.SaveChangesAsync();
                return Ok(new { message = $"{exercise} removed from the workout"});
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Unable to complete request due to exception: {ex.Message}" });
            }
        }

        [HttpDelete("{id}/delete")]
        public async Task<IActionResult> DeleteWorkout(int id)
        {
            try
            {
                var workoutDBEntry = await _context.Workouts.FindAsync(id);
                if (workoutDBEntry == null)
                    return NotFound($"Workout with id {id} not found");

                _context.Workouts.Remove(workoutDBEntry);
                await _context.SaveChangesAsync();
                return Ok(new { message = "workout deleted"});
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Unable to complete request due to exception: {ex.Message}" });
            }
        }
    }
}