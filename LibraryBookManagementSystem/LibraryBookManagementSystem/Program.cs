using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryBookManagementSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //For in-memory storage
            IBookRepository repo = new InMemoryBookRepository();


            //================================================================================================================
            //Dependency Inversion/Injection of repo to service
            /*
             * 
             * Enhancement 2: Dependency Inversion Principle (DIP)
                
                Before: LibraryService was storing books directly.

                private List<Book> books;
                which means:
                    LibraryService
                        |
                        v
                    List<Book>
                Very tightly coupled.


                Solution: Introduce a contract.

                    public interface IBookRepository
                    {
                        void Add(Book book);
                            List<Book> GetAll();
                            List<Book> Search(string keyword);
                    }

                Now LibraryService depends on abstraction.

                New Design:
                        LibraryService
                            |
                            v
                        IBookRepository
                            |
                            v
                        InMemoryBookRepository

                Why We Did This?
                Currently: Books stored in List<Book>

                Imagine tomorrow: Books stored in SQL Server

                Will LibraryService change?

                Without Interface: YES
                                    Huge changes.

                With Interface: NO
                                Just create: SQLBookRepository and inject it.


                This is: OCP
                    Open for Extension
                    Closed for Modification

                DIP: Depend on interfaces. Not on concrete classes
            * 
            */
            LibraryService service = new LibraryService(repo);

            //=====================================================================================================================




            //=========================================================================================================================
            /*
             * Enhancement 1: SRP (Single Responsibility Principle)
                    Before:
                        Library
                        {
                            Add()
                            View()
                            Search()
 
                            Console.WriteLine(...)
                            Console.ReadLine(...)
                        }

                    Library had multiple responsibilities.

                    After:
                    We split it into:
                        Program
                            |
                            v
                        ConsoleUI
                            |
                            v
                        LibraryService
                    
            
                    Now ConsoleUI is responsible for:
                        ✓ Taking user input
                        ✓ Displaying output 
             * 
             */
            ConsoleUI ui = new ConsoleUI(service);

            //=========================================================================================================================



            //========================================================================================================================
            /* 
             * Enhancement 5: Inheritance and Polymorphism
             * 
             * The easiest way to test Inheritance + Polymorphism is to create child objects but store them in parent references.

                    If DisplayInfo() is marked as virtual in Book and override in EBook and ReferenceBook, the correct child implementation will execute even though both variables are of type Book. That's runtime polymorphism:

                    Book reference ---> EBook object
                    Book reference ---> ReferenceBook object

                    and each object's own DisplayInfo() will run.

                    LLD Interview One-Liner:    Polymorphism allows us to treat child objects as parent objects while executing the child-specific behavior at runtime.
             * */

            /* Problem1:
              Book eBook = new EBook("C# Guide", "SHIVANI", "101", "PDF");            //Hardcoding values for testing purpose. In real application, these values will be taken from user input.
              Book referenceBook = new ReferenceBook("Oxford Dictionary", "Dolly", "800", "Linguistics");

              eBook.DisplayBookInfo();
              Console.WriteLine();

              referenceBook.DisplayBookInfo();
            */


            /* Problem2:
            //Wanted to test polymorphism in a collection. So created a list of Book and added both EBook and ReferenceBook objects to it.
            List<Book> books = new List<Book>();        //We creating a new list here, but this is seperate from the list in LibraryService, which we declared in InMemoryBookRepository. This is just for testing purpose.
            books.Add(new EBook("C# Guide", "SHIVANI", "101", "PDF"));
            books.Add(new ReferenceBook("Oxford Dictionary", "Dolly", "800", "Linguistics"));

            foreach (var book in books)
            {
                book.DisplayBookInfo();
                Console.WriteLine();
            }
            */


            //To overcome above problem2, we can add through repository/service and then get all books from service and display them. This way, we can see the polymorphic behavior in action.
            repo.Add(new EBook("C# Guide", "SHIVANI", "101", "PDF"));
            repo.Add(new ReferenceBook("Oxford Dictionary", "Dolly", "800", "Linguistics"));

            //========================================================================================================================






            //Menu options for the user to choose from
            while (true)
            {
                Console.WriteLine(
                        "\n\n================================" +
                        "\n1. Add Book" +
                        "\n2. View All Books" +
                        "\n3. Search Book" +
                        "\n4. Borrow Book" +
                        "\n5. Return Book" +
                        "\n6. Delete Book" +
                        "\n7. Exit" +
                        "\n================================"
                );

                Console.Write("Enter your choice: ");
                string choice = Console.ReadLine();
                Console.WriteLine("\n================================");

                switch (choice)
                {
                    case "1": ui.AddBook(); break;
                    case "2": ui.ViewBooks(); break;
                    case "3": ui.SearchBooks(); break;
                    case "4": ui.BorrowBook(); break;
                    case "5": ui.ReturnBook(); break;
                    case "6": ui.DeleteBook(); break;
                    case "7": return;
                    default: Console.WriteLine("Invalid choice."); break;
                }
            }
        }
    }
}



/*
 *Current Design:
            Program.cs
                |
                v
            ConsoleUI                   (UI)
                |
                v
            LibraryService              (Service)
                |
                v
            IBookRepository             (Repository)
                |
                v
            InMemoryBookRepository      (Storage type)
                |
                v
            List<Book>                  (Storage Data Structure)

This is already a very respectable beginner LLD. 
 */
