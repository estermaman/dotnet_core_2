    using LibrarySystem.Models;

namespace LibrarySystem.Services
{
    public interface IBookService
    {
        List<Book> GetAllBooks();
        void AddBook(Book bookTitle);
    }
}