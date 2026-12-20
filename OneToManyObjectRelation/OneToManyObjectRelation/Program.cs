using System;
using College;
using System.Collections.Generic;

namespace OneToManyObjectRelation
{
    public class Program
    {
        public static void Main(string[] args)
        {
            //create Student object
            Student stu = new Student();
            stu.RollNo = 1;
            stu.StudentName = "SHIVANI";
            stu.Email = "shivanibuzzes@gmail.com";

            //create collection of List object
            stu.Exam = new List<Examination>();
            //create Examination object
            stu.Exam.Add(new Examination()
            {
                ExaminationName = "Quaterly",
                Month = 09,
                Year = 2024,
                MaxMarks = 100,
                SecuredMarks = 95
            });
            stu.Exam.Add(new Examination()
            {
                ExaminationName = "Half Yearly",
                Month = 01,
                Year = 2025,
                MaxMarks = 100,
                SecuredMarks = 92
            });
            stu.Exam.Add(new Examination()
            {
                ExaminationName = "Annual",
                Month = 04,
                Year = 2025,
                MaxMarks = 100,
                SecuredMarks = 90
            });

            //print
            Console.WriteLine("RollNo:"+ stu.RollNo);
            Console.WriteLine("Student Name:" + stu.StudentName);
            Console.WriteLine("Email:" + stu.Email);
            foreach(Examination exam in stu.Exam)
            {
                Console.WriteLine($"{exam.ExaminationName}: {exam.Month}thMonth, {exam.Year}Year - {exam.SecuredMarks}/{exam.MaxMarks}");
            }

            Console.ReadKey();
        }
    }
}
