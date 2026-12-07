using System;
using System.Collections.Generic;
using System.IO;

public class Journal
{
    private List<Entry> _entries = new List<Entry>();

    public void AddEntry(Entry entry)
    {
        _entries.Add(entry);
    }

    public void DisplayAll()
    {
        if (_entries.Count == 0)
        {
            Console.WriteLine("Your journal is empty.");
            return;
        }

        foreach (Entry entry in _entries)
        {
            entry.Display();
        }
    }

    public void SaveToFile(string filename)
    {
        using (StreamWriter outputFile = new StreamWriter(filename))
        {
            foreach (Entry entry in _entries)
            {
                outputFile.WriteLine(
                    $"{entry._date}|{entry._promptText}|{entry._mood}|{entry._entryText}"
                );
            }
        }

        Console.WriteLine("Journal saved successfully!");
    }

    public void LoadFromFile(string filename)
    {
        if (!File.Exists(filename))
        {
            Console.WriteLine("File not found.");
            return;
        }

        string[] lines = File.ReadAllLines(filename);

        List<Entry> loadedEntries = new List<Entry>();

        foreach (string line in lines)
        {
            string[] parts = line.Split('|', 4);

            if (parts.Length != 4)
            {
                Console.WriteLine("Invalid journal file format.");
                return;
            }

            Entry entry = new Entry();

            entry._date = parts[0];
            entry._promptText = parts[1];
            entry._mood = parts[2];
            entry._entryText = parts[3];

            loadedEntries.Add(entry);
        }

        _entries = loadedEntries;

        Console.WriteLine("Journal loaded successfully!");
    }

    public void DisplayStatistics()
    {
        int totalEntries = _entries.Count;
        int totalWords = 0;

        foreach (Entry entry in _entries)
        {
            string[] words = entry._entryText.Split(
                new char[] { ' ', '\t' },
                StringSplitOptions.RemoveEmptyEntries
            );

            totalWords += words.Length;
        }

        Console.WriteLine();
        Console.WriteLine("Journal Statistics");
        Console.WriteLine("------------------");
        Console.WriteLine($"Total entries: {totalEntries}");
        Console.WriteLine($"Total words: {totalWords}");

        if (totalEntries > 0)
        {
            double averageWords = (double)totalWords / totalEntries;

            Console.WriteLine($"Average words per entry: {averageWords:F2}");
        }

        Console.WriteLine();
    }
}