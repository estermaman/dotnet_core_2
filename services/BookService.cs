using LibrarySystem.Models;
using System.Text.Json;

namespace LibrarySystem.Services
{
    public class BookService : IBookService
    {
        private readonly string _filePath;
        private readonly JsonSerializerOptions _jsonOptions = new() { WriteIndented = true };

        public BookService(IWebHostEnvironment environment)
        {
            _filePath = Path.Combine(environment.ContentRootPath, "books.json");
        }

        public List<Book> GetAllBooks()
        {
            return ReadBooks();
        }

        public bool AddBook(Book book)
        {
            var books = ReadBooks();
            if (books.Any(existingBook => existingBook.Id == book.Id))
            {
                return false;
            }

            books.Add(book);
            WriteBooks(books);
            return true;
        }

        public Book? UpdateBook(int id, Book updatedBook)
        {
            var books = ReadBooks();
            var book = books.FirstOrDefault(existingBook => existingBook.Id == id);
            if (book is null)
            {
                return null;
            }

            book.Title = updatedBook.Title;
            book.Author = updatedBook.Author;
            WriteBooks(books);
            return book;
        }

        public bool DeleteBook(int id)
        {
            var books = ReadBooks();
            var book = books.FirstOrDefault(existingBook => existingBook.Id == id);
            if (book is null)
            {
                return false;
            }

            books.Remove(book);
            WriteBooks(books);
            return true;
        }

        private List<Book> ReadBooks()
        {
            var json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<Book>>(json)
                ?? throw new InvalidDataException("The books.json file must contain a JSON array.");
        }

        private void WriteBooks(List<Book> books)
        {
            var json = JsonSerializer.Serialize(books, _jsonOptions);
            File.WriteAllText(_filePath, json);
        }
    }
}