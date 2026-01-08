using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asignar_ACTIVITY1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Kenji L. Asignar ACTIVITY 1: Single Dimensional Array in Procedural Programming
            //Build a procedural program that will allow the user to store elements into an array and display the elements either in descending or ascending order.
            //Choose a theme for the elements that you would like your user to input into your array. Consider a minimum of 5 or a maximum of 10 as the size or length of your array. 

            //Your program must anticipate incorrect entries and other constraints from the user entry. (OPTIONAL)

            //Choose only one theme among the ones given below:
            //E. Name of Municipalities in Cebu Province


            // Ask how many municipalities the user wants to enter (must be 5-10)
            int n = 0;
            while (true)
            {
                Console.Write("How many municipalities in Cebu Province will you enter? (5-10): ");
                string nInput = Console.ReadLine();
                if (int.TryParse(nInput, out n))
                {
                    if (n >= 5 && n <= 10)
                    {
                        break;
                    }
                }
                // Oops, user gave something wrong - make them try again!
                Console.WriteLine("Invalid input. Please enter a number from 5 to 10.");
            }

            // Get the names one by one from the user
            string[] municipalities = new string[n];
            for (int i = 0; i < n; i++)
            {
                Console.Write($"Enter municipality #{i + 1}: ");
                string entry = Console.ReadLine();
                // Make sure user doesn't just hit enter or type spaces
                while (string.IsNullOrWhiteSpace(entry))
                {
                    Console.WriteLine("Entry cannot be empty. Please try again.");
                    Console.Write($"Enter municipality #{i + 1}: ");
                    entry = Console.ReadLine();
                }
                municipalities[i] = entry;
            }

            // See if the user wants ascending or descending order
            string order = "";
            while (true)
            {
                Console.Write("Display order: (A)scending or (D)escending? ");
                order = Console.ReadLine();
                // Only accept A or D (not something random!)
                if (!string.IsNullOrWhiteSpace(order) &&
                    (order.Equals("A", StringComparison.OrdinalIgnoreCase) || order.Equals("D", StringComparison.OrdinalIgnoreCase)))
                {
                    break;
                }
                // Remind user if it wasn't A or D
                Console.WriteLine("Invalid choice. Please enter 'A' or 'D'.");
            }

            // Sort the array (puts it A-Z by default)
            Array.Sort(municipalities);
            // If user picked descending, flip the order
            if (order.Equals("D", StringComparison.OrdinalIgnoreCase))
            {
                Array.Reverse(municipalities);
            }

            // output ofSS what the user entered!
            Console.WriteLine("\nMunicipalities in Cebu Province:");
            foreach (string m in municipalities)
            {
                Console.WriteLine(m);
            }

            Console.ReadKey();
        }
    }
}