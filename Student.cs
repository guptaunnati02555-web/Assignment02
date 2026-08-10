// Question 1



using System;

namespace Assignment02

{
    public class Student
    {
        public string Name = "Unnati";

        private int Age = 22;

        protected string Department = "Computer Applications";

        internal double CGPA = 8.5;

        protected internal string College = "GLA University";

        private protected string Address = "Mathura";

        public void Display()
        {
            Console.WriteLine("Name       : " + Name);
            Console.WriteLine("Age        : " + Age);
            Console.WriteLine("Department : " + Department);
            Console.WriteLine("CGPA       : " + CGPA);
            Console.WriteLine("College    : " + College);
            Console.WriteLine("Address    : " + Address);
        }
    }
}