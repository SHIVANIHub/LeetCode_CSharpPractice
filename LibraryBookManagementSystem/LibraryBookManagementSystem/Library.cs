using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryBookManagementSystem
{
    internal class Library : ILibraryOperations
    {
        private List<Book> books = new List<Book>();

        public virtual void AddBook() 
        {
            Console.WriteLine("Enter Title: ");
            string title = Console.ReadLine();

            Console.WriteLine("Enter ID: ");
            string id = Console.ReadLine();

            Console.WriteLine("Enter Author: ");
            string author = Console.ReadLine();

            books.Add(new Book(title, id, author));

            Console.WriteLine("Book added successfully!");
        }

        public virtual void ViewBooks()
        {
            if(books.Count == 0)
            {
                Console.WriteLine("No books available");
                return;
            }
            foreach (Book book in books)
            {
                book.DisplayBookInfo();
            }
        }

        public virtual void SearchBook()
        {
            Console.WriteLine("Enter title to search: ");
            string searchByTitle = Console.ReadLine();

            //var found = books.Where(b => b.Title.Contains(searchByTitle, StringComparison.OrdinalIgnoreCase)).ToList();

            bool foundAny = false;

            foreach (Book book in books)
            {
                // Case-insensitive comparison
                if (book.Title.IndexOf(searchByTitle, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    Console.WriteLine("Book found!");
                    book.DisplayBookInfo();
                    foundAny = true;
                }
            }

            if (!foundAny) 
            {
                Console.WriteLine("No book results found for the entered search title.");
            }
        }
    }
}

/*
 * Separate Concerns (SRP)
Right now, your Library class mixes:

Business logic (managing books)

Console I/O (reading/writing to the terminal)

👉 To follow SingleResponsibilityPrinciple, we’ll split responsibilities:

🧩 New Structure
LibraryService → Pure business logic (add, view, search books)

ConsoleUI → Handles user input/output, implements ILibraryOperations

*/