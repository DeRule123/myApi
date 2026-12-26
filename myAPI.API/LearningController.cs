using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using myAPI.Data;
using myAPI.Data.Entity;

namespace myAPI.API
{
    [ApiController]
    [Route("/home[controller]")]
    public class LearningController : ControllerBase
    {
        private readonly DataContext _context;

        public LearningController(DataContext context)
        {
            _context = context;
        }

        [HttpGet("all")]
        public async Task<ActionResult<IEnumerable<Learning>>> GetAll()
        {
            try
            {
                var learningItems = await _context.Learnings.ToListAsync();
                if (learningItems.Count == 0)
                    return NotFound();

                return learningItems;
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Internal server error due to the following exception: {ex.Message}"});
            }
        }

        [HttpGet("{subject}/days")]
        public async Task<ActionResult<IEnumerable<string>>> GetDaysForSubject(string subject)
        {
            try
            {
                var learningForSubject = await _context.Learnings.Where(l => l.Subjects.Contains(subject)).ToListAsync();
                if (learningForSubject.Count == 0)
                    return NotFound();

                var days = new List<string>();

                if (learningForSubject.Count == 1)
                {
                    days.Add(learningForSubject[0].Day);
                    return days;
                }
                
                days = learningForSubject.Select(l => l.Day).ToList();
                return days;
                
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Internal server error due to the following exception: {ex.Message}"});
            }
        }

        [HttpGet("{day}/subjects")]
        public async Task<ActionResult<IEnumerable<string>>> GetSubjectsForDay(string day)
        {
            try
            {
                var subjectsOnDay = await _context.Learnings.Where(l => l.Day == day).SelectMany(l => l.Subjects).ToListAsync();
                if (subjectsOnDay.Count == 0)
                    return NotFound();

                return subjectsOnDay;
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Internal server erorr due to the following exception: {ex.Message}"});
            }
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddLearningItem([FromBody] Learning learning)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var learningInDB = await _context.Learnings.FirstOrDefaultAsync(l => l.Day == learning.Day);
                if (learningInDB != null)
                    return StatusCode(417, new { error = "A learing item with that day already exist, update the subjects for that instead of adding new"});

                else
                {
                    _context.Learnings.Add(learning);
                    await _context.SaveChangesAsync();
                    return CreatedAtAction(nameof(Learning), new { id = learning.Id }, learning);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Unable to complete request due to exception: {ex.Message}"});
            }
        }

        [HttpPut("add/{day}/{subject}")]
        public async Task<IActionResult> AddSubjectForDay(string day, string subject)
        {
            try
            {
                var learning = await _context.Learnings.FirstOrDefaultAsync(l => l.Day == day);
                if (learning == null)
                    return BadRequest();

                if (learning.Subjects.Contains(subject))
                    return StatusCode(417, new { error = "That subject is already in that learning entry" });

                learning.Subjects.Add(subject);
                await _context.SaveChangesAsync();
                return Ok(new { message = $"subject added for learning on day {day}" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Unable to perform request: {ex.Message}"});
            }
        }

        [HttpDelete("remove/{subject}/{day}")]
        public async Task<IActionResult> RemoveSubjectForDay(string subject, string day)
        {
            try
            {
                var learning = await _context.Learnings.FirstOrDefaultAsync(l => l.Day == day && l.Subjects.Contains(subject));
                if (learning == null)
                    return BadRequest();

                learning.Subjects.Remove(subject);
                await _context.SaveChangesAsync();
                return Ok( new { message = $"Successfully removed subject {subject} for day {day}"});
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Unable to perform request due to the following exception: {ex.Message}"});
            }
        }
    }
}