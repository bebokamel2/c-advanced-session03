using System;
using System.Collections.Generic;
using System.Text;

namespace Adavanced_3
{
    internal class History
    {
        Stack<string> browserHistory = new();

        public void VisitPage()
        {
            browserHistory.Push("google.com");
            browserHistory.Push("github.com");
            browserHistory.Push("stackoverflow.com");
            browserHistory.Push("youtube.com");
            browserHistory.Push("claude.ai");
            
        }
        public void Pop()
        {
            for (int i = 0; i < 3; i++)
            {
                string page = browserHistory.Pop();
                Console.WriteLine($"Leaving page: {page}");
            }
            
            Console.WriteLine($"Current page: {browserHistory.Peek()}");
        }
        public void TryPop()
        {
            if (browserHistory.TryPop(out string? page))
            {
                Console.WriteLine($"Leaving page: {page}");
            }
            else
            {
                Console.WriteLine("No pages in history.");
            }
            // Why?
            // TryPop() tries to remove and return the top element.
            // If the Stack is empty, it returns false.
            // No Runtime Exception occurs.
            // The out parameter gets the default value (null for string).
        }


    }
}
