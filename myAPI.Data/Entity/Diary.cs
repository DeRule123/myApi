namespace myAPI.Data.Entity
{
    public class DiaryEntry
    {
        public int Id { get; set; }
        public required string Entry { get; set; }

        public required DateTime Date { get; set; }
    }
}