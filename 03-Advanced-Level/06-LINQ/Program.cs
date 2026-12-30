namespace LINQ
{
    class Program
    {
        static void Main(string[] args)
        {
            var books = new BookRepository().GetBooks();

            // Linq Query operators

            var cheaperBooks =
                from b in books
                where b.Price < 10
                orderby b.Title
                select b;

            // Linq Extension methods

            var cheapBooks = books
                .Where(book => book.Price < 10) // Filter
                .OrderBy(book => book.Title) // Sort
                .Select(book => book.Title); // Select a property


            foreach (var book in cheapBooks)
            {
                Console.WriteLine(book);
            }

            Console.WriteLine("\n");

            // Single book
            var dotNetBook = books.Single(b => b.Title == "ASP.NET MVC");
            Console.WriteLine(dotNetBook.Title);

            var wrongDotNetBook = books.SingleOrDefault(b => b.Title == "ASP.NET MVC++");
            Console.WriteLine(wrongDotNetBook == null);

            var firstCSharpBook = books.First(book => book.Title == "C# Advanced Topics");
            Console.WriteLine(firstCSharpBook.Title + " " + firstCSharpBook.Price);

            var wrongFirstCSharpBook = books.FirstOrDefault(book => book.Title == "C# Advanced Topics+++");
            Console.WriteLine(wrongFirstCSharpBook == null);

            var lastCSharpBook = books.Last(book => book.Title == "C# Advanced Topics");
            Console.WriteLine(firstCSharpBook.Title + " " + firstCSharpBook.Price);

            var wrongLastCSharpBook = books.LastOrDefault(book => book.Title == "C# Advanced Topics+++");
            Console.WriteLine(wrongLastCSharpBook == null);



            var pagedBooks = books.Skip(2).Take(3);
            foreach(var pageBook in pagedBooks)
            {
                Console.WriteLine(pageBook.Title);
            }

            var count = books.Count();
            Console.WriteLine(count);

            var mostExpensiveBookPrice = books.Max(book => book.Price);
            Console.WriteLine(mostExpensiveBookPrice);

            var cheapestBookPrice = books.Min(book => book.Price);
            Console.WriteLine(cheapestBookPrice);

            var totalPrice = books.Sum(book => book.Price);
            Console.WriteLine(totalPrice);
        }
    }
}