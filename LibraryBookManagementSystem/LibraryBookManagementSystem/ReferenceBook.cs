using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryBookManagementSystem
{
    internal class ReferenceBook : Book
    {
        public string Department { get; set; }

        public ReferenceBook(string title, string author, string isbn, string department)
            :base(title, author, isbn)
        {
            Department = department;
        }

        public override void DisplayBookInfo()
        {
            base.DisplayBookInfo();

            Console.WriteLine($"Department: {Department}");
        }
    }
}
