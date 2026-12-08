namespace TARge25Shop.Models.Libary
{
    public class LibaryIndexViewModel
    {
        public Guid? Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; } = string.Empty;
        public int PublishedYear { get; set; }
        public string IsAvailable { get; set; } = string.Empty;

        public DateTime? CreatedAt { get; set; }
        public DateTime? ModifiedAt { get; set; }
    }
}
