using System;
using System.Collections.Generic;

public class Prompt
{
    private List<string> _prompts = new List<string>
    {
        "What was the best part of my day?",
        "What did I learn today?",
        "Who did I bless today?",
        "How did I see the Lord's hand in my life today?",
        "What can I do better tomorrow?",
        "What challenge did I overcome today?",
        "What am I most grateful for today?",
        "What did I accomplish today?",
        "How did I work toward my goals today?",
        "What is something I want to remember about today?"
    };

    private Random _random = new Random();
    private int _lastIndex = -1;

    public string GetRandomPrompt()
    {
        int index;

        do
        {
            index = _random.Next(_prompts.Count);

        } while (index == _lastIndex);

        _lastIndex = index;

        return _prompts[index];
    }
}