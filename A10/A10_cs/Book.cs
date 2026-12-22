namespace A10_cs
{
    public class Book
    {
        public int book_id;
        public string author;
        public string name;
        public Status status;

        public Book(int book_id, string author, string name, Status status)
        {
            this.book_id = book_id;
            this.author = author;
            this.name = name;
            this.status = status;
        }
    }
}
