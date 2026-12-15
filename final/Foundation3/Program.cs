using System;

class Program
{
    static void Main(string[] args)
    {
        Address address1 = new Address(
            "123 College Avenue", "Rexburg", "Idaho", "USA");

        Address address2 = new Address(
            "456 Main Street", "Idaho Falls", "Idaho", "USA");

        Address address3 = new Address(
            "789 Park Road", "Rexburg", "Idaho", "USA");

        Lecture lecture = new Lecture(
            "Financial Education",
            "Learn the basics of investing.",
            "January 10, 2027",
            "6:00 PM",
            address1,
            "John Smith",
            100);

        Reception reception = new Reception(
            "Wedding Reception",
            "Celebrate with family and friends.",
            "January 15, 2027",
            "7:00 PM",
            address2,
            "rsvp@example.com");

        OutdoorGathering gathering = new OutdoorGathering(
            "Community Picnic",
            "Enjoy food and activities together.",
            "July 20, 2027",
            "12:00 PM",
            address3,
            "Sunny");

        Console.WriteLine("LECTURE");
        Console.WriteLine();

        Console.WriteLine("Standard Details:");
        Console.WriteLine(lecture.GetStandardDetails());

        Console.WriteLine("\nFull Details:");
        Console.WriteLine(lecture.GetFullDetails());

        Console.WriteLine("\nShort Description:");
        Console.WriteLine(lecture.GetShortDescription());

        Console.WriteLine("\n--------------------\n");

        Console.WriteLine("RECEPTION");
        Console.WriteLine();

        Console.WriteLine("Standard Details:");
        Console.WriteLine(reception.GetStandardDetails());

        Console.WriteLine("\nFull Details:");
        Console.WriteLine(reception.GetFullDetails());

        Console.WriteLine("\nShort Description:");
        Console.WriteLine(reception.GetShortDescription());

        Console.WriteLine("\n--------------------\n");

        Console.WriteLine("OUTDOOR GATHERING");
        Console.WriteLine();

        Console.WriteLine("Standard Details:");
        Console.WriteLine(gathering.GetStandardDetails());

        Console.WriteLine("\nFull Details:");
        Console.WriteLine(gathering.GetFullDetails());

        Console.WriteLine("\nShort Description:");
        Console.WriteLine(gathering.GetShortDescription());
    }
}