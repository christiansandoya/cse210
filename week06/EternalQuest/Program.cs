using System;

/* Showing Creativity and Exceeding Requirements:
I added a NegativeGoal class that inherits from Goal to track bad habits.
It overrides RecordEvent() to subtract points from the total score when recorded,
GetDetailsString() to show a [!] mark and the penalty points, and GetStringRepresentation()
so it can be saved and loaded from a file. I also added input validation for menu
choices and numbers so the program doesn't crash on invalid input. */

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}