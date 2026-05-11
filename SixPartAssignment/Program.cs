using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // ==========================================
        // PART 1: Array Appending
        // ==========================================
        string[] phrases = { "Hello ", "Welcome ", "Goodbye " };

        Console.WriteLine("PART 1: Array Appending");
        Console.WriteLine("Please enter some text to append:");
        string userInput = Console.ReadLine();

        // Update each array element by appending the user's text
        for (int i = 0; i < phrases.Length; i++)
        {
            phrases[i] = phrases[i] + userInput;
        }

        // Print each string one at a time
        Console.WriteLine("\nUpdated Array Elements:");
        foreach (string phrase in phrases)
        {
            Console.WriteLine(phrase);
        }


        // ==========================================
        // PART 2: Infinite Loop & Fix
        // ==========================================
        Console.WriteLine("\nPART 2: Controlled Loop");

        int counter = 0;

        // Originally an infinite loop (while counter < 5), fixed by adding increment
        while (counter < 5)
        {
            Console.WriteLine("This loop is now controlled. Counter value: " + counter);

            // This increment line prevents the loop from running forever
            counter++;
        }


        // ==========================================
        // PART 3: Comparison Operators
        // ==========================================
        Console.WriteLine("\nPART 3: Comparison Operators");

        // Loop using the "<" operator
        Console.WriteLine("Loop using '<' operator:");
        for (int j = 0; j < 3; j++)
        {
            Console.WriteLine("Current index: " + j);
        }

        // Loop using the "<=" operator
        Console.WriteLine("\nLoop using '<=' operator:");
        for (int k = 0; k <= 3; k++)
        {
            Console.WriteLine("Current index: " + k);
        }


        // ==========================================
        // PART 4: Search Unique List
        // ==========================================
        Console.WriteLine("\nPART 4: Search Unique List");
        List<string> uniqueColors = new List<string> { "red", "green", "blue", "yellow", "orange" };

        Console.WriteLine("Enter a color to search for (red, green, blue, yellow, orange):");
        string searchInput = Console.ReadLine().ToLower();

        bool matchFound = false;

        for (int i = 0; i < uniqueColors.Count; i++)
        {
            if (uniqueColors[i] == searchInput)
            {
                Console.WriteLine("Match found at index: " + i);
                matchFound = true;
                break; // Stop loop once match is found
            }
        }

        if (!matchFound)
        {
            Console.WriteLine("Your input is not on the list.");
        }


        // ==========================================
        // PART 5: Search List with Duplicates
        // ==========================================
        Console.WriteLine("\nPART 5: Search List with Duplicates");
        List<string> names = new List<string> { "John", "Sarah", "John", "David", "Emma", "Sarah" };

        Console.WriteLine("Enter a name to search for (John, Sarah, David, Emma):");
        string nameSearch = Console.ReadLine();

        bool nameMatchFound = false;

        for (int i = 0; i < names.Count; i++)
        {
            if (names[i].Equals(nameSearch, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Match found at index: " + i);
                nameMatchFound = true;
            }
        }

        if (!nameMatchFound)
        {
            Console.WriteLine("Your input is not on the list.");
        }


        // ==========================================
        // PART 6: Identify Duplicates
        // ==========================================
        Console.WriteLine("\nPART 6: Identify Duplicates in List");
        List<string> fruits = new List<string> { "Apple", "Banana", "Orange", "Apple", "Pear", "Banana" };
        List<string> seenItems = new List<string>();

        foreach (string fruit in fruits)
        {
            if (seenItems.Contains(fruit))
            {
                Console.WriteLine($"{fruit} - this item has already appeared.");
            }
            else
            {
                Console.WriteLine($"{fruit} - this item is unique.");
                seenItems.Add(fruit);
            }
        }

        // Keep console open for the user
        Console.WriteLine("\nAll 6 Parts Complete. Press any key to exit...");
        Console.ReadKey();
    }
}

