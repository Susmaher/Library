using Library.Models;

namespace Library.Dtos
{
    public class AuthorReadDto
    {
        public string Name { get; set; } = string.Empty;
        public DateTime? BirthDate { get; set; }
        public ICollection<Book>? Books { get; set; }
    }
}
