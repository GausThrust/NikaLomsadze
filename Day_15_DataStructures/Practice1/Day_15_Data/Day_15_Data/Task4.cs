using System;
using System.Collections.Generic;

enum Genre
{
    Fiction,
    NonFiction,
    Mystery,
    Fantasy,
    ScienceFiction
}

class Book
{
    public string AuthorName { get; set; }
    public string Title { get; set; }
    public int PublicationYear { get; set; }
    public string ISBN { get; set; }
    public Genre BookGenre { get; set; }
}

class SortByAuthor : IComparer<Book>
{
    public int Compare(Book x, Book y)
    {
        return string.Compare(x.AuthorName, y.AuthorName);
    }
}

class SortByYear : IComparer<Book>
{
    public int Compare(Book x, Book y)
    {
        return x.PublicationYear.CompareTo(y.PublicationYear);
    }
}

class Task4
{
    static void Main()
    {
        List<Book> books = new List<Book>
        {
            new Book { AuthorName = "Author B", Title = "Book 2", PublicationYear = 2020, ISBN = "123", BookGenre = Genre.Fiction },
            new Book { AuthorName = "Author A", Title = "Book 1", PublicationYear = 2018, ISBN = "456", BookGenre = Genre.Mystery },
            new Book { AuthorName = "Author C", Title = "Book 3", PublicationYear = 2019, ISBN = "789", BookGenre = Genre.Fantasy }
        };

        Console.WriteLine("Sorting by Author:");
        books.Sort(new SortByAuthor());
        foreach (var book in books)
        {
            Console.WriteLine($"{book.AuthorName} - {book.Title}");
        }

        Console.WriteLine("\nSorting by Year:");
        books.Sort(new SortByYear());
        foreach (var book in books)
        {
            Console.WriteLine($"{book.PublicationYear} - {book.Title}");
        }
    }
}
