using System;
using System.IO;
using System.ComponentModel.DataAnnotations;
using System.IO.Enumeration;
using System.Runtime.CompilerServices;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        int userChoice = 0;
        int numPoints = 0;
        List<Goal> goals = new List<Goal>();
        while (userChoice != 6)
        {
            Console.WriteLine($"You have {numPoints} points.\n");
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quit");
            Console.Write("Select a choice from the menu: ");
            string userInput = Console.ReadLine();
            userChoice = int.Parse(userInput);
            // The user chooses "Create New Goal"
            if (userChoice == 1)
            {
                Console.WriteLine("They types of Goals are:");
                Console.WriteLine("  1. Simple Goal");
                Console.WriteLine("  2. Eternal Goal");
                Console.WriteLine("  3. Checklist Goal");
                Console.WriteLine("  4. Long-term Goal");
                Console.Write("Which type of goal would you like to create? ");
                string goalChoice = Console.ReadLine();
                int choiceNum = int.Parse(goalChoice);
                // If the user chooses "Simple Goal"
                if (choiceNum == 1)
                {
                    Console.Write("What is the name of your goal? ");
                    string title = Console.ReadLine();
                    Console.Write("What is a short description of it? ");
                    string description = Console.ReadLine();
                    Console.Write("What is the amount of points associated with this goal? ");
                    string userPoints = Console.ReadLine();
                    int points = int.Parse(userPoints);
                    SimpleGoal goal1 = new SimpleGoal(title, description, points);
                    goals.Add(goal1);
                }
                // If the user chooses "Eternal Goal"
                else if (choiceNum == 2)
                {
                    Console.Write("What is the name of your goal? ");
                    string title = Console.ReadLine();
                    Console.Write("What is a short description of it? ");
                    string description = Console.ReadLine();
                    Console.Write("What is the amount of points associated with this goal? ");
                    string userPoints = Console.ReadLine();
                    int points = int.Parse(userPoints);
                    EternalGoal goal2 = new EternalGoal(title, description, points);
                    goals.Add(goal2);
                }
                // If the user chooses "Checklist Goal"
                else if (choiceNum == 3)
                {
                    Console.Write("What is the name of your goal? ");
                    string title = Console.ReadLine();
                    Console.Write("What is a short description of it? ");
                    string description = Console.ReadLine();
                    Console.Write("What is the amount of points associated with this goal? ");
                    string userPoints = Console.ReadLine();
                    int points = int.Parse(userPoints);
                    Console.Write("How many times does this goal need to be accomplished for a bonus? ");
                    string userTimes = Console.ReadLine();
                    int timesCompleted = int.Parse(userTimes);
                    Console.Write("What is the bonus for accomplishing it that many times? ");
                    string textBonus = Console.ReadLine();
                    int bonus = int.Parse(textBonus);
                    ChecklistGoal goal3 = new ChecklistGoal(title, description, points, bonus, timesCompleted);
                    goals.Add(goal3);
                }
                else if (choiceNum == 4)
                {
                    Console.Write("What is the name of your goal? ");
                    string title = Console.ReadLine();
                    Console.Write("What is a short description of it? ");
                    string description = Console.ReadLine();
                    Console.Write("What is the grand total amount of points associated with this goal? ");
                    string pointsNeeded = Console.ReadLine();
                    int pointsNeededInt = int.Parse(pointsNeeded);
                    Console.Write("How many points will you earn each time you achieve it per time? ");
                    string points = Console.ReadLine();
                    int pointsPerTime = int.Parse(points);
                    LongTermGoal goal4 = new LongTermGoal(title, description, pointsPerTime, pointsNeededInt);
                    goals.Add(goal4);
                }
            }
            // The user chooses "List Goals"
            else if (userChoice == 2)
            {
                Console.WriteLine("The goals are:");
                for (int i = 0; i < goals.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {goals[i].Display()}");
                }
                Console.WriteLine();
            }
            // The user chooses "Save Goals"
            else if (userChoice == 3)
            {
                Console.Write("What is the filename for the goal file? ");
                string textFile = Console.ReadLine();
                
                using (StreamWriter outputFile = new StreamWriter(textFile))
                {
                    outputFile.WriteLine(numPoints);
                    foreach (Goal g in goals)
                    {
                        outputFile.WriteLine(g.GetSaveString());
                    }
                }
            }
            // The user chooses "Load Goals"
            else if (userChoice == 4)
            {
                Console.Write("What is the filename for the goal file? ");
                string textFile = Console.ReadLine();

                goals.Clear();
                string[] lines = File.ReadAllLines(textFile);

                numPoints = int.Parse(lines[0]);

                for (int i = 1; i < lines.Length; i++)
                {
                    string[] parts = lines[i].Split(':', ',');

                    string goalType = parts[0];
                    string title = parts[1];
                    string description = parts[2];
                    int points = int.Parse(parts[3]);
                    
                    if (goalType == "SimpleGoal")
                    {
                        SimpleGoal simpleGoal = new SimpleGoal(title, description, points);
                        bool completed = bool.Parse(parts[4]);
                        simpleGoal.SetComplete(completed);
                        goals.Add(simpleGoal);
                    }
                    else if (goalType == "EternalGoal")
                    {
                        goals.Add(new EternalGoal(title, description, points));
                    }
                    else if (goalType == "ChecklistGoal")
                    {
                        int bonusPoints = int.Parse(parts[4]);
                        int timesCompleted = int.Parse(parts[5]);
                        int inProgress = int.Parse(parts[6]);
                        ChecklistGoal checklistGoal = new ChecklistGoal(title, description, points, bonusPoints, timesCompleted);
                        checklistGoal.SetProgress(inProgress);
                        goals.Add(checklistGoal);
                    }
                    else if (goalType == "LongTermGoal")
                    {
                        int pointsSoFar = int.Parse(parts[4]);
                        int pointsNeeded = int.Parse(parts[5]);
                        LongTermGoal longTermGoal = new LongTermGoal(title, description, points, pointsNeeded);
                        longTermGoal.SetPointsSoFar(pointsSoFar);
                        goals.Add(longTermGoal);
                    }
                }

            }
            // The user chooses "Record Event"
            else if (userChoice == 5)
            {
                Console.WriteLine("The goals are:");
                for (int i = 0; i < goals.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {goals[i].GetTitle()}");
                }
                Console.Write("Which goal did you accomplish? ");
                string userNum = Console.ReadLine();
                int goalIndex = int.Parse(userNum);

                int totalPoints = goals[goalIndex - 1].RecordEvent();
                numPoints += totalPoints;

                Console.WriteLine($"Congratulations! You have earned {totalPoints} points!");
                Console.WriteLine($"You now have {numPoints} points.\n");  
            }
        }
    }
}