using System;
using System.Collections.Generic;
using System.Text;

namespace Adavanced_3
{
    internal class EmailAdresses
    {
        HashSet<string> names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        public void AddEmail(string email)
        {
            names.Add("ahmed@test.com"); 
            names.Add("AHMED@test.com"); 
            names.Add("sara@test.com"); 
            names.Add("Sara@Test.Com"); 
        }
        public void PrintEmails()
        {
            var count = names.Count;
            Console.WriteLine($"Total emails: {count}");
            // Why?
            // HashSet does not allow duplicate elements.
            // OrdinalIgnoreCase makes "Ahmed@gmail.com" and "ahmed@gmail.com" equal.
            // The same applies to Mohamed's email.
            // Therefore, only 3 unique emails are stored
        }
        HashSet<int> setA = new HashSet<int> { 1, 2, 3, 4, 5 };

        HashSet<int> setB = new HashSet<int> { 4, 5, 6, 7, 8 };
        public void PrintUnion()
        {
            var union = new HashSet<int>(setA);
            union.UnionWith(setB);
            Console.WriteLine("Union of setA and setB:");
            foreach (var item in union)
            {
                Console.WriteLine(item);
            }
        }
        public void PrintIntersection()
        {
            var intersection = new HashSet<int>(setA);
            intersection.IntersectWith(setB);
            Console.WriteLine("Intersection of setA and setB:");
            foreach (var item in intersection)
            {
                Console.WriteLine(item);
            }
        }
        public void PrintExpected()
        {
            var expected = new HashSet<int>(setA);
            expected.ExceptWith(setB);
            Console.WriteLine("Expected of setA and setB:");
            foreach (var item in expected)
            {
                Console.WriteLine(item);
            }
        }
        public void Difference()
        {
            HashSet<int> subset = [1, 2];

            bool result = subset.IsSubsetOf(setA);

            Console.WriteLine(result); 
        }
    }
}
