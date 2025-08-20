using System;
using System.Collections.Generic;

public abstract class AbstractPerson
{
    public int Id;
    public string Name;
    public List<Book> BorrowedBooks;

    public AbstractPerson(int id, string name)
    {
        Id = id;
        Name = name;
        BorrowedBooks = new List<Book>();
    }

    public abstract void DisplayInfo();

    public void BorrowBook(Book book)
    {
        if (book.IsAvailable)
        {
            BorrowedBooks.Add(book);
            book.IsAvailable = false;
            Console.WriteLine($"{Name} borrowed {book.Title}");
        }
        else
        {
            Console.WriteLine($"{book.Title} is not available.");
        }
    }

    public void ReturnBook(Book book)
    {
        if (BorrowedBooks.Contains(book))
        {
            BorrowedBooks.Remove(book);
            book.IsAvailable = true;
            Console.WriteLine($"{Name} returned {book.Title}");
        }
        else
        {
            Console.WriteLine($"{Name} did not borrow {book.Title}");
        }
    }

    public void DisplayBorrowedBooks()
    {
        Console.WriteLine($"Borrowed books by {Name}:");
        if (BorrowedBooks.Count == 0)
            Console.WriteLine("No books borrowed.");
        else
            foreach (var b in BorrowedBooks)
                Console.WriteLine($"- {b.Title}");
    }
}
