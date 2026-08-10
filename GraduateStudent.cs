// Question 3



using Assignment02;
using System;
using System.Net;
using System.Xml.Linq;

namespace Assignment02

{
    public class GraduateStudent : Student
    {
        public void ShowData()
        {
            Console.WriteLine("Through Inheritance:");

            Console.WriteLine("Name: " + Name);
            Console.WriteLine("Department: " + Department);
            Console.WriteLine("CGPA: " + CGPA);
            Console.WriteLine("College: " + College);
            Console.WriteLine("Address: " + Address);

            // Age is private, so it cannot be accessed here.
            // Console.WriteLine("Age: " + Age);
        }

        public void ShowThroughObject()
        {
            Student s = new Student();

            Console.WriteLine();
            Console.WriteLine("Through Student Object:");

            Console.WriteLine("Name: " + s.Name);
            Console.WriteLine("CGPA: " + s.CGPA);
            Console.WriteLine("College: " + s.College);

            // These cannot be accessed through Student object:
            // Console.WriteLine(s.Age);
            // Console.WriteLine(s.Department);
            // Console.WriteLine(s.Address);
        }
    }
}