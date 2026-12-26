using System.Diagnostics.Tracing;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ActionConstraints;
using Microsoft.EntityFrameworkCore;
using myAPI.Data;
using myAPI.Data.Entity;

namespace myAPI.API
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
                if (workouts.Count == 0)
                    return NotFound();

                return workouts;
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Internal server error due to the following excpetion: {ex.Message}"});
            }
        }

        [HttpGet("{variant}/allExercises")]
        public async Task<ActionResult<IEnumerable<string>>> GetAllExercisesForVariant(string variant)
        {
            try
            {
                var allWorkoutsOfVaraint = await _context.Workouts.Where(w => w.Variant == variant).ToListAsync();
                if (allWorkoutsOfVaraint.Count == 0)
                    return NotFound();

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
                return StatusCode(500, new { error = $"Internal server error due to the following exception: {ex.Message}"});
            }
        }

        [HttpGet("{id}/exercises")]
        public async Task<ActionResult<IEnumerable<string>>> GetAllExercisesForWorkout(int id)
        {
            try
            {
                var workout = await _context.Workouts.FirstOrDefaultAsync(w => w.Id == id);
                if (workout == null)
                    return NotFound();

                return workout.Exercises;
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Internal server error due to the following exception: {ex.Message}"});
            }
        }

        [HttpGet("{id}/variant")]
        public async Task<ActionResult<string>> GetWorkoutVariantForId(int id)
        {
            try
            {
                var workout = await _context.Workouts.FirstOrDefaultAsync(w => w.Id == id);
                if (workout == null)
                    return NotFound();

                return workout.Variant;
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Internal server error due to the following exception: {ex.Message}"});
            }
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddWorkout([FromBody] Workout workout)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest();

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