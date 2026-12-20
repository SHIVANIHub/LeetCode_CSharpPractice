using NET8LibraryManagementSystemToSupportJSON.Entities;
using NET8LibraryManagementSystemToSupportJSON.Interfaces;
using NET8LibraryManagementSystemToSupportJSON.Storage;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Reflection.Metadata.BlobBuilder;


/*
 *  Modern .NET Style:
        Instead of:
                namespace NET8LibraryManagementSystemToSupportJSON.Entities
                {
                    class Book
                    {
                    }
                }
        use file-scoped namespaces:
                namespace NET8LibraryManagementSystemToSupportJSON.Entities;
 
                internal class Book
                {
                }
        Less indentation, cleaner code.
 * 
 */ 
namespace NET8LibraryManagementSystemToSupportJSON.Services;






/*
 * DIP (Dependency Inversion Principle): LibraryService depends on IBookRepository abstraction, not a concrete list.

    OCP (Open/Closed Principle): You can add new repositories (FileBookRepository, DbBookRepository) without changing LibraryService.
*/

//Business logic(rules about books, validation, searching) → belongs in the service layer (LibraryService).
/*  Service Layer Purpose: Not just forwarding calls.
 *                          It enforces rules.
 *                          
 *  Title mandatory
    Author mandatory
    ISBN mandatory
    ISBN unique
*/

internal class LibraryService
{
    private readonly IBookRepository repository;

    //DIP: LibraryService is depending on IBookRepository abstraction (Book storage contract)
    public LibraryService(IBookRepository repo)
    {
        repository = repo;
    }

    //Enhancement 3: Validation & Invariants
    /*
     *          User enters data
                        |
                        v
                    ConsoleUI
                        |
                        v
                LibraryService
                        |
                        |
                        +------------------+
                        | Validate Title   |
                        | Validate Author  |
                        | Validate ISBN    |
                        | Check Duplicate  |
                        +------------------+
                        |
                        |
                        v
                Repository.Add()
                        |
                        v
                    List<Book>
    */
    private void ValidateBook(Book book)
    {
        /*
         * Why IsNullOrWhiteSpace ?
                Instead of: ""

                it also catches: " "
                                 "      "
                                 null
         */
        if (string.IsNullOrWhiteSpace(book.Title))
        {
            throw new ArgumentException("Title cannot be empty.");
        }
        if (string.IsNullOrWhiteSpace(book.Author))
        {
            throw new ArgumentException("Author cannot be empty.");
        }
        if (string.IsNullOrWhiteSpace(book.ISBN))
        {
            throw new ArgumentException("ISBN cannot be empty.");
        }

        if (repository.GetByISBN(book.ISBN) != null)
        {
            throw new ArgumentException("ISBN already exists, it must be unique!");
        }
    }

    public void AddBook(Book book)
    {
        ValidateBook(book);

        repository.Add(book);

        //Enhancement#6: JSON Storage  (Save after Add)
        repository.SaveChanges();
    }

    public List<Book> GetAllBooks()
    {
        return repository.GetAll();
    }

    public List<Book> SearchBook(string keyword)
    {
        return repository.Search(keyword);
    }



    //Enhancement 4: Embed business rules in the service layer for borrow, return, delete operations (using state management i.e., IsAvailable flag check: true/false). The service layer should enforce rules like availability checks and deletion constraints.
    public void BorrowBook(string isbn)
    {
        Book book = repository.GetByISBN(isbn);

        if (book == null)
        {
            throw new Exception("Book not found.");
        }

        if (book is ReferenceBook)
        {
            throw new Exception("Reference books cannot be borrowed/returned.");
        }

        if (!book.IsAvailable)
        {
            Console.WriteLine("Book is currently not available for borrowing.");
            return;
        }
        else
        {
            book.IsAvailable = false;
            Console.WriteLine($"You have successfully borrowed the book with title: '{book.Title}'.");


            //Enhancement#6: JSON Storage  (Save after Borrow)
            repository.SaveChanges();
        }
    }

    public void ReturnBook(string isbn)
    {
        Book book = repository.GetByISBN(isbn);

        if (book == null)
        {
            throw new Exception("Book not found.");
        }

        if (book is ReferenceBook)
        {
            throw new Exception("Reference books cannot be borrowed/returned.");
        }

        if (book.IsAvailable)
        {
            Console.WriteLine("Book is already returned.");
            return;
        }
        else
        {
            book.IsAvailable = true;
            Console.WriteLine($"You have successfully returned the book with title: '{book.Title}'.");


            //Enhancement#6: JSON Storage  (Save after Return)
            repository.SaveChanges();
        }
    }



    public void DeleteBook(string isbn)
    {
        Book book = repository.GetByISBN(isbn);
        if (book == null)
        {
            throw new Exception("Book not found.");
        }

        if (book.IsAvailable)
        {
            repository.Delete(isbn);
            Console.WriteLine($"Book '{book.Title}' has been removed from the library.");

            //Enhancement#6: JSON Storage  (Save after Delete)      //Why ? Otherwise: Memory Updated; JSON Not Updated (and deleted books come back after restart 😄)
            repository.SaveChanges();
        }
        else
        {
            Console.WriteLine("Cannot delete a borrowed book. Please return it first.");
        }
    }
}




/*
        private readonly List<Book> books = new List<Book>();

        public void AddBook(Book book)
        {
            books.Add(book);
        }

        public List<Book> ViewBooks()
        {
            return new List<Book>(books);       // defensive copy
        }

        public List<Book> SearchBook(string title)
        {
            List<Book> results = new List<Book>();

            foreach (Book book in books)
            {
                if (book.Title.IndexOf(title, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    results.Add(book);
                }
            }

            return results;
        }
*/
