using System;

public class BreathingActivity : Activity
{
    public BreathingActivity() : base(
        "Breathing",
        "This activity will help you relax by walking you through breathing in and out slowly. Clear your mind and focus on your breathing.")
    {
    }

    public void Run()
    {
        DisplayStartingMessage();

        int timeRemaining = GetDuration();

        while (timeRemaining > 0)
        {
            Console.WriteLine();
            Console.WriteLine("Breathe in...");

            int breatheIn = Math.Min(4, timeRemaining);

            ShowCountDown(breatheIn);

            timeRemaining -= breatheIn;

            if (timeRemaining > 0)
            {
                Console.WriteLine("Breathe out...");

                int breatheOut = Math.Min(6, timeRemaining);

                ShowCountDown(breatheOut);

                timeRemaining -= breatheOut;
            }
        }

        DisplayEndingMessage();
    }
}