using LibrarySystem.Models;

namespace LibrarySystem.Services
{
    
    public class BookService : IBookService
    {
        private readonly List<Book> _books = new List<Book>
        {
            new Book { Id = 1, Title = "לחיות וחצי", Author =" רותי קפלר" },
            new Book { Id = 2, Title = "הקיר הרביעי", Author =" דבורי רנד" }
        };

        public List<Book> GetAllBooks()
        {
            return _books;
        }

        public void AddBook(Book book)
        {
            if (book != null)
            {
                _books.Add(book);
            }
        }
    }
}