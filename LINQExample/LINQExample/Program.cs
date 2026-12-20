using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace LINQExample
{
    class Employee
    {
        public int EmpID { get; set; }
        public string EmpName { get; set; }
        public string Job { get; set; }
        public string City { get; set; }
    }
    public class Program
    {
        public static void Main(string[] args)
        {
            List<Employee> employees = new List<Employee>()
            {
                new Employee() {EmpID=101, EmpName="Rio", Job="Designer", City="Boston"}, 
                new Employee() {EmpID=102, EmpName="Rolex", Job="Analyst", City="New York"}, 
                new Employee() {EmpID=103, EmpName="SHIVANI", Job="Developer", City="London"}, 
                new Employee() {EmpID=104, EmpName="Rajesh", Job="Developer", City="Tokyo"}
            };
            //print list of Employees
            Console.WriteLine($"List of Employees:");
            foreach (Employee emp in employees)
            {
                Console.WriteLine($"{emp.EmpID}, {emp.EmpName}, {emp.Job}, {emp.City}");
            }
            ///<summary>
            /// #1 ---- Where()
            ///</summary>
            //var result = employees.Where((emp) => emp.Job == "Developer");
            //Console.WriteLine($"\n\nThe count of result is {result.Count()}");

            ///<summary>
            /// #2 ---- Where()
            ///</summary>
            //IEnumerable<Employee> result = employees.Where(emp => emp.City == "London");
            //Console.WriteLine($"\n\nThe count of result is {result.Count()}");

            ///<summary>
            /// #3  ---- If supplied condition finds no matching result then it gives/contains an empty IEnumerable<> object (i.e., null)
            ///</summary>
            //IEnumerable<Employee> result = employees.Where(emp => emp.EmpName == "Twitter");
            //Console.WriteLine($"\n\nThe count of result is {result.Count()}");

            ///<summary>
            /// #4  ---- OrderBy() & OrderByDescending()
            ///</summary>
            //IOrderedEnumerable<Employee> result = employees.OrderBy(emp => emp.EmpName); //OrderByDescending(emp => emp.EmpName)
            //Console.WriteLine($"\n\nThe count of result is {result.Count()}");

            ///<summary>
            /// #5  ---- ThenBy() & ThenByDescending() to always followed by OrderBy()
            ///</summary>
            //IOrderedEnumerable<Employee> result = employees.OrderBy(emp => emp.Job).ThenBy(emp => emp.EmpName);    //OrderBy(emp => emp.Job).ThenByDescending(emp => emp.EmpName)
            //Console.WriteLine($"\n\nThe count of result is {result.Count()}");

            ///<summary>
            /// #6  ---- First() & FirstOrDefault()
            ///</summary>
            //Employee result = employees.First(emp => emp.Job == "Developer"); 
            //Console.WriteLine($"\n\nThe result is - {result.EmpID}, {result.EmpName}, {result.Job}, {result.City}");

            //FirstOrDefault
            try
            {
                Employee result = employees.FirstOrDefault(emp => emp.Job == "Manager");
                Console.WriteLine($"\n\nThe result is - {result.EmpName}, {result.Job}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Caught an exception: {ex.Message}");
            }
            ////Console.WriteLine($"\n\nThe result is - {result.EmpName}, {result.Job}"); //it will throw NullReferenceException as the condition supplied doesnt satisfy and you are trying to access an object which is referred as null, so either use try....catch or if....else
            //Employee result = employees.FirstOrDefault(emp => emp.Job == "Manager");
            //if (result == null) {
            //    Console.WriteLine($"\n\nNo manager is here");
            //}
            //else
            //{
            //    Console.WriteLine($"\n\nThe result is - {result.EmpName}, {result.Job}");
            //}


            //Console.WriteLine($"\n\nResult:");
            //foreach (Employee item in result)
            //{
            //    Console.WriteLine($"{item.EmpID}, {item.EmpName}, {item.Job}, {item.City}");
            //}

            Console.ReadKey();
        }
    }
}
