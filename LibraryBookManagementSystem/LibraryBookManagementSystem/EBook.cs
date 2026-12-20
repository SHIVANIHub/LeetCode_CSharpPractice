using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryBookManagementSystem
{
    internal class EBook : Book
    {
        public string FileFormat { get; set; }
        public EBook(string title, string author, string isbn, string fileFormat)
            : base(title, author, isbn)
        {
            FileFormat = fileFormat;
        }
        public override void DisplayBookInfo()
        {
            base.DisplayBookInfo();     //No need write base class properties again, just call the base class method to display those

            Console.WriteLine($"File Format: {FileFormat}");
        }
    }
}
