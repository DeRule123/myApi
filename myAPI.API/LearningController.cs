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
                if (learningItems == null)
                    return new List<Learning>();

                return learningItems;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Encountered exception when trying to get subjects for learning: {ex.Message}");
                return new List<Learning>();
            }
        }

        [HttpGet("{subject}/days")]
        public async Task<List<string>> GetDaysForSubject(string subject)
        {
            try
            {
                var learningForSubject = await _context.Learnings.Where(l => l.Subjects.Contains(subject)).ToListAsync();
                if (learningForSubject == null || learningForSubject.Count == 0)
                    return new List<string>();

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
                return new List<string> { ex.Message };
            }
        }

        [HttpGet("{day}/subjects")]
        public async Task<List<string>> GetSubjectsForDay(string day)
        {
            try
            {
                var subjectsOnDay = await _context.Learnings.Where(l => l.Day == day).SelectMany(l => l.Subjects).ToListAsync();
                if (subjectsOnDay == null || subjectsOnDay.Count == 0)
                    return new List<string>();

                return subjectsOnDay;
            }
            catch (Exception ex)
            {
                return new List<string> { ex.Message };
            }
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddLearningItem([FromBody] Learning learning)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest();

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

    }
}