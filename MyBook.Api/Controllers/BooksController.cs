using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyBook.Api.Data;
using MyBook.Api.Models;

namespace MyBook.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BooksController(MyBookAPIContext context) : ControllerBase
{
    private readonly MyBookAPIContext _context = context;

    [HttpGet]
    public async Task<ActionResult<List<Book>>> GetBooks()
    {
        var books = await _context.Books.ToListAsync();
        return Ok(books);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Book>> GetBookById(int id)
    {

        var book = await _context.Books.FindAsync(id);
        if (book == null) return NotFound();

        return Ok(book);
    }

    [HttpPost]
    public async Task<ActionResult<Book>> AddBook(Book newBook)
    {
        if (newBook == null) return BadRequest();

        _context.Books.Add(newBook);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetBookById), new { id = newBook.Id }, newBook);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<Book>> UpdateBook(int id, Book updateBook)
    {
        var book = await _context.Books.FindAsync(id);
        if (book == null) return NotFound();

        book.Id = updateBook.Id;
        book.Title = updateBook.Title;
        book.Author = updateBook.Author;
        book.YearPublished = updateBook.YearPublished;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBook(int id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book == null) return NotFound();

        _context.Books.Remove(book);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
