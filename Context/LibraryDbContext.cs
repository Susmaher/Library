using Microsoft.EntityFrameworkCore;

namespace Library.Context
{
    public class LibraryDbContext : DbContext
    {
        public LibraryDbContext(DbContextOptions options) : base(options)
        {
        }
    }
}
