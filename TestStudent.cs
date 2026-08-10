// Question 2



using Assignment02;
using System;

namespace Assignment02

{
    public class TestStudent
    {
        public void Test()
        {
            Student s = new Student();

            // Accessible members

            Console.WriteLine("Name: " + s.Name);

            Console.WriteLine("CGPA: " + s.CGPA);

            Console.WriteLine("College: " + s.College);


            //  members are NOT accessible:

            // Console.WriteLine("Age: " + s.Age);
            // Console.WriteLine("Department: " + s.Department);
            // Console.WriteLine("Address: " + s.Address);
        }
    }
}