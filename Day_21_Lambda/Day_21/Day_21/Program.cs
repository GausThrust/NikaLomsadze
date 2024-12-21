using System.Text;

namespace Day_21
{
    internal class Program
    {
        #region Consolidated Logging
        //a.
        public delegate void LogMessage(string message);

        //b.
        public static void LogMessageOnConsole(string message)
        {
            Console.WriteLine("Message: " + message);
        }

        public static void LogMessageInFile(string message)
        {
            string path = "D:\\Giorgi Rekhviashvili\\TBC IT - .NET Backend Development\\Repository-GiorgiRekhviashvili\\Homework_Day-24 (Delegates)\\Homework_Day-24 (Delegates)\\Logs.txt";
            using (StreamWriter sw = new StreamWriter(path, true, Encoding.UTF8))
            {
                sw.WriteLine("Message: " + message);
            }
        }



        #endregion

        #region Sequential Calculations

        //a.
        public delegate decimal MathOperation(decimal numb1, decimal numb2);

        //b.
        public static decimal Add(decimal numb1, decimal numb2)
        {
            return numb1 + numb2;
        }

        public static decimal Substract(decimal numb1, decimal numb2)
        {
            return numb1 - numb2;
        }

        public static decimal Multiply(decimal numb1, decimal numb2)
        {
            return numb1 * numb2;
        }

        public static decimal Divide(decimal numb1, decimal numb2)
        {
            return numb1 / numb2;
        }



        #endregion

        #region Chained Validation
        //b.
        public delegate bool Validator(Book book);

        public static bool IsValidTitle(Book book)
        {
            foreach (char c in book.Title)
            {
                if (!char.IsLetter(c))
                    return false;
            }
            return book.Title.Length < 255 && book.Title.Length > 1;
        }

        public static bool IsValidAuthor(Book book)
        {
            foreach (char c in book.Author)
            {
                if (!char.IsLetter(c))
                    return false;
            }
            return book.Author.Length < 128 && book.Author.Length > 3;
        }

        public static bool IsValidISBN(Book book)
        {
            foreach (char c in book.ISBN)
            {
                if (!char.IsDigit(c))
                    return false;
            }
            return book.ISBN.Length == 13;
        }

        public static bool IsValidPublisher(Book book)
        {
            return book.Publisher.Length > 2 && book.Publisher.Length < 64;
        }

        public static bool IsValidPublicationDate(Book book)
        {
            return book.PublicationDate < DateTime.Now;
        }

        public static bool IsValidNumberOfPages(Book book)
        {
            return book.NumberOfPages > 0;
        }

        public static bool IsValidPrice(Book book)
        {
            return book.Price > 0;
        }
        #endregion

        #region Custom Data Pipelines


        #endregion

        static void Main(string[] args)
        {
            #region Consolidated Logging
            Console.WriteLine("---Consolidated Logging---");

            //c.
            LogMessage DelegateChainingOfLogging = LogMessageOnConsole;
            DelegateChainingOfLogging += LogMessageInFile;

            //d.
            DelegateChainingOfLogging("Task is completed!");

            Console.WriteLine();
            #endregion

            #region Sequential Calculations
            Console.WriteLine("---Sequential Calculations---");
            //c.
            MathOperation AddSubtract = Add;
            AddSubtract += Substract;

            MathOperation MultiplyDivide = Multiply;
            MultiplyDivide += Divide;

            MathOperation AllOperation = AddSubtract;
            AllOperation += MultiplyDivide;


            //d.
            decimal numb1 = 10;
            decimal numb2 = 5;

            // result of last method in the chain will be stored in these result variables.
            decimal result1 = AddSubtract(numb1, numb2);
            decimal result2 = MultiplyDivide(numb1, numb2);
            decimal result3 = AllOperation(numb1, numb2);

            // To print all results: 
            foreach (var item in AddSubtract.GetInvocationList())
            {
                Console.WriteLine(item.Method.Invoke(null, new object[2] { numb1, numb2 }));
            }

            foreach (var item in MultiplyDivide.GetInvocationList())
            {
                Console.WriteLine(item.Method.Invoke(null, new object[2] { numb1, numb2 }));
            }

            foreach (var item in AllOperation.GetInvocationList())
            {
                Console.WriteLine(item.Method.Invoke(null, new object[2] { numb1, numb2 }));
            }



            Console.WriteLine();
            #endregion

            #region Chained Validation
            Console.WriteLine("---Chained Validation---");

            Book book1 = new("DonKixoti2", "Servantesi", "a9789941422706", "Palitra", Book.Genre.Advanture, -538, true);
            book1.PublicationDate = new DateTime(2019, 11, 12);
            book1.Price = 16;

            //d.
            Validator TitleAuthorValidation = IsValidTitle;
            TitleAuthorValidation += IsValidAuthor;

            Validator ISBNPublisherValidation = IsValidISBN;
            ISBNPublisherValidation += IsValidPublisher;

            Validator DateNumberOfPagesValidation = IsValidPublicationDate;
            DateNumberOfPagesValidation += IsValidNumberOfPages;

            Validator PriceValidation = IsValidPrice;

            Validator AllValidationOfBook = TitleAuthorValidation + ISBNPublisherValidation + DateNumberOfPagesValidation + PriceValidation;

            //e.
            foreach (var item in AllValidationOfBook.GetInvocationList())
            {
                if (!(bool)item.Method.Invoke(null, new object[1] { book1 })!)
                {
                    Console.WriteLine(item.Method.Name.Substring(7) + " is invalid");
                }
            };

            Console.WriteLine(AllValidationOfBook(book1));

            Console.WriteLine();
            #endregion

            #region Custom Data Pipelines
            Console.WriteLine("---Custom Data Pipelines---");

            //a.
            List<Book> shelf = new()
            {
                new Book("TheCatcherintheRye", "Salinger", "9780316769480", "Little, BrownAndCompany", Book.Genre.Comedia, 224, true),
                new Book("ToKillMockingbird", "HarperLee", "9780061120084", "Lippincott", Book.Genre.Horrible, 336, true),
                new Book("TheGreatGatsby", "ScottFitzgerald", "9780743273565", "CharlesScribnerSons", Book.Genre.Historical, 180, true),
                new Book("The Hobbit", "J.R.R. Tolkien", "9780618240370", "GeorgeAllenUnwin", Book.Genre.Advanture, 310, true),
                new Book("1984", "GeorgeOrwell", "9780452284234", "Secker & Warburg", Book.Genre.Advanture, 328, true)
            };

            DataPipeline<Book, BookDto> dataPipeline = new DataPipeline<Book, BookDto>();

            dataPipeline.FilterDelegates = (books) => from book in books
                                                      where book.NumberOfPages > 300
                                                      select book;

            dataPipeline.FilterDelegates += (books) => from book in books
                                                       where book.genre == Book.Genre.Advanture
                                                       select book;

            dataPipeline.TransformDelegates = (books) => from book in books
                                                         select new BookDto(book.Title, book.Author, book.genre, book.IsAvailable);

            foreach (var item in dataPipeline.Process(shelf))
            {
                Console.WriteLine(item.Title);
            }

            Console.WriteLine();
            #endregion
        }
    }
}
