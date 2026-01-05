using Library.Models;

namespace Library.Dtos
{
    public class BookReadDto
    {
        public string Title { get; set; } = string.Empty;
        public int PublicationYear { get; set; }
        public string? AuthorName { get; set; }
    }
}
