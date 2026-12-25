using System;
using System.Collections.Generic;
using System.Text;

namespace Adavanced_3
{
    internal class PhoneNumber
    {
        Dictionary<string, string> contacts = new Dictionary<string, string>();

        public void AddContact(string name, string number)
        {
            contacts["John"] = "12345678";
            try
            {
               contacts.Add(name, number);
            }
            catch (ArgumentException)
            {
                Console.WriteLine("Contact already exists.");
            }
            contacts.TryAdd(name, number);
            Console.WriteLine($"Added contact: {name} - {number}");
        }
        public void SearchForContact(string name)
        {
            if (contacts.TryGetValue(name, out string? number))
            {
                Console.WriteLine($"Found contact: {name} - {number}");
            }
            else
            {
                Console.WriteLine($"Contact not found: {name}");
            }
        }
        public void NotFoundContact(string name)
        {
            string contact = contacts.GetValueOrDefault(name, "Not Found");

            Console.WriteLine(contact);
        }
        public void PrintAll()
        {
            foreach(var contact in contacts)
            {
                Console.WriteLine($"Keys: {contact.Key}, \nValue: {contact.Value}");
            }
        }
    }
}
