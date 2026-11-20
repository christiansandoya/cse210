using System;
using System.Collections.Generic;

// Exceeding Requirements:
// Instead of hardcoding a single scripture, this program stores a list of five different
// scriptures (including both single verses and verse ranges) and presents an interactive
// numbered menu so the user can choose which passage they want to memorize.

class Program
{
    static void Main(string[] args)
    {
        // List of scriptures to choose from
        List<Scripture> scriptures = new List<Scripture>
        {
            new Scripture(new Reference("Proverbs", 3, 5, 6), "Trust in the Lord with all thine heart and lean not unto thine own understanding. In all thy ways acknowledge him, and he shall direct thy paths."),
            new Scripture(new Reference("John", 3, 16), "For God so loved the world, that he gave his only begotten Son, that whosoever believeth in him should not perish, but have everlasting life."),
            new Scripture(new Reference("Mosiah", 2, 41), "And moreover, I would desire that ye should consider on the blessed and happy state of those that keep the commandments of God. For behold, they are blessed in all things, both temporal and spiritual; and if they hold out faithful to the end they are received into heaven, that thereby they may dwell with God in a state of never-ending happiness. O remember, remember that these things are true; for the Lord God hath spoken it."),
            new Scripture(new Reference("Doctrine and Covenants", 4, 4), "For behold the field is white already to harvest; and lo, he that thrusteth in his sickle with his might, the same layeth up in store that he perisheth not, but bringeth salvation to his soul;"),
            new Scripture(new Reference("Moses", 1, 39), "For behold, this is my work and my glory—to bring to pass the immortality and eternal life of man.")
        };

        Scripture selectedScripture = null;

        // Display a numbered menu of scripture references and validate the user's selection.
        while (selectedScripture == null)
        {
            Console.Clear();
            Console.WriteLine("Select a scripture to memorize:");
            Console.WriteLine();

            for (int i = 0; i < scriptures.Count; i++)
            {
                // Display only the formatted reference for each menu option
                Console.WriteLine($"{i + 1}. {scriptures[i].GetReferenceText()}");
            }

            Console.WriteLine();
            Console.Write("Enter the number of your choice: ");
            string choiceInput = Console.ReadLine();

            if (int.TryParse(choiceInput, out int choice) && choice >= 1 && choice <= scriptures.Count)
            {
                selectedScripture = scriptures[choice - 1];
            }
        }

        // Main memorization loop: display the scripture and hide random words until complete or quit.
        while (true)
        {
            Console.Clear();
            Console.WriteLine(selectedScripture.GetDisplayText());

            if (selectedScripture.IsCompletelyHidden())
            {
                break;
            }

            Console.WriteLine();
            Console.WriteLine("Press Enter to continue or type 'quit' to exit.");
            string input = Console.ReadLine();

            if (input == "quit")
            {
                break;
            }
            
            selectedScripture.HideRandomWords(3);
        }
    }
}