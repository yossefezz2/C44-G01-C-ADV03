internal class Book
{
    public string Isbn { get; set; }
    public string Title { get; set; }
    public string[] Authors { get; set; }
    public DateTime PublicationDate { get; set; }

    public decimal Price { get; set; }

    public Book(string isbn, string title, string[] authors, DateTime publicationDate, decimal price)
    {
        Isbn = isbn;
        Title = title;
        Authors = authors;
        PublicationDate = publicationDate;
        Price = price;
    }

    public override string ToString()
    {
        return $"{Title} by {string.Join(", ", Authors)} (ISBN: {Isbn}) - Published on {PublicationDate.ToShortDateString()} - Price: {Price:C}";
    }

    public static void ProcessBooks(Book[] books, BookDelegate selector)
    {
        foreach (var book in books)
        {
            Console.WriteLine(selector(book));
        }
    }
}

