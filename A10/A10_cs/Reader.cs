using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace A10_cs
{
    public class Reader : Person
    {
        public DateTime enterTime;
        public List<Tuple<Book, DateTime>> borrowed_Books = new List<Tuple<Book, DateTime>>();
        public List<Notifable> notifables = new List<Notifable>();

        public Reader(string name, Gender gender, DateTime enterTime) : base(name, gender)
        {
            this.enterTime = enterTime;
        }

        public override string Print() => $"{name} , {enterTime.Year}/{enterTime.Month}/{enterTime.Day}";

        public void borrow_book(Book book, DateTime borrowTime)
        {
            if (book == null || book.status != Status.Free || borrowTime < enterTime)
            {
                return;
            }
            book.status = Status.Reserved;
            borrowed_Books.Add(Tuple.Create(book, borrowTime));
        }

        public IEnumerable<string> show_book() => borrowed_Books.Select(entry => entry.Item1.name);

        public Task<long> return_book(int bookId, DateTime returnTime)
        {
            return new Task<long>(() =>
            {
                var entry = borrowed_Books.FirstOrDefault(e => e.Item1.book_id == bookId);
                if (entry == null)
                {
                    return 0L;
                }
                borrowed_Books.Remove(entry);
                entry.Item1.status = Status.Free;
                int days = (returnTime - entry.Item2).Days;
                return days > 14 ? (days - 14) * 1000L : 0L;
            });
        }
    }
}
