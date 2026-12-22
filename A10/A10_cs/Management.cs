using System;
using System.Collections.Generic;

namespace A10_cs
{
    public class Management
    {
        public List<Book> allBooks = new List<Book>();
        public List<Reader> allMembers = new List<Reader>();

        public void add_book(Book book)
        {
            if (book != null)
            {
                allBooks.Add(book);
            }
        }

        public void add_member(Reader reader)
        {
            if (reader != null)
            {
                allMembers.Add(reader);
            }
        }

        public void Reload(DateTime currentTime)
        {
            foreach (var member in allMembers)
            {
                if (member.enterTime.AddYears(1) < currentTime)
                {
                    foreach (var notif in member.notifables)
                    {
                        notif.Notif("Your Account Closed.");
                    }
                }
            }
        }
    }
}
