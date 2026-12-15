using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Video video1 = new Video("Learning C#", "John Smith", 600);

        video1.AddComment(new Comment("James", "Great video!"));
        video1.AddComment(new Comment("Sarah", "Very helpful."));
        video1.AddComment(new Comment("Mike", "Thanks for explaining."));

        Video video2 = new Video("How to Invest", "David Brown", 900);

        video2.AddComment(new Comment("Alex", "Great information."));
        video2.AddComment(new Comment("Chris", "I learned a lot."));
        video2.AddComment(new Comment("Emma", "Keep making videos."));

        Video video3 = new Video("Introduction to Fitness", "Ryan Jones", 450);

        video3.AddComment(new Comment("Jake", "Good advice."));
        video3.AddComment(new Comment("Emily", "Very motivating."));
        video3.AddComment(new Comment("Sam", "Awesome video."));

        List<Video> videos = new List<Video>();

        videos.Add(video1);
        videos.Add(video2);
        videos.Add(video3);

        foreach (Video video in videos)
        {
            video.DisplayVideo();
        }
    }
}