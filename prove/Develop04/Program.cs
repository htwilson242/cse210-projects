// Exceeding Requirements:
// I added a session activity log that tracks how many times
// the user completes each mindfulness activity.
// I also made sure reflection questions do not repeat
// until all available questions have been used.

using System;

class Program
{
    static void Main(string[] args)
    {
        BreathingActivity breathing = new BreathingActivity();
        ReflectingActivity reflecting = new ReflectingActivity();
        ListingActivity listing = new ListingActivity();

        int breathingCount = 0;
        int reflectingCount = 0;
        int listingCount = 0;

        string choice = "";

        while (choice != "5")
        {
            Console.Clear();

            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine("  2. Start reflecting activity");
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine("  4. View activity log");
            Console.WriteLine("  5. Quit");
            Console.Write("Select a choice from the menu: ");

            choice = Console.ReadLine();

            if (choice == "1")
            {
                breathing.Run();
                breathingCount++;
            }
            else if (choice == "2")
            {
                reflecting.Run();
                reflectingCount++;
            }
            else if (choice == "3")
            {
                listing.Run();
                listingCount++;
            }
            else if (choice == "4")
            {
                Console.Clear();

                Console.WriteLine("Activity Log");
                Console.WriteLine("------------------------");
                Console.WriteLine($"Breathing activities: {breathingCount}");
                Console.WriteLine($"Reflecting activities: {reflectingCount}");
                Console.WriteLine($"Listing activities: {listingCount}");

                int total = breathingCount + reflectingCount + listingCount;

                Console.WriteLine($"Total activities: {total}");

                Console.WriteLine();
                Console.WriteLine("Press Enter to return to the menu.");
                Console.ReadLine();
            }
            else if (choice == "5")
            {
                Console.WriteLine("Thank you for using the mindfulness program!");
            }
            else
            {
                Console.WriteLine("Invalid choice. Press Enter to try again.");
                Console.ReadLine();
            }
        }
    }
}