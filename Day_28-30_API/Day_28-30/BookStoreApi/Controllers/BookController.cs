using BookStoreApi.Database;
using BookStoreApi.Model;
using BookStoreApi.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BookStoreApi.Controllers
{
    [Route("/api")]
    public class BookController : Controller
    {
        IBookService _bookService;
        DbContext _dbContext;

        public BookController(IBookService bookService, DbContext dbContext)
        {
            _bookService = bookService;
            _dbContext = dbContext;
        }


        [HttpGet("books/")]
        public ActionResult<IEnumerable<Book>> GetBooks()
        {
            return Ok(_bookService.GetBooks());
        }

        [HttpGet("books/{Id:int}")]
        public ActionResult<Book> GetBook(int Id)
        {
            var res = _bookService.GetBook(Id);

            if(res is null)
            {
                return NotFound($"Book with id - {Id} not found");
            }

            return Ok(res);
        }
        [HttpPost("books/")]
        public ActionResult<IEnumerable<Book>> AddBook()
        {
            _bookService.AddBook();
            return Ok(_dbContext.Books);
        }
        
    }
}
