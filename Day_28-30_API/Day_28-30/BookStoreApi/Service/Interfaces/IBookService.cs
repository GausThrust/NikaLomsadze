using BookStoreApi.Model;

namespace BookStoreApi.Service.Interfaces
{
    public interface IBookService
    {
        public IEnumerable<Book> GetBooks();
        public Book? GetBook(int id);
        public void AddBook();
    }
}
