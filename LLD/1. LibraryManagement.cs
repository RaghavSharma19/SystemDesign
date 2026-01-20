using System;
using System.Collections.Generic;
using System.Linq;

namespace LibraryManagementLLD
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public bool IsIssued { get; set; }

        public Book(int id, string title)
        {
            Id = id;
            Title = title;
            IsIssued = false;
        }
    }

    public class Member
    {
        public int MemberId { get; set; }
        public string Name { get; set; }

        public Member(int id, string name)
        {
            MemberId = id;
            Name = name;
        }
    }

    public class IssueRecord
    {
        public int BookId { get; set; }
        public int MemberId { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
    }

    public class Library
    {
        private List<Book> _books = new();
        private List<Member> _members = new();
        private List<IssueRecord> _records = new();

        // Add a new book
        public void AddBook(Book book)
        {
            _books.Add(book);
            Console.WriteLine($"Book '{book.Title}' added.");
        }

        // Register a member
        public void AddMember(Member m)
        {
            _members.Add(m);
            Console.WriteLine($"Member '{m.Name}' registered.");
        }

        // Issue a book
        public void IssueBook(int bookId, int memberId)
        {
            Book? book = _books.FirstOrDefault(b => b.Id == bookId);
            Member? member = _members.FirstOrDefault(m => m.MemberId == memberId);

            if (book == null)
            {
                Console.WriteLine("Book does not exist.");
                return;
            }

            if (member == null)
            {
                Console.WriteLine("Member not found.");
                return;
            }

            if (book.IsIssued)
            {
                Console.WriteLine("Book already issued.");
                return;
            }

            book.IsIssued = true;

            _records.Add(new IssueRecord
            {
                BookId = bookId,
                MemberId = memberId,
                IssueDate = DateTime.Now
            });

            Console.WriteLine($"Book '{book.Title}' issued to '{member.Name}'.");
        }

        // Return a book
        public void ReturnBook(int bookId, int memberId)
        {
            var record = _records.FirstOrDefault(
                r => r.BookId == bookId && r.MemberId == memberId && r.ReturnDate == null
            );

            if (record == null)
            {
                Console.WriteLine("This book is not issued to this member.");
                return;
            }

            record.ReturnDate = DateTime.Now;

            Book book = _books.First(b => b.Id == bookId);
            book.IsIssued = false;

            Console.WriteLine($"Book '{book.Title}' returned by '{memberId}'.");
        }

        // Show available books
        public void ShowAvailableBooks()
        {
            Console.WriteLine("\nAvailable Books:");
            foreach (var book in _books.Where(b => !b.IsIssued))
            {
                Console.WriteLine($"- ID: {book.Id}, Title: {book.Title}");
            }
        }
    }


    public class Program
    {
        static void Main89829038(string[] args)
        {
            Library lb = new Library();
            lb.AddBook(new Book(1, "Harry Potter"));
            lb.AddBook(new Book(2, "Atomic Habits"));

            lb.AddMember(new Member(101, "Raghav"));
            lb.AddMember(new Member(102, "Sharma"));

            lb.IssueBook(1, 101);
            lb.ShowAvailableBooks();

            lb.ReturnBook(1, 101);
            lb.ShowAvailableBooks();
        }
    }
}
