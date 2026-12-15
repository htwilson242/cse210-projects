
// Exceeding Requirements:
// I added a leveling system that increases the user's level
// every 1000 points. I also added achievement ranks based
// on the user's level and a congratulatory message whenever
// the user levels up. The program also prevents users from
// earning additional points on already completed goals.

using System;

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}
