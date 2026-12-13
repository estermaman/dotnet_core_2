using Microsoft.AspNetCore.Mvc;
using LibrarySystem.Services;
using LibrarySystem.Models;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly IBookService _bookService;

    
    public BooksController(IBookService bookService)
    {
        _bookService = bookService;
    }

    [HttpGet]
    public IActionResult GetBooks()
    {
        var books = _bookService.GetAllBooks();
        return Ok(books);
    }

    [HttpPost]
    public IActionResult AddBook([FromBody] Book newBook)
    {
        if (newBook == null)
        {
            return BadRequest("נתוני הספר שגויים");
        }

        if (!_bookService.AddBook(newBook))
        {
            return Conflict("כבר קיים ספר עם מזהה זה.");
        }

        return Ok("הספר נוסף בהצלחה למערכת");
    }

    [HttpPut("{id:int}")]
    public IActionResult UpdateBook(int id, [FromBody] Book updatedBook)
    {
        if (updatedBook == null)
        {
            return BadRequest("נתוני הספר שגויים");
        }

        var book = _bookService.UpdateBook(id, updatedBook);
        return book is null ? NotFound() : Ok(book);
    }

    [HttpDelete("{id:int}")]
    public IActionResult DeleteBook(int id)
    {
        return _bookService.DeleteBook(id) ? NoContent() : NotFound();
    }
}