using NET8LibraryManagementSystemToSupportJSON.Entities;
using NET8LibraryManagementSystemToSupportJSON.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using NET8LibraryManagementSystemToSupportJSON.Storage;

namespace NET8LibraryManagementSystemToSupportJSON.Repositories;

internal class InMemoryBookRepository : IBookRepository
{
    //books is the actual storage — a simple in-memory list.
    //readonly ensures the list reference can’t be reassigned.
    //private readonly List<Book> books = new List<Book>();

    //#Commented above line for Enhancement#6: Persistent Stroge via JSON
    private readonly List<Book> books;
    public InMemoryBookRepository()
    {
        //Getting books list from JSON (Deserialization: JSON to List)
        books = JsonBookStorage.Load();
    }
    /*
     * Whenever repository is created:
     *                  Application Starts
                               ↓
                        Repository Created
                               ↓
                        books.json Read
                               ↓
                        List<Book> Loaded
    Exactly how databases are loaded.
     */

    public void Add(Book book)
    {
        /* Enhancement 3: Validation moved to LibraryService.cs (Single Responsibility Principle)
         * Repository should focus only on storage. Because validation is a business rule. So moved this logic into LibraryService .cs
             * 
             * However, some basic validation is necessary to prevent invalid data from being stored.
             * More complex validation should be handled in the service layer or business logic layer.
             *
                    // ✅ Validation rules
                    if (string.IsNullOrWhiteSpace(book.Title))
                        throw new ArgumentException("Title cannot be empty.");
                    if (string.IsNullOrWhiteSpace(book.Author))
                        throw new ArgumentException("Author cannot be empty.");
                    if (string.IsNullOrWhiteSpace(book.ID))
                        throw new ArgumentException("ISBN cannot be empty.");



            // Prevent duplicate ISBNs
                    foreach (var b in books)
                    {
                        if (b.ISBN == book.ISBN)
                            throw new InvalidOperationException("Duplicate Book ID detected.");
                    }
        */

        books.Add(book);
    }


    // //Enhancement#6.1: If we have added JsonBookStorage.Save(books); inside Add() then we would have violated SingleResponsibilityPrinciple by making InMemoryBookRepository to even handle Save() saving the changes into the JSON storage. Hence to attain SRP, have added void SaveChanges() method in Interface "IBookRepository.cs" and ensured single responsibility
    public void SaveChanges()
    {
        //Enhancement#6: JSON Storage  (Save after Add)
        JsonBookStorage.Save(books);
        /*  
         *      Add Book            (User enters data via Console UI)
                    ↓
                Add To List
                    ↓
                Save To JSON
         */
    }

    public Book GetByISBN(string isbn)
    {
        foreach (var book in books)
        {
            if (book.ISBN == isbn)
            {
                return book;
            }
        }

        return null;
    }

    public List<Book> GetAll()
    {
        /* 
         * Returns a new list containing all books.
        Defensive copy prevents external code from accidentally modifying the internal list.
        This is safer than returning the raw books reference.
        */
        return new List<Book>(books); // defensive copy
    }

    public List<Book> Search(string keyword)
    {
        var results = new List<Book>();

        //Checks if the keyword matches Title, Author, or ID/ISBN (case-insensitive).
        foreach (var book in books)
        {
            /*
             * Use IndexOf with StringComparison when you need case-insensitive search.
             * Use Contains only if you’re okay with case-sensitive search or if you’ve already normalized strings (e.g., ToLower() everywhere).
            */
            if (book.Title.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0 ||
                book.Author.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0 ||
                book.ISBN.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
            {
                results.Add(book);
            }

            /* Further improvements could include:
             * 1. Exact Search    -----> use Equals() with StringComparison.OrdinalIgnoreCase for exact matches.
             * 2. Partial Search   ----> use IndexOf() as done above for substring matches.
             * */
        }
        return results;
    }

    //Delete based on ISBN, returns the deleted book if found, otherwise null
    public Book Delete(string isbn)
    {
        Book bookToDelete = GetByISBN(isbn);

        if (bookToDelete != null)
        {
            books.Remove(bookToDelete);

            return bookToDelete;
        }

        return null;
    }
}
