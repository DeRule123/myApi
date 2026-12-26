using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using myAPI.Data;
using myAPI.Data.Entity;

namespace myAPI.API
{
    [ApiController]
    [Route("/home/[controller]")]
    public class DiaryController : ControllerBase
    {
        private readonly DataContext _context;

        public DiaryController(DataContext context)
        {
            _context = context;
        }

        [HttpGet("all")]
        public async Task<ActionResult<IEnumerable<DiaryEntry>>> GetAll()
        {
            try
            {
                var diaryEntries = await _context.DiaryEntries.ToListAsync();
                if (diaryEntries.Count == 0)
                    return NotFound("No Dairy entries found");

                return diaryEntries;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Encountered exception when trying to get all diary entries: {ex.Message}");
                return StatusCode(500, new { error = $"Internal server erorr due to the following exception: {ex.Message}"});
            }
        }

        [HttpGet("entry/{date}")]
        public async Task<ActionResult<string>> GetEntry(string date)
        {
            DateTime entryDate;
            if (!DateTime.TryParse(date, out entryDate))
            {
                return BadRequest(new { error = "Invalid date format"});
            }

            if (entryDate < DateTime.Now)
            {
                try
                {
                    var diaryEntry = await _context.DiaryEntries.FirstOrDefaultAsync(d => d.Date == entryDate);
                    if (diaryEntry == null)
                        return NotFound();

                    return diaryEntry.Entry;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Encountered and exception: {ex.Message}");
                    return StatusCode(500, new { error = $"Internal server error due to the following exception: {ex.Message}"});
                }
            }

            return BadRequest(new { error = "Date is in the future"});

        }

        [HttpPost("add")]
        public async Task<IActionResult> CreateDiaryEntry([FromBody] DiaryEntry diaryEntry)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                _context.DiaryEntries.Add(diaryEntry);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(DiaryEntry), new { id = diaryEntry.Id }, diaryEntry);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Unable to complete the request due to exception: {ex.Message}" });
            }
        }
    }
}