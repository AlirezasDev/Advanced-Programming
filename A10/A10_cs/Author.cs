using System.Collections.Generic;

namespace A10_cs
{
    public class Author : Person
    {
        public List<Book> books = new List<Book>();

        public Author(string name, Gender gender) : base(name, gender)
        {
        }

        public void new_book(Book book)
        {
            if (book != null)
            {
                books.Add(book);
            }
        }

        public override string Print() => $"{name} with {books.Count} books.";
    }
}
