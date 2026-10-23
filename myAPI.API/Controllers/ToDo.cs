using Microsoft.AspNetCore.Mvc;

namespace myAPI.API
{
    [ApiController]
    [Route("/home/[controller]")]
    public class ToDoController : ControllerBase
    {
        //[HttpGet("all")]
        //method to get the list of items to do. Need a bool for completed

        //[HttpGet("remaining")]
        //method to get the items not completed

        //[HttpGet("completed")]
        //method to get all the items completed

        //[HttpDelete("finish/[id]")]
        //remove a completed item from the list to finish the process

        //[HttpDelete("all")]
        //method to complete finish all completed items

        //[HttpPost("add")]
        //Add a new item for the to do list

    }
}