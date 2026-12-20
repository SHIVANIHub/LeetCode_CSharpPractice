using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryBookManagementSystem
{
    //Presentation logic (how to show results, how to ask for input) → belongs in the UI layer (ConsoleUI).
    internal class ConsoleUI : ILibraryOperations
    {
        private readonly LibraryService libraryService;

        public ConsoleUI(LibraryService service)
        {
            libraryService = service;
        }

        public void AddBook()
        {
            try
            {
                Console.WriteLine("\n\nEnter details to add new book:");
                Console.Write("Enter Title: ");
                string title = Console.ReadLine();

                Console.Write("Enter Author: ");
                string author = Console.ReadLine();

                Console.Write("Enter ISBN: ");
                string isbn = Console.ReadLine();

                Book book = new Book(title, author, isbn);
                libraryService.AddBook(book);
                Console.WriteLine("\n\nBook added successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        public void ViewBooks()
        {
            List<Book> books = libraryService.GetAllBooks();
            if (books.Count == 0)
            {
                Console.WriteLine("No books available.");
                return;
            }

            Console.WriteLine($"\nTotal Books: {books.Count}");
            foreach (var book in books)
            {
                book.DisplayBookInfo();
            }
        }

        public void SearchBooks()
        {
            Console.Write("\n\nEnter title/author/ISBN to search: ");
            string searchKeyword = Console.ReadLine();
            var results = libraryService.SearchBook(searchKeyword);

            if (results.Count == 0)
                Console.WriteLine("No books found.");
            else
            {
                Console.WriteLine($"\nThese are the {results.Count} availble matches for the searched string.");
                results.ForEach(b => b.DisplayBookInfo());
            }    
        }

        public void BorrowBook()
        {
            Console.Write("\n\nEnter ISBN to borrow: ");
            string ISBN = Console.ReadLine();

            try
            {
                libraryService.BorrowBook(ISBN);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        public void ReturnBook()
        {
            Console.Write("\n\nEnter ISBN to return: ");
            string ISBN = Console.ReadLine();

            try
            {
                libraryService.ReturnBook(ISBN);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        public void DeleteBook()
        {
            Console.Write("\n\nEnter book ISBN to delete/remove: ");
            string bookISBN = Console.ReadLine();

            try
            {
                libraryService.DeleteBook(bookISBN);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
