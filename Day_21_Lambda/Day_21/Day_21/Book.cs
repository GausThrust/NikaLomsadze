using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day_21
{
    internal class Book
     {
        public Book(string title, string author, string iSBN, string publisher, Genre genre, int numberOfPages, bool isAvailable)
        {
            Title = title;
            Author = author;
            ISBN = iSBN;
            Publisher = publisher;
            this.genre = genre;
            NumberOfPages = numberOfPages;
            IsAvailable = isAvailable;
        }

        public enum Genre
        {
            Comedia,
            Horrible,
            Historical,
            Advanture
        }

        public string Title { get; set; }
        public string Author { get; set; }
        public string ISBN { get; set; }
        public string Publisher { get; set; }
        public DateTime PublicationDate { get; set; }
        public Genre genre { get; set; }
        public int NumberOfPages { get; set; }
        public bool IsAvailable { get; set; }
        public int Price { get; set; }

    }
}