using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using myAPI.Data;
using myAPI.Data.Entity;

namespace myAPI.API
{
    [ApiController]
    [Route("/home/[controller]")]
    public class ToDoController : ControllerBase
    {

        private readonly DataContext _context;
        private readonly ToDoControllerHelper _helper;

        public ToDoController(DataContext context)
        {
            _context = context;
            _helper = new ToDoControllerHelper(_context);
        }

        [HttpGet("all")]
        public async Task<ActionResult<IEnumerable<ToDo>>> GetAll()
        {
            try
            {
                var toDos = await _context.ToDos.ToListAsync();
                if (toDos == null || toDos.Count == 0)
                    return new List<ToDo>();

                return toDos;
            }

            catch (Exception ex)
            {
                Console.WriteLine($"Exception in getting all ToDos {ex}");
                return new List<ToDo>();
            }
        }

        [HttpGet("remaining")]
        public async Task<ActionResult<IEnumerable<ToDo>>> GetAllRemaining()
        {
            try
            {
                var remainingToDos = await _helper.GetAllRemainingOrCompleted(false);

                if (remainingToDos == null)
                {
                    return new List<ToDo>();
                }

                return remainingToDos;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error when trying to get all remaining ToDos: {ex.Message}");

                return new List<ToDo>();
            }
        }

        [HttpGet("completed")]
        public async Task<ActionResult<IEnumerable<ToDo>>> GetAllCompleted()
        {
            try
            {
                var completedToDos = await _helper.GetAllRemainingOrCompleted(true);

                if (completedToDos == null)
                    return new List<ToDo>();

                return completedToDos;   
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error when trying to get all completed ToDos: {ex.Message}");
                return new List<ToDo>();
            }
        }

        [HttpPost("add")]
        public async Task<IActionResult> CreateToDo([FromBody] ToDo toDo)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var toDoInDB = await _context.ToDos.FirstOrDefaultAsync(t => t.Item == toDo.Item);
                if (toDoInDB != null)
                    return StatusCode(417, new { error = "That to do item already exists in the db"});

                _context.ToDos.Add(toDo);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(ToDo), new { id = toDo.Id }, toDo);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Unable to complete request due to exception: {ex.Message}"});
            }
        }

        [HttpPut("{id}/complete")]
        public async Task<IActionResult> MarkToDoAsCompleted(int id)
        {
            int statusCode = await _helper.SetCompletionPropertyOfToDo(id, true);

            if (statusCode == 201)
                return Ok(new {message = "Marked to do item as completed"});

            if (statusCode == 404)
                return NotFound( new { error = "To do item does not exist"});

            else if (statusCode == 417)
                return StatusCode(417, new { error = "To do item is already set to complete"});

            else
                return StatusCode(500, new { error = "Unable to complete request"});
        }

        [HttpPut("{id}/uncomplete")]
        public async Task<IActionResult> MarkToDoAsUncomplete(int id)
        {
            int statusCode = await _helper.SetCompletionPropertyOfToDo(id, false);

            if (statusCode == 201)
                return Ok(new {message = "Marked to do item as not completed"});

            if (statusCode == 404)
                return NotFound(new { error = "To do item does not exist"});

            else if (statusCode == 417)
                return StatusCode(417, new { error = "To do item is already set to not complete"});

            else
                return StatusCode(500, new { error = "Unable to complete request"});
        }

        [HttpDelete("{id}/finish")]
        public async Task<IActionResult> DeleteToDo(int id)
        {
            try
            {
                var toDo = await _context.ToDos.FindAsync(id);

                if (toDo == null)
                    return NotFound($"To do with ID {id} not found");

                if (toDo.Completed == true)
                {
                    _context.ToDos.Remove(toDo);
                    await _context.SaveChangesAsync();
                }
                return Ok( new { message = $"To do with ID {id} deleted" } );
            }

            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"An error occured when trying to delete the to do from the list: {ex.Message}"});
            }
        }

        

        [HttpDelete("all/finish")]
        public async Task<IActionResult> DeleteAllCompleted()
        {
            try
            {
                var completedToDos = await _helper.GetAllRemainingOrCompleted(true);
                if (completedToDos != null)
                {
                    var taretCount = completedToDos.Value?.Count();
                    var deletedCount = await _context.Database.ExecuteSqlRawAsync(
                        "DELETE FROM ToDos WHERE completed = {0}", true
                    );

                    if (deletedCount == taretCount)
                        return Ok(new { message = "All completed items successfuly deleted"});

                    return StatusCode(409, new { error = $"Attempted to delete all completed items but there was a mismatch"});
                }

                return StatusCode(500, new {error = "Unable to complete the process due to a null exception"});
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"The server encountered an exception with the request: {ex.Message}"});
            }
        }

    }

    internal class ToDoControllerHelper
    {
        private readonly DataContext _context;
        public ToDoControllerHelper(DataContext context)
        {
            _context = context;
        }

        public async Task<ActionResult<IEnumerable<ToDo>>> GetAllRemainingOrCompleted(bool completed)
        {
            var remainingOrCompletedTodos = await _context.ToDos.Where(t => t.Completed == completed).ToListAsync();

            if (remainingOrCompletedTodos == null)
                return new List<ToDo>();

            else
            {
                return remainingOrCompletedTodos;
            }
        }

        public async Task<int> SetCompletionPropertyOfToDo(int id, bool completed)
        {
            try
            {
                var toDo = await _context.ToDos.FindAsync(id);

                if (toDo == null)
                    return 404;

                if (toDo.Completed != completed)
                {
                    toDo.Completed = completed;
                    await _context.SaveChangesAsync();

                    return 200;
                }
                return 417;
            }

            catch (Exception ex)
            {
                return 500;
            }
        }
    }
}