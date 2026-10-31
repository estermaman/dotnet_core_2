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
    _bookService.AddBook(newBook);

    return Ok("הספר נוסף בהצלחה למערכת");
}
}