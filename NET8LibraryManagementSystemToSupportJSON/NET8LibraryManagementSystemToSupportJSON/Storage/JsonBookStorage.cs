using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;

using NET8LibraryManagementSystemToSupportJSON.Entities;
using System.Diagnostics.CodeAnalysis;

namespace NET8LibraryManagementSystemToSupportJSON.Storage;

/*  Currently:
 *          ConsoleUI
                ↓
            LibraryService
                ↓
            InMemoryBookRepository
                ↓
            List<Book>
    The problem is List<Book> lives in RAM. When the application closes: RAM gets cleared and all books disappear.

    Enhancement#6:
    So, as to store persistently we are converting it to JSON Storage so that file should live on disk and whenever you run Console App it shows up all books created earlier and their statuses!
            ConsoleUI
                ↓
            LibraryService
                ↓
            IBookRepository
                ↓
            InMemoryBookRepository
                ↓
            JsonBookStorage
                ↓
            books.json



    Example: books.json
            [
              {
                "Title": "Mathematics",
                "Author": "Ramanujam",
                "ISBN": "101",
                "IsAvailable": true
              }
            ]


File API:
Built into: System.IO
Important methods: 
            File.Exists()
            File.ReadAllText()
            File.WriteAllText()
You'll use these throughout your career!
 */

internal static class JsonBookStorage
{
    private const string FileName = "books.json";

    [RequiresDynamicCode("Calls System.Text.Json.JsonSerializer.Serialize<TValue>(TValue, JsonSerializerOptions)")]
    public static void Save(List<Book> books)
    {
        //JsonSerializer.Serialize() converts Class object "List<Book>" into JSON format
        string json = JsonSerializer.Serialize(books, 
                                                new JsonSerializerOptions
                                                {
                                                    WriteIndented = true
                                                });

        //then save that JSON into a file called books.json, if it doesn't exist (i.e., on the first time); from 2nd time it overwrites!
        File.WriteAllText(FileName, json);
        /*
         * .NET 8 Concept:
                Notice we're doing Save() every time something changes i.e., Adding/Deleting/Borrowing/Returning:
                    File.WriteAllText(...)
                This is called: Persistence (Keeping application state outside memory.)

                Examples:
                    JSON File
                    Database
                    Redis Cache
                    Azure Blob Storage
                Same concept, different storage technologies.
         */
    }

    public static List<Book> Load()
    {
        if(!File.Exists(FileName))
        {
            return new List<Book>();
        }

        string json = File.ReadAllText(FileName);

        //JsonSerializer.Deserialize() converts JSON back to object "List<Book>"
        return JsonSerializer.Deserialize<List<Book>>(json) ?? new List<Book>();
    }
}
