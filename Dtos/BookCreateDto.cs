using Library.Models;

namespace Library.Dtos
{
    public class BookCreateDto
    {
        public string Title { get; set; } = string.Empty;
        public int PublicationYear { get; set; }
        public int AuthorId { get; set; }
    }
}
