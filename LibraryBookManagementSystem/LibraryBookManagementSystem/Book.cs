using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryBookManagementSystem
{
    internal class Book
    {
        public string Title { get; set; }

        //ISBN is a unique identifier for books, so it should be immutable after creation. Therefore, we can make the ISBN property read-only by using a private setter or by initializing it in the constructor and not providing a public setter.
        public string ISBN { get; }

        public string Author { get; set; }
        public bool IsAvailable { get; set; }
        public Book(string title, string author, string isbn) 
        { 
            Title = title;
            Author = author;
            ISBN = isbn;
            IsAvailable = true;
        }

        public virtual void DisplayBookInfo()
        {
            Console.WriteLine("\n");
            Console.WriteLine("--------");
            Console.WriteLine("Title : " + (Title ?? string.Empty));  
            Console.WriteLine("Author: " + (Author ?? string.Empty));
            Console.WriteLine("ISBN    : " + (ISBN ?? string.Empty));
            Console.WriteLine("IsAvailable: " + (IsAvailable));
            Console.WriteLine("--------");
        }

        public override string ToString()
        {
            return $"Title: {Title}, Author: {Author}, ISBN: {ISBN}";
        }
    }
}



/*
 * Enhancement 5: To attain Inheritance and Polymorphism, we going to create 2 child classes: EBook and ReferenceBook, which will inherit from the Book parent class:
        EBook is a digital book that can be downloaded/read electronically (PDF, EPUB, etc.).
        ReferenceBook is a special book meant for consultation only, such as dictionaries or encyclopedias or research journals. These are typically library-only resources.
        An EBook can usually be borrowed/downloaded by users.
        A ReferenceBook typically cannot be borrowed and must remain available in the library.
        Both are types of Book, which is why they inherit from the Book class and share common properties (Title, Author, ISBN).
 */
