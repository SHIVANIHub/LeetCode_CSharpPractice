using NET8LibraryManagementSystemToSupportJSON.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NET8LibraryManagementSystemToSupportJSON.Interfaces;

//This interface declares the contract for book storage i.e., how the data is stored
//Provides actual storage (in-memory list, file, DB).
//This step makes your system flexible — you can swap storage (in‑memory, file, database) without touching the business logic.
internal interface IBookRepository
{
    void Add(Book book);
    List<Book> GetAll();
    List<Book> Search(string keyword);

    //Get a book by its ISBN, returns null if not found
    Book GetByISBN(string isbn);

    //Delete based on ISBN, returns the deleted book if found, otherwise null
    Book Delete(string isbn);

    //For Enhancement#6: JSON Storage
    void SaveChanges();
}
