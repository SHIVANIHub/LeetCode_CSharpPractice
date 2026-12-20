using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using ECommerceApplication;

namespace CollectionOfObjectsExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //create an empty collection
            List<Product> products = new List<Product>();

            string choice=null;
            //loop to read data from user
            do
            {
                try
                {
                    //Enter product details
                    Console.WriteLine("Enter ProductID: ");
                    int pId = int.Parse(Console.ReadLine());

                    Console.WriteLine("Enter ProductName: ");
                    string pName = Console.ReadLine();

                    Console.WriteLine("Enter Price: ");
                    double unitPrice = double.Parse(Console.ReadLine());

                    Console.WriteLine("Enter Date of manufacture (yyyy-mm-dd): ");
                    DateTime dom = DateTime.Parse(Console.ReadLine());

                    //create a new object of Product class
                    Product product = new Product()
                    {
                        ProductID = pId,
                        ProductName = pName,
                        Price = unitPrice,
                        DateOfManufacture = dom
                    };

                    //add Product object to the collection list - List<Product> products = new List<Product>();
                    products.Add(product);

                    Console.WriteLine("Product added successfully. \n");

                    //ask user if he wants to continue or not
                    Console.WriteLine("Do you wish to continue? (Yes/No):");
                    choice = Console.ReadLine();
                }
                catch (Exception ex) {
                    Console.WriteLine($"Caught an exception: '{ex.Message}'.");
                }
            } while (choice == "Yes" || choice == "y"); //(choice != null && choice != "No" && choice != "no");

            Console.WriteLine("\n Products List:");

            //foreach loop to iterate through all collection of 'product' objects
            foreach (Product item in products)
            {
                Console.WriteLine($"{item.ProductID} {item.ProductName} {item.Price} {item.DateOfManufacture.ToShortDateString()}");
            }
        }
    }
}
