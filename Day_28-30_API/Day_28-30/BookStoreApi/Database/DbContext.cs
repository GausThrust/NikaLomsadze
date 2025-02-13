using BookStoreApi.Model;

namespace BookStoreApi.Database
{
    public class DbContext
    {
        public IEnumerable<Book> Books { get; set; } = new List<Book>
        {
            new() { Id = 3, Author = "lasha", Title = "C# basics", YearPublished = 1960 },
            new() { Id = 1, Author = "beka", Title = "C# basics 2", YearPublished = 1962 },
            new() { Id = 2, Author = "Elmasry", Title = "Fundamentals of DataBase systems", YearPublished = 2010 }
        };

        // raghacis dasatestad 
        public static int Id { get; set; } = 4;
    }
}
