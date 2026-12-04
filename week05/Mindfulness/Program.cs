// Showing Creativity and Exceeding Requirements:
// This program tracks how many times each mindfulness activity is completed during
// the current session and displays a summary breakdown when the user chooses to quit,
// encouraging consistent practice across all three activities.

using System;

class Program
{
    static void Main(string[] args)
    {
        int breathingCount = 0;
        int reflectingCount = 0;
        int listingCount = 0;

        bool running = true;

        while (running)
        {
            Console.Clear();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine("  2. Start reflecting activity");
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine("  4. Quit");
            Console.Write("Select a choice from the menu: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    BreathingActivity breathingActivity = new BreathingActivity();
                    breathingActivity.Run();
                    breathingCount++;
                    break;

                case "2":
                    ReflectingActivity reflectingActivity = new ReflectingActivity();
                    reflectingActivity.Run();
                    reflectingCount++;
                    break;

                case "3":
                    ListingActivity listingActivity = new ListingActivity();
                    listingActivity.Run();
                    listingCount++;
                    break;

                case "4":
                    running = false;
                    break;

                default:
                    Console.WriteLine("Please enter a valid option (1-4).");
                    System.Threading.Thread.Sleep(1500);
                    break;
            }
        }

        Console.Clear();
        Console.WriteLine("Session Summary:");
        Console.WriteLine($"  Breathing Activity:  {breathingCount}");
        Console.WriteLine($"  Reflecting Activity: {reflectingCount}");
        Console.WriteLine($"  Listing Activity:    {listingCount}");
        Console.WriteLine();
        Console.WriteLine("Thank you for taking time for mindfulness today!");
    }
}