namespace myAPI.Data.Entity
{
    public class DiaryEntry
    {
        public int Id { get; set; }
        public required string Item { get; set; }

        public required string Date { get; set; }
    }
}