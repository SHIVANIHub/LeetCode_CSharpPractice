using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace LibraryBookManagementSystem
{
    internal class JsonBookStorage
    {
        private const string FileName = "books.json";

        public static void Save(List<Book> books)
        {
            //Since it is ConsoleApp on Target Framework: .Net 4.7.2 which doesnt support System.Text.Json assembly. 
            //Hence migrate now to .NET 8 Console App: 
            /* Start a NEW .NET 8 Console App
             * Copy existing files
             * Continue from there
             */
            string json = Json.Serialize(books);
        }
    }
}
