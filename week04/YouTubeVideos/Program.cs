using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Video> videos = new List<Video>();
        Video video1 = new Video("Intro to C# Abstraction", "CodeCraft", 420);

        Comment comment1 = new Comment("Ana", "Super clear explanation of abstraction.");
        Comment comment2 = new Comment("Luis", "The separation of classes makes a lot of sense.");
        Comment comment3 = new Comment("Maya", "Helped me untangle my W04 project.");

        video1.AddComment(comment1);
        video1.AddComment(comment2);
        video1.AddComment(comment3);
        videos.Add(video1);

        Video video2 = new Video("Understanding C# Encapsulation", "CodeCraft", 360);

        Comment comment4 = new Comment("Carlos", "Encapsulation is much easier to understand now.");
        Comment comment5 = new Comment("Sofia", "I liked the examples with private fields.");
        Comment comment6 = new Comment("Daniel", "Great explanation of getters and setters.");

        video2.AddComment(comment4);
        video2.AddComment(comment5);
        video2.AddComment(comment6);
        videos.Add(video2);

        Video video3 = new Video("C# Inheritance Explained", "Dev Academy", 510);

        Comment comment7 = new Comment("Elena", "The inheritance examples were very helpful.");
        Comment comment8 = new Comment("Mateo", "I finally understand when to use inheritance.");
        Comment comment9 = new Comment("Jasmine", "Nice comparison between base and derived classes.");

        video3.AddComment(comment7);
        video3.AddComment(comment8);
        video3.AddComment(comment9);
        videos.Add(video3);

        Video video4 = new Video("Polymorphism in C#", "Tech Explorer", 465);

        Comment comment10 = new Comment("Nora", "The virtual methods example made it click.");
        Comment comment11 = new Comment("Pedro", "Polymorphism makes the code more flexible.");
        Comment comment12 = new Comment("Isabel", "Thanks for the clear and concise lesson.");

        video4.AddComment(comment10);
        video4.AddComment(comment11);
        video4.AddComment(comment12);
        videos.Add(video4);

        foreach (Video video in videos)
        {
            video.Display();
            Console.WriteLine();
        }
    }
}