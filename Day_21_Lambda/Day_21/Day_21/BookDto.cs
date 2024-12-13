using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Day_21.Book;

namespace Day_21
{
    internal class BookDto
    {
        public BookDto(string title, string author, Book.Genre genre, bool isAvailable)
        {
            Title = title;
            Author = author;
            this.genre = genre;
            IsAvailable = isAvailable;
        }


        public string Title { get; set; }
        public string Author { get; set; }
        public Book.Genre genre { get; set; }
        public bool IsAvailable { get; set; }
        public int Price { get; set; }
    }
}
