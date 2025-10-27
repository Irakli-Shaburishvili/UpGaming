using Library.Models.DataModels;

namespace Library.Data
{
    public static class DataStore
    {
        public static List<Author> Authors { get; } = new List<Author>
        {
            new Author { ID = 1, Name = "Gela Namoradze" },
            new Author { ID = 2, Name = "Vladimer Torchinava" }
        };

        public static List<Book> Books { get; } = new List<Book>
        {
            new Book { ID = 1, Title = "TestBook1", AuthorID = 1, PublicationYear = 2008 },
            new Book { ID = 2, Title = "TestBook2", AuthorID = 2, PublicationYear = 2012 },
            new Book { ID = 3, Title = "TestBook3", AuthorID = 1, PublicationYear = 2011 }
        };
    }
}
