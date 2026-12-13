    using LibrarySystem.Models;

namespace LibrarySystem.Services
{
    public interface IBookService
    {
        List<Book> GetAllBooks();
        bool AddBook(Book book);
        Book? UpdateBook(int id, Book updatedBook);
        bool DeleteBook(int id);
    }
}