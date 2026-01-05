using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Library.Context;
using Library.Models;
using Library.Dtos;

namespace Library.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly LibraryDbContext _context;

        public BooksController(LibraryDbContext context)
        {
            _context = context;
        }

        // GET: api/Books
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BookReadDto>>> GetBooks()
        {
            var books = await _context.Books.Select(b => new BookReadDto{
                Title = b.Title,
                PublicationYear = b.PublicationYear,
                AuthorName = b.Author!.Name,
            }).ToListAsync();

            return Ok(books);
        }

        // GET: api/Books/5
        [HttpGet("{id}")]
        public async Task<ActionResult<BookReadDto>> GetBook(int id)
        {
            var book = await _context.Books.Where(b => b.Id == id).Select(b => new BookReadDto
            {
                Title = b.Title,
                PublicationYear = b.PublicationYear,
                AuthorName = b.Author!.Name,
            }).FirstOrDefaultAsync();

            if (book == null)
            {
                return NotFound();
            }

            return book;
        }

        // PUT: api/Books/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutBook(int id, BookCreateDto b)
        {
            var book = await _context.Books.FirstOrDefaultAsync(b=>b.Id == id);

            if (book == null) 
            {
                return NotFound();
            }

            book.AuthorId = b.AuthorId;
            book.Title = b.Title;
            book.PublicationYear = b.PublicationYear;

            _context.Entry(book).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BookExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/Books
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<BookReadDto>> PostBook(BookCreateDto bo)
        {
            var book = new Book
            {
                Title = bo.Title,
                PublicationYear = bo.PublicationYear,
                AuthorId = bo.AuthorId,
            };

            _context.Books.Add(book);
            await _context.SaveChangesAsync();

            var bookBack = new BookReadDto
            {
                Title = book.Title,
                PublicationYear = book.PublicationYear,
            };

            return CreatedAtAction("GetBook", new { id = book.Id }, book);
        }

        // DELETE: api/Books/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
            {
                return NotFound();
            }

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool BookExists(int id)
        {
            return _context.Books.Any(e => e.Id == id);
        }
    }
}
