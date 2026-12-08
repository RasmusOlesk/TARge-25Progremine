using Microsoft.AspNetCore.Http;

namespace TARge25Shop.Core.Dto
{
    public class LibaryDto
    {
        public Guid? Id { get; set; }
        public string Title { get; set; }
        public string? Author { get; set; }
        public int PublishedYear { get; set; }
        public string? IsAvailable { get; set; }

        public DateTime? CreatedAt { get; set; }
        public DateTime? ModifiedAt { get; set; }
    }
}
