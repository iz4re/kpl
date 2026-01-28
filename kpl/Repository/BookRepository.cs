using System.Text.Json;
using kpl.Models;

namespace kpl.Repository
{
    public class BookRepository
    {
        private static BookRepository _instance;
        private List<Book> _books = new();
        private readonly string _filePath = "books.json";

        private BookRepository()
        {
            if (!File.Exists(_filePath))
            {
                File.WriteAllText(_filePath, "[]");
            }
            LoadBooks();
        }

        public static BookRepository GetInstance()
        {
            if (_instance == null)
            {
                _instance = new BookRepository();
            }
            return _instance;
        }

        private void LoadBooks()
        {
            string json = File.ReadAllText(_filePath);
            _books = JsonSerializer.Deserialize<List<Book>>(json) ?? new List<Book>();
        }

        private void SaveBooks()
        {
            string json = JsonSerializer.Serialize(_books);
            File.WriteAllText(_filePath, json);
        }

        public List<Book> GetAllBooks()
        {
            return _books;
        }

        public Book? GetBookById(int id)
        {
            return _books.FirstOrDefault(b => b.id == id);
        }

        public void AddBook(Book book)
        {
            _books.Add(book);
            SaveBooks();
        }

        public bool UpdateBook(int id, Book updatedBook)
        {
            var book = GetBookById(id);
            if (book == null) return false;
            book.Judul = updatedBook.Judul;
            book.Penulis = updatedBook.Penulis;
            book.TahunTerbit = updatedBook.TahunTerbit;
            book.Tersedia = updatedBook.Tersedia;
            SaveBooks();
            return true;
        }

        public bool DeleteBook(int id)
        {
            var book = GetBookById(id);
            if (book == null) return false;
            _books.Remove(book);
            SaveBooks();
            return true;
        }
    }
}
