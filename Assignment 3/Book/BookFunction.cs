 internal delegate string BookDelegate(Book book);
internal static class BookFunction
{
    public static string GetTitle(Book book)
    {
        return book.Title;
    }

    public static string GetIsbn(Book book)
    {
        return book.Isbn;
    }

    public static string GetAuthors(Book book)
    {
        return string.Join(", ", book.Authors);
    }
}

