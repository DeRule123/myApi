using System.ComponentModel.DataAnnotations;

namespace myAPI.Data.Entity
{
    public class DiaryEntry
    {
        public int Id { get; set; }

        [Required]
        public string Entry { get; set; }

        [Required]
        public DateTime Date { get; set; }
    }
}