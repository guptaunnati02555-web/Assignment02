// Question 3



using Assignment02;
using System;

namespace Assignment02

{
    class ProgramQ3
    {
        static void Main3(string[] args)
        {
            Console.WriteLine(" LAB QUESTION 1 ");

            Student student = new Student();
            student.Display();

            Console.WriteLine();

            Console.WriteLine(" LAB QUESTION 2 ");

            TestStudent test = new TestStudent();
            test.Test();

            Console.WriteLine();

            Console.WriteLine(" LAB QUESTION 3 ");

            GraduateStudent graduate = new GraduateStudent();

            graduate.ShowData();

            graduate.ShowThroughObject();
        }
    }
}