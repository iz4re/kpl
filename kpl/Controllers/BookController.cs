using Microsoft.AspNetCore.Mvc;
using kpl.Models;
using kpl.Repository;

namespace kpl.Controllers
{
    [ApiController]
    [Route("api/books")]
    public class BookController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAllBooks() => Ok(BookRepository.GetInstance().GetAllBooks());

        [HttpGet("{id}")]
        public IActionResult GetBookById(int id)
        {
            var book = BookRepository.GetInstance().GetBookById(id);
            return book == null ? NotFound() : Ok(book);
        }

        [HttpPost]
        public IActionResult Create(Book book)
        {
            BookRepository.GetInstance().AddBook(book);
            return CreatedAtAction(nameof(GetBookById), new { id = book.id }, book);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, Book book)
        {
            return BookRepository.GetInstance().UpdateBook(id, book) ? NoContent() : NotFound();
  
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteBook(int id)
        {
            return BookRepository.GetInstance().DeleteBook(id) ? NoContent() : NotFound();
        }
    }
}
