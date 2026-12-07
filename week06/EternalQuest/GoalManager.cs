using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals;
    private int _score;

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }

    public void Start()
    {
        string choice = "";

        while (choice != "6")
        {
            DisplayPlayerInfo();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quit");
            Console.Write("Select a choice from the menu: ");
            choice = Console.ReadLine()?.Trim() ?? "";

            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    CreateGoal();
                    break;
                case "2":
                    ListGoalDetails();
                    break;
                case "3":
                    SaveGoals();
                    break;
                case "4":
                    LoadGoals();
                    break;
                case "5":
                    RecordEvent();
                    break;
                case "6":
                    Console.WriteLine("Goodbye! Keep progressing on your Eternal Quest.");
                    break;
                default:
                    Console.WriteLine("Please select a valid option (1-6).");
                    break;
            }

            if (choice != "6")
            {
                Console.WriteLine();
            }
        }
    }

    public void DisplayPlayerInfo()
    {
        Console.WriteLine($"You have {_score} points.");
        Console.WriteLine();
    }

    public void ListGoalNames()
    {
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetShortName()}");
        }
    }

    public void ListGoalDetails()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals have been created yet.");
            return;
        }

        Console.WriteLine("The goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    public void CreateGoal()
    {
        Console.WriteLine("The types of Goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        Console.WriteLine("  4. Negative Goal (Bad Habit)");
        Console.Write("Which type of goal would you like to create? ");
        string goalType = Console.ReadLine()?.Trim() ?? "";

        if (goalType != "1" && goalType != "2" && goalType != "3" && goalType != "4")
        {
            Console.WriteLine("Invalid goal type.");
            return;
        }

        Console.Write("What is the name of your goal? ");
        string name = Console.ReadLine() ?? "";

        Console.Write("What is a short description of it? ");
        string description = Console.ReadLine() ?? "";

        int points = ReadPositiveInt("What is the amount of points associated with this goal? ");

        switch (goalType)
        {
            case "1":
                _goals.Add(new SimpleGoal(name, description, points));
                break;

            case "2":
                _goals.Add(new EternalGoal(name, description, points));
                break;

            case "3":
                int target = ReadPositiveInt("How many times does this goal need to be accomplished for a bonus? ");
                int bonus = ReadPositiveInt("What is the bonus for accomplishing it that many times? ");
                _goals.Add(new ChecklistGoal(name, description, points, target, bonus));
                break;

            case "4":
                _goals.Add(new NegativeGoal(name, description, points));
                break;
        }

        Console.WriteLine("Goal created successfully!");
    }

    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals available to record an event.");
            return;
        }

        Console.WriteLine("The goals are:");
        ListGoalNames();
        Console.Write("Which goal did you accomplish? ");

        if (!int.TryParse(Console.ReadLine(), out int selection) || selection < 1 || selection > _goals.Count)
        {
            Console.WriteLine("Invalid selection.");
            return;
        }

        Goal selectedGoal = _goals[selection - 1];
        int earnedPoints = selectedGoal.RecordEvent();
        _score += earnedPoints;

        Console.WriteLine($"You now have {_score} points.");
    }

    public void SaveGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine()?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(filename))
        {
            Console.WriteLine("Filename cannot be empty.");
            return;
        }

        using (StreamWriter outputFile = new StreamWriter(filename))
        {
            outputFile.WriteLine(_score);

            foreach (Goal goal in _goals)
            {
                outputFile.WriteLine(goal.GetStringRepresentation());
            }
        }

        Console.WriteLine($"Goals saved to {filename}.");
    }

    public void LoadGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine()?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(filename) || !File.Exists(filename))
        {
            Console.WriteLine("File not found.");
            return;
        }

        string[] lines = File.ReadAllLines(filename);
        if (lines.Length == 0 || !int.TryParse(lines[0], out int loadedScore))
        {
            Console.WriteLine("Invalid file format.");
            return;
        }

        List<Goal> loadedGoals = new List<Goal>();

        for (int i = 1; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i]))
            {
                continue;
            }

            Goal parsedGoal = ParseGoalLine(lines[i]);
            if (parsedGoal != null)
            {
                loadedGoals.Add(parsedGoal);
            }
        }

        _score = loadedScore;
        _goals = loadedGoals;
        Console.WriteLine($"Goals loaded from {filename}.");
    }

    private Goal ParseGoalLine(string line)
    {
        string[] typeAndData = line.Split(':', 2);
        if (typeAndData.Length < 2)
        {
            return null;
        }

        string goalType = typeAndData[0];
        string[] parts = typeAndData[1].Split('|');

        switch (goalType)
        {
            case "SimpleGoal":
                if (parts.Length >= 4 &&
                    int.TryParse(parts[2], out int simplePoints) &&
                    bool.TryParse(parts[3], out bool isComplete))
                {
                    return new SimpleGoal(parts[0], parts[1], simplePoints, isComplete);
                }
                break;

            case "EternalGoal":
                if (parts.Length >= 3 &&
                    int.TryParse(parts[2], out int eternalPoints))
                {
                    return new EternalGoal(parts[0], parts[1], eternalPoints);
                }
                break;

            case "ChecklistGoal":
                if (parts.Length >= 6 &&
                    int.TryParse(parts[2], out int checklistPoints) &&
                    int.TryParse(parts[3], out int target) &&
                    int.TryParse(parts[4], out int bonus) &&
                    int.TryParse(parts[5], out int amountCompleted))
                {
                    return new ChecklistGoal(parts[0], parts[1], checklistPoints, target, bonus, amountCompleted);
                }
                break;

            case "NegativeGoal":
                if (parts.Length >= 3 &&
                    int.TryParse(parts[2], out int negativePoints))
                {
                    return new NegativeGoal(parts[0], parts[1], negativePoints);
                }
                break;
        }

        return null;
    }

    private int ReadPositiveInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value) && value > 0)
            {
                return value;
            }
            Console.WriteLine("Please enter a valid positive number.");
        }
    }
}