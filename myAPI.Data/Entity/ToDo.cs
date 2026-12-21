using System.ComponentModel.DataAnnotations;
namespace myAPI.Data.Entity;

public class ToDo
{
    public int Id { get; set; }

    [Required]
    public string Item { get; set; }

    [Required]
    public bool Completed { get; set ;}

}
