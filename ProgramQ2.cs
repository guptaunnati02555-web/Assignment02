// Question 3


using Assignment02;
using System;

namespace Assignment02

{
    class ProgramQ2
    {
        static void Main2(string[] args)
        {
            Student student = new Student();

            Console.WriteLine(" LAB QUESTION 1 ");
            student.Display();

            Console.WriteLine();

            Console.WriteLine(" LAB QUESTION 2 ");

            TestStudent test = new TestStudent();
            test.Test();
        }
    }
}