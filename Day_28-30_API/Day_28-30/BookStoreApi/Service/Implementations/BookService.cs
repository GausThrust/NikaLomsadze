using BookStoreApi.Database;
using BookStoreApi.Model;
using BookStoreApi.Service.Interfaces;

namespace BookStoreApi.Service.Implementations
{
    public class BookService : IBookService
    {
        DbContext _context;

        public BookService(DbContext context)
        {
            _context = context;
        }

        public void AddBook()
        {
            var book = new Book() { Author = " Lasha", Id = DbContext.Id, Title = $"C# basics vol: {DbContext.Id}", YearPublished = 2019 };
            var b = _context.Books.ToList();
            b.Add(book);
            _context.Books = b.AsEnumerable();
            DbContext.Id++;
        }

        public Book? GetBook(int id)
        {
            var book = _context.Books.FirstOrDefault(x => x.Id == id);
            return book;
        }

        public IEnumerable<Book> GetBooks()
        {
            return _context.Books;
        }
    }
}
