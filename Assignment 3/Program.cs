internal class Program
{
    private static void Main(string[] args)
    {

        Book[] books = {
            new Book("111", "Clean Code", new[] {"Robert C. Martin"}, new DateTime(2008, 8, 1), 35.99m),
            new Book("222", "The Pragmatic Programmer", new[] {"Andrew Hunt", "David Thomas"}, new DateTime(1999, 10, 20), 42.50m),
            new Book("333", "Introduction to Algorithms", new[] {"Thomas H. Cormen"}, new DateTime(2009, 7, 31), 84.00m),
            new Book("444", "Design Patterns", new[] {"Erich Gamma", "Richard Helm"}, new DateTime(1994, 10, 31), 55.95m),
            new Book("555", "Refactoring", new[] {"Martin Fowler"}, new DateTime(2018, 11, 19), 47.75m)
       };

        // Using the BookFunction delegate to process books
        Book.ProcessBooks(books, BookFunction.GetTitle);
        Console.WriteLine();

        Book.ProcessBooks(books, delegate (Book book ) {  return book.Isbn; });

        Console.WriteLine();
        Book.ProcessBooks(books, BookFunction.GetAuthors);
        Console.WriteLine();

        Book.ProcessBooks(books, book => book.PublicationDate.ToShortDateString());
       
    }
}