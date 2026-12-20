using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryBookManagementSystem
{
    //Contract for Console UI actions
    internal interface ILibraryOperations
    {
        void AddBook();
        void ViewBooks();
        void SearchBooks();
        void BorrowBook();
        void ReturnBook();
        void DeleteBook();
    }
}
