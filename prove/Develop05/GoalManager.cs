
using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals = new List<Goal>();
    private int _score = 0;

    public void Start()
    {
        string choice = "";

        while (choice != "6")
        {
            Console.WriteLine();
            DisplayPlayerInfo();

            Console.WriteLine();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quit");

            Console.Write("Select a choice: ");
            choice = Console.ReadLine();

            Console.WriteLine();

            if (choice == "1")
            {
                CreateGoal();
            }
            else if (choice == "2")
            {
                ListGoalDetails();
            }
            else if (choice == "3")
            {
                SaveGoals();
            }
            else if (choice == "4")
            {
                LoadGoals();
            }
            else if (choice == "5")
            {
                RecordEvent();
            }
            else if (choice == "6")
            {
                Console.WriteLine("Goodbye! Keep working on your goals!");
            }
            else
            {
                Console.WriteLine("Invalid choice.");
            }
        }
    }

    public void DisplayPlayerInfo()
    {
        Console.WriteLine($"You have {_score} points.");
        Console.WriteLine($"Level: {GetLevel()}");
        Console.WriteLine($"Rank: {GetRank()}");
    }

    public void ListGoalNames()
    {
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetName()}");
        }
    }

    public void ListGoalDetails()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("You have no goals yet.");
            return;
        }

        Console.WriteLine("Your goals are:");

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

        Console.Write("Which type of goal would you like to create? ");
        string type = Console.ReadLine();

        if (type != "1" && type != "2" && type != "3")
        {
            Console.WriteLine("Invalid goal type.");
            return;
        }

        Console.Write("What is the name of your goal? ");
        string name = Console.ReadLine().Replace("|", "");

        Console.Write("What is a short description of it? ");
        string description = Console.ReadLine().Replace("|", "");

        int points = ReadNumber(
            "What is the amount of points associated with this goal? ", 1);

        if (type == "1")
        {
            SimpleGoal goal = new SimpleGoal(
                name, description, points);

            _goals.Add(goal);
        }
        else if (type == "2")
        {
            EternalGoal goal = new EternalGoal(
                name, description, points);

            _goals.Add(goal);
        }
        else if (type == "3")
        {
            int target = ReadNumber(
                "How many times must this goal be completed? ", 1);

            int bonus = ReadNumber(
                "What is the bonus for completing this goal? ", 0);

            ChecklistGoal goal = new ChecklistGoal(
                name, description, points, target, bonus);

            _goals.Add(goal);
        }

        Console.WriteLine("Goal created successfully!");
    }

    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("You have no goals to record.");
            return;
        }

        Console.WriteLine("Your goals are:");
        ListGoalNames();

        int goalNumber = ReadNumber(
            "Which goal did you accomplish? ", 1);

        if (goalNumber > _goals.Count)
        {
            Console.WriteLine("Invalid goal number.");
            return;
        }

        Goal goal = _goals[goalNumber - 1];

        if (goal.IsComplete())
        {
            Console.WriteLine("This goal is already completed.");
            return;
        }

        int oldLevel = GetLevel();

        int pointsEarned = goal.RecordEvent();

        _score += pointsEarned;

        Console.WriteLine($"Congratulations! You earned {pointsEarned} points!");
        Console.WriteLine($"You now have {_score} points.");

        if (GetLevel() > oldLevel)
        {
            Console.WriteLine();
            Console.WriteLine("***************************");
            Console.WriteLine("         LEVEL UP!");
            Console.WriteLine($"You are now Level {GetLevel()}!");
            Console.WriteLine($"Your rank is {GetRank()}!");
            Console.WriteLine("***************************");
        }
    }

    public void SaveGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine();

        try
        {
            using (StreamWriter outputFile = new StreamWriter(filename))
            {
                outputFile.WriteLine(_score);

                foreach (Goal goal in _goals)
                {
                    outputFile.WriteLine(goal.GetStringRepresentation());
                }
            }

            Console.WriteLine("Goals saved successfully!");
        }
        catch (Exception)
        {
            Console.WriteLine("Unable to save the goal file.");
        }
    }

    public void LoadGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine();

        if (!File.Exists(filename))
        {
            Console.WriteLine("File not found.");
            return;
        }

        try
        {
            string[] lines = File.ReadAllLines(filename);

            int loadedScore = int.Parse(lines[0]);

            List<Goal> loadedGoals = new List<Goal>();

            for (int i = 1; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split('|');

                string type = parts[0];
                string name = parts[1];
                string description = parts[2];
                int points = int.Parse(parts[3]);

                if (type == "SimpleGoal")
                {
                    bool isComplete = bool.Parse(parts[4]);

                    SimpleGoal goal = new SimpleGoal(
                        name, description, points, isComplete);

                    loadedGoals.Add(goal);
                }
                else if (type == "EternalGoal")
                {
                    EternalGoal goal = new EternalGoal(
                        name, description, points);

                    loadedGoals.Add(goal);
                }
                else if (type == "ChecklistGoal")
                {
                    int target = int.Parse(parts[4]);
                    int bonus = int.Parse(parts[5]);
                    int amountCompleted = int.Parse(parts[6]);

                    ChecklistGoal goal = new ChecklistGoal(
                        name, description, points,
                        target, bonus, amountCompleted);

                    loadedGoals.Add(goal);
                }
            }

            _score = loadedScore;
            _goals = loadedGoals;

            Console.WriteLine("Goals loaded successfully!");
        }
        catch (Exception)
        {
            Console.WriteLine("Unable to load the goal file.");
        }
    }

    public int GetLevel()
    {
        return (_score / 1000) + 1;
    }

    public string GetRank()
    {
        int level = GetLevel();

        if (level >= 10)
        {
            return "Eternal Champion";
        }
        else if (level >= 7)
        {
            return "Master";
        }
        else if (level >= 5)
        {
            return "Achiever";
        }
        else if (level >= 3)
        {
            return "Adventurer";
        }
        else
        {
            return "Beginner";
        }
    }

    private int ReadNumber(string prompt, int minimum)
    {
        Console.Write(prompt);

        int number;

        while (!int.TryParse(Console.ReadLine(), out number)
            || number < minimum)
        {
            Console.Write($"Please enter a number of at least {minimum}: ");
        }

        return number;
    }
}
