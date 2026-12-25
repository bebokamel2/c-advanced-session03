using System;
using System.Collections.Generic;
using System.Text;

namespace Adavanced_3
{
    internal class StudentsGrades
    {
       public List<int> grades = [85,92,78,95,88,70,100,65];
        public void PrintGrades()
        {
            
            foreach (var grade in grades)
            {
               int count = grades.Count();
                int first = grades.First();
                int last = grades.Last();
                Console.WriteLine($"Count: {count}, First: {first}, Last: {last}");
            }
            grades.Sort();
            Console.WriteLine("Grades sorted:");
            foreach (var grade in grades)
            {
                Console.WriteLine(grade);
            }
        }
        public void GetThefirstGrade()
        {
            int first = grades.First();
            Console.WriteLine($"The first grade is: {first}");
        }
        public void GetTheLastGrade()
        {
            for(int i = 75; i <= 100; i++)
            {
                if (grades.Contains(i))
                {
                    Console.WriteLine($"The last grade is: {i}");
                    break;
                }
            }
            //if (grades.Contains(75))
            //{
            //    Console.WriteLine("There is a grade below 75.");
            //}
        }
        public void RemoveGrade()
        {
            for(int i = 75; i <= 100; i++)
            {
                if (grades.Contains(i))
                {
                    grades.Remove(i);
                    Console.WriteLine($"Removed grade: {i}");
                    break;
                }
            }
        }
        public void TheBest()
        {
            if(grades.Contains(100))
            {
                Console.WriteLine("The best grade is 100.");
            }
            else
            {
                Console.WriteLine("There is no grade of 100.");
            }
        }
        public List<string> ChangeGrades()
        {
            return grades.Select(grade => $"Grade: {grade}").ToList();

        }

    }
}
