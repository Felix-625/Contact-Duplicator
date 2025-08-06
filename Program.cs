using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contact_Duplicator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var names = new List<string>();

            Console.WriteLine("Enter at least 15 names: ");

            for(int i =  0; i < 15; i++)
            {
             while(true)
                {
                    Console.Write("Name {0}: ", i + 1);
                    var name = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(name))
                    {
                        names.Add(name);
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Name cannot be empty. Please enter a valid name.");
                    }
                }
            }
            // Continue to allow more inputs if the user wants
            Console.WriteLine("You can enter more names or press Enter to finish:");

            while (true)
            {
                Console.Write($"Enter name #{names.Count + 1} (or press Enter to finish): ");
                string input = Console.ReadLine()?.Trim();
                if (string.IsNullOrEmpty(input))
                    break;

                names.Add(input);
            }

            // Use case-insensitive distinct and sort
            var distinctSortedNames = names
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(name => name, StringComparer.OrdinalIgnoreCase)
                .ToList();

            Console.WriteLine("\nDistinct and alphabetically sorted list of names:");
            foreach (var name in distinctSortedNames)
            {
                Console.WriteLine(name);
            }

        }
    }
}
