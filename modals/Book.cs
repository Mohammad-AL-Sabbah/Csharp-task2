using System;

public class Book
{
    public int Id;
    public string Title;
    public string AuthorName;
    public bool IsAvailable;

   
    public Book(int id, string title, string authorName)
    {
        Id = id;
        Title = title;
        AuthorName = authorName;
        IsAvailable = true;
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"ID: {Id}, Title: {Title}, Author: {AuthorName}, Available: {IsAvailable}");
    }
}
