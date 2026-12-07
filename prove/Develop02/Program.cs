using System;

/*
Creativity and Exceeding Requirements:

1. Added mood tracking so users can record their emotions
   alongside their journal entries. Moods are displayed,
   saved, and loaded with each entry.

2. Added the ability to skip prompts when users do not know
   what to write about.

3. Prevented the same prompt from appearing twice in a row.

4. Added journal statistics that display total entries,
   total words, and average words per entry.

5. Added error handling for missing files, invalid file
   formats, and unsuccessful file operations.

6. Added input validation to prevent empty journal entries
   and invalid menu selections.

7. Expanded the list of journal prompts to ten questions.
*/

class Program
{
    static void Main(string[] args)
    {
        Journal journal = new Journal();
        Prompt prompt = new Prompt();

        string choice = "";

        Console.WriteLine("Welcome to the Journal Program!");

        while (choice != "6")
        {
            Console.WriteLine();
            Console.WriteLine("Please select an option:");
            Console.WriteLine("1. Write");
            Console.WriteLine("2. Display");
            Console.WriteLine("3. Load");
            Console.WriteLine("4. Save");
            Console.WriteLine("5. Statistics");
            Console.WriteLine("6. Quit");

            Console.Write("What would you like to do? ");

            choice = (Console.ReadLine() ?? "6").Trim();

            if (choice == "1")
            {
                string promptText;
                string response;

                do
                {
                    promptText = prompt.GetRandomPrompt();

                    Console.WriteLine();
                    Console.WriteLine(promptText);
                    Console.WriteLine("Type 'skip' for another prompt.");
                    Console.Write("> ");

                    response = Console.ReadLine() ?? "skip";

                    if (string.IsNullOrWhiteSpace(response))
                    {
                        Console.WriteLine("Your response cannot be empty.");
                    }

                } while (
                    response.Trim().ToLower() == "skip"
                    || string.IsNullOrWhiteSpace(response)
                );

                Console.Write("How are you feeling today? ");

                string mood = Console.ReadLine() ?? "";

                if (string.IsNullOrWhiteSpace(mood))
                {
                    mood = "Not specified";
                }

                mood = mood.Replace("|", "/");

                Entry entry = new Entry();

                entry._date = DateTime.Now.ToShortDateString();
                entry._promptText = promptText;
                entry._entryText = response;
                entry._mood = mood;

                journal.AddEntry(entry);

                Console.WriteLine("Entry added successfully!");
            }

            else if (choice == "2")
            {
                Console.WriteLine();
                journal.DisplayAll();
            }

            else if (choice == "3")
            {
                Console.Write("Filename: ");

                string filename = Console.ReadLine() ?? "";

                try
                {
                    journal.LoadFromFile(filename);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Unable to load journal: {ex.Message}");
                }
            }

            else if (choice == "4")
            {
                Console.Write("Filename: ");

                string filename = Console.ReadLine() ?? "";

                try
                {
                    journal.SaveToFile(filename);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Unable to save journal: {ex.Message}");
                }
            }

            else if (choice == "5")
            {
                journal.DisplayStatistics();
            }

            else if (choice == "6")
            {
                Console.WriteLine("Thank you for journaling!");
            }

            else
            {
                Console.WriteLine("Invalid option. Please try again.");
            }
        }
    }
}