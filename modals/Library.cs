using System;

public class Library
{
    public Book[] books;
    public AbstractPerson[] members;
    private int bookCount;    
    private int memberCount;   
    private int maxBooks = 100;
    private int maxMembers = 50;

    public Library()
    {
        books = new Book[maxBooks];
        members = new AbstractPerson[maxMembers];
        bookCount = 0;
        memberCount = 0;
    }

   
    public void AddBook(Book book)
    {
        if (bookCount < maxBooks)
        {
            books[bookCount] = book;
            bookCount++;
        }
        else
        {
            Console.WriteLine("Library is full. Cannot add more books.");
        }
    }

    
    public void AddMember(AbstractPerson member)
    {
        if (memberCount < maxMembers)
        {
            members[memberCount] = member;
            memberCount++;
        }
        else
        {
            Console.WriteLine("Library is full. Cannot add more members.");
        }
    }

    public Book FindBookById(int id)
    {
        for (int i = 0; i < bookCount; i++)
        {
            if (books[i].Id == id)
                return books[i];
        }
        return null;
    }

    public AbstractPerson FindMemberById(int id)
    {
        for (int i = 0; i < memberCount; i++)
        {
            if (members[i].Id == id)
                return members[i];
        }
        return null;
    }

    public void DisplayAllBooks()
    {
        Console.WriteLine("\n--- Books in Library ---");
        for (int i = 0; i < bookCount; i++)
        {
            books[i].DisplayInfo();
        }
    }

    public void DisplayAllMembers()
    {
        Console.WriteLine("\n--- Library Members ---");
        for (int i = 0; i < memberCount; i++)
        {
            members[i].DisplayInfo();
        }
    }
}
