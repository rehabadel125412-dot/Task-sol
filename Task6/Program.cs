using System;
using System.Collections.Generic;

class Book
{
    
    public string Title { get; set; }
    public string Author { get; set; }
    public string ISBN { get; set; }
    public bool Availability { get; set; }

    
    public Book(string title, string author, string isbn)
    {
        Title = title;
        Author = author;
        ISBN = isbn;
        Availability = true;
    }
}

class Library
{
    
    private List<Book> books = new List<Book>();

    
    public void AddBook(Book book)
    {
        books.Add(book);
    }

    
    public void SearchBook(string keyword)
    {
        bool found = false;

        foreach (Book book in books)
        {
            if (book.Title.Equals(keyword, StringComparison.OrdinalIgnoreCase) ||
                book.Author.Equals(keyword, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine($"Title: {book.Title}, Author: {book.Author}, ISBN: {book.ISBN}, Available: {book.Availability}");
                found = true;
            }
        }

        if (!found)
        {
            Console.WriteLine("Book not found");
        }
    }

    
    public void BorrowBook(string title)
    {
        foreach (Book book in books)
        {
            if (book.Title.Equals(title, StringComparison.OrdinalIgnoreCase) && book.Availability)
            {
                book.Availability = false;
                Console.WriteLine($"You borrowed \"{title}\"");
                return;
            }
        }

        Console.WriteLine("Book is not available");
    }

    
    public void ReturnBook(string title)
    {
        foreach (Book book in books)
        {
            if (book.Title.Equals(title, StringComparison.OrdinalIgnoreCase) && !book.Availability)
            {
                book.Availability = true;
                Console.WriteLine($"You returned \"{title}\"");
                return;
            }
        }

        Console.WriteLine("This book was not borrowed");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Library library = new Library();

        
        library.AddBook(new Book("The Great Gatsby", "F. Scott Fitzgerald", "9780743273565"));
        library.AddBook(new Book("To Kill a Mockingbird", "Harper Lee", "9780061120084"));
        library.AddBook(new Book("1984", "George Orwell", "9780451524935"));

        
        library.SearchBook("1984");

        
        library.BorrowBook("1984");

        
        library.ReturnBook("1984");

        Console.ReadLine();
    }
}