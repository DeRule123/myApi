using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using myAPI.Data;
using myAPI.Data.Entity;

namespace myAPI.API
{
    [ApiController]
    [Route("home/[controller]")]
    public class WorkoutRoutineController : ControllerBase
    {
        private readonly DataContext _context;

        public WorkoutRoutineController(DataContext context)
        {
            _context = context;
        }

        [HttpGet("all")]
        public async Task<ActionResult<IEnumerable<WorkoutRoutine>>> GetAll()
        {
            try
            {
                var workoutRoutines = await _context.WorkoutRoutines.ToListAsync();
                if (workoutRoutines == null)
                    return new List<WorkoutRoutine>();

                return workoutRoutines;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Encoutnered exception when getting all workout routines: {ex.Message}");
                return new List<WorkoutRoutine>();
            }
        }

        [HttpGet("{day}/workout")]
        public async Task<IActionResult> GetWorkoutIdForDay(string day)
        {
            try
            {
                var workoutRoutine = await _context.WorkoutRoutines.FirstOrDefaultAsync(wr => wr.Day == day);
                if (workoutRoutine == null)
                    return NotFound($"Not workout routine for day: {day}");

                return Ok(new { message = $"Workout id for day {day} is {workoutRoutine.WorkoutId}" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Unable to complete request due to exception: {ex.Message}" });
            }
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddNewWorkoutRoutine([FromBody] WorkoutRoutine workoutRoutine)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest();

                var workoutRoutineInDB = await _context.WorkoutRoutines.FirstOrDefaultAsync(wr => wr.Day == workoutRoutine.Day);
                if (workoutRoutineInDB != null)
                    return StatusCode(417, new { error = "Workout routine already exists"});

                _context.WorkoutRoutines.Add(workoutRoutine);
                await _context.SaveChangesAsync();
                return CreatedAtAction(nameof(WorkoutRoutine), new { id = workoutRoutine.Id }, workoutRoutine);
            }
            catch(Exception ex)
            {
                return StatusCode(500, new { error = $"Unable to complete request due to exception: {ex.Message}" });
            }
        }

        [HttpPut("update/{day}/{workoutId}")]
        public async Task<IActionResult> UpdateWorkoutRoutine(string day, int workoutId)
        {
            try
            {
                var workoutRoutine = await _context.WorkoutRoutines.FirstOrDefaultAsync(wr => wr.Day == day);
                if (workoutRoutine == null)
                    return NotFound($"No workout routine for that day");

                var validWorkout = await _context.Workouts.FindAsync(workoutId);
                if (validWorkout == null)
                    return NotFound($"No workout for that workout id");

                workoutRoutine.WorkoutId = workoutId;
                await _context.SaveChangesAsync();
                return Ok(new { message = $"Updated workout for the routine on day {day}" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Unable to complete request due to an exception: {ex.Message}" });
            }
        }

        [HttpPut("{id}/{day}/update")]
        public async Task<IActionResult> ChangeDayOfWorkoutRoutine(int id, string day)
        {
            try
            {
                var workoutRoutine = await _context.WorkoutRoutines.FindAsync(id);
                if (workoutRoutine == null)
                    return NotFound($"Not workout routine for id {id} found");

                workoutRoutine.Day = day;
                await _context.SaveChangesAsync();
                return Ok(new { message = $"Changed the day for workout routine {id}"});
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Unable to complete request due to exception: {ex.Message}" });
            }
        }

        [HttpDelete("deleteRoutine/{id}")]
        public async Task<IActionResult> DeleteWorkoutRoutine(int id)
        {
            try
            {
                var workoutRoutine = await _context.WorkoutRoutines.FindAsync(id);
                if (workoutRoutine == null)
                    return NotFound($"Workout routine with id {id} not found");

                _context.WorkoutRoutines.Remove(workoutRoutine);
                await _context.SaveChangesAsync();
                return Ok(new { message = "Workout routine deleted" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Unable to complete request due to exception: {ex.Message}" });
            }
        }

    }
}