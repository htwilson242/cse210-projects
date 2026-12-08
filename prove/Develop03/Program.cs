
// Exceeding Requirements:
// I created a library of four Book of Mormon scriptures that the
// program randomly selects from each time it starts. I also improved
// the random word selection so that only visible words are selected
// to be hidden. Additionally, I added a progress percentage to help
// the user track their memorization progress and a congratulatory
// message when the entire scripture has been hidden.

using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Scripture> scriptures = new List<Scripture>();

        scriptures.Add(new Scripture(
            new Reference("1 Nephi", 3, 7),
            "And it came to pass that I, Nephi, said unto my father: I will go and do the things which the Lord hath commanded, for I know that the Lord giveth no commandments unto the children of men, save he shall prepare a way for them that they may accomplish the thing which he commandeth them."
        ));

        scriptures.Add(new Scripture(
            new Reference("2 Nephi", 2, 25),
            "Adam fell that men might be; and men are, that they might have joy."
        ));

        scriptures.Add(new Scripture(
            new Reference("Alma", 37, 6, 7),
            "Now ye may suppose that this is foolishness in me; but behold I say unto you, that by small and simple things are great things brought to pass; and small means in many instances doth confound the wise. And the Lord God doth work by means to bring about his great and eternal purposes; and by very small means the Lord doth confound the wise and bringeth about the salvation of many souls."
        ));

        scriptures.Add(new Scripture(
            new Reference("Ether", 12, 27),
            "And if men come unto me I will show unto them their weakness. I give unto men weakness that they may be humble; and my grace is sufficient for all men that humble themselves before me; for if they humble themselves before me, and have faith in me, then will I make weak things become strong unto them."
        ));

        Random random = new Random();

        int index = random.Next(scriptures.Count);

        Scripture scripture = scriptures[index];

        while (true)
        {
            Console.Clear();

            Console.WriteLine(scripture.GetDisplayText());
            Console.WriteLine();

            Console.WriteLine($"Progress: {scripture.GetProgress():F0}%");
            Console.WriteLine();

            if (scripture.IsCompletelyHidden())
            {
                Console.WriteLine("Congratulations! You have completed the scripture memorization exercise!");
                break;
            }

            Console.WriteLine("Press enter to continue or type 'quit' to finish:");

            string input = Console.ReadLine();

            if (input == null || input.ToLower() == "quit")
            {
                break;
            }

            if (input == "")
            {
                scripture.HideRandomWords(3);
            }
        }
    }
}
