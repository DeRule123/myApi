namespace myAPI.Data.Entity;

public class ToDo
{
    public int Id { get; set; }
    public required string Item { get; set; }

    public bool Completed { get; set ;}

}
