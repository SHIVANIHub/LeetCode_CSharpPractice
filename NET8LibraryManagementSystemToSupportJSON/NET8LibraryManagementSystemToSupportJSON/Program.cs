using NET8LibraryManagementSystemToSupportJSON.Entities;
using NET8LibraryManagementSystemToSupportJSON.Interfaces;
using NET8LibraryManagementSystemToSupportJSON.Repositories;
using NET8LibraryManagementSystemToSupportJSON.Services;

namespace NET8LibraryManagementSystemToSupportJSON
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("Hello, SHIVANI! Great Day!!");

            RunApplication();
        }

        private static void RunApplication()
        {
            IBookRepository repository = new InMemoryBookRepository();

            LibraryService service = new LibraryService(repository);

            ConsoleUI ui = new ConsoleUI(service);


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
 * In LibraryManagementSystem, the TargetFramework is .NET 4.7.2 which do not have built-in support for JSON storage ( System.Text.Json ) namespace and was not even able to install Newtonsoft.Json package explicitly from NuGET packagers (due to Adminstrator restrictions ).
 * So created fresh Project using .NET 8   (.NET Core)
 * 
 * 
 * What's the difference between SDK and Framework?
            SDK (Software Development Kit) contains tools required to build and run applications.
 
            The Target Framework determines which APIs and runtime our application will use.

            Example:
                Installed SDK: 9.0.318
 
                Target Framework: .NET 8

            This is completely valid.

One SDK can build multiple target frameworks.
 * 
 * 
 * Dependencies: Everything your project depends on
 * LibraryManagementSystem (with .NET 8)
      |
      +-- .NET Runtime
      +-- System Libraries
      +-- NuGet Packages
      +-- Analyzers
 * 
 * 
 * Framwworks: Set of libraries Microsoft provides
 * Frameworks
   |
   +-- Microsoft.NETCore.App
 * 
 *          Console
            List<T>
            Dictionary<K,V>
            String
            DateTime
            File
            LINQ
            Task
 * 
 * 
 * Analyzers: One of the coolest features in modern .NET. It is in-built code inspectors. 
 *          Eg: string name = null;
                Console.WriteLine(name.Length);
     Analyzer says before you run: Possible Null Reference Exception
 * 
 * 
| .NET Framework 4.7.2         | .NET 8                    |
| ---------------------------- | ------------------------- |
| Explicit using System        | Implicit Usings           |
| Newtonsoft.Json often needed | System.Text.Json built-in |
| Old csproj style             | SDK-style csproj          |
| Windows only                 | Cross-platform            |
| No top-level statements      | Supported                 |
| Older DI support             | Built-in ecosystem        |
 
 */


