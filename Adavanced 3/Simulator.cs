using System;
using System.Collections.Generic;
using System.Text;

namespace Adavanced_3
{
    internal class Simulator
    {
        Queue<string> queue = new Queue<string>(new[] { "Report.pdf", "Invoice.pdf", "Letter.docx", "Resume.pdf", "Photo.jpg" });

        public void PrintQueue()
        {
            Console.WriteLine("Print Queue:");
            foreach (var item in queue)
            {
                Console.WriteLine(item);
                Console.WriteLine(item.Count());
            }

        }
        public void Peek()
        {
           var item = queue.Peek();
            Console.WriteLine(item);
        }

        public void Dequeue()
        {
            var item = queue.Dequeue();
            foreach (var i in queue)
            {
                Console.WriteLine($"Printing : [{i}]");
            }
                
        }
        public void TryDequeue()
        {
            if (queue.TryDequeue(out string? item))
            {
                Console.WriteLine($"Printing: [{item}]");
            }
            else
            {
                Console.WriteLine("Queue is empty.");
            }
            // Why?
            // TryDequeue() tries to remove and return the first element.
            // If the Queue is empty, it returns false.
            // No Runtime Exception occurs.
            // The out parameter gets the default value (null for string).
        }
    }
}
