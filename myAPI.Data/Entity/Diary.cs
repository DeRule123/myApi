namespace myAPI.Data.Entry
{
    public class Diary
    {
        public int Id { get; set; }
        public required string Item { get; set; }

        public required string Date { get; set; }
    }
}