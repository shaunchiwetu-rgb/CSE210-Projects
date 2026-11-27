using System;
using System.Collections.Generic;
using System.Diagnostics;

public class ListingActivity : Activity
{
    private List<string> _prompts;
    private List<string> _responses;
    private Random _random;

    public ListingActivity()
        : base("Listing Activity",
        "This activity will help you reflect on the good things in your life by having you list as many things as you can.")
    {
        _random = new Random();
        _responses = new List<string>();

        _prompts = new List<string>
        {
            "Who are people that you appreciate?",
            "What are personal strengths of yours?",
            "Who are people that you have helped this week?",
            "When have you felt the Holy Ghost this month?",
            "Who are some of your personal heroes?"
        };
    }

    public void Run()
    {
        DisplayStartingMessage();

        int duration = GetDuration();

        Console.WriteLine("\nConsider the following prompt:");
        
        int index = _random.Next(_prompts.Count);
        Console.WriteLine($"--- {_prompts[index]} ---");

        Console.WriteLine("\nYou may begin in:");
        ShowCountDown(5);

        Console.WriteLine("\nStart listing items:");

        Stopwatch stopwatch = Stopwatch.StartNew();

        while (stopwatch.Elapsed.TotalSeconds < duration)
        {
            Console.Write("> ");
            string response = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(response))
            {
                _responses.Add(response);
            }
        }

        stopwatch.Stop();

        Console.WriteLine($"\nYou listed {_responses.Count} items.");

        DisplayEndingMessage();
    }
}