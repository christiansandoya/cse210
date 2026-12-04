using System;

public class BreathingActivity : Activity
{
    private const int BreathInSeconds = 4;
    private const int BreathOutSeconds = 6;

    public BreathingActivity()
        : base(
            "Breathing Activity",
            "This activity will help you relax by walking your through breathing in and out slowly. Clear your mind and focus on your breathing."
        )
    {
    }

    public void Run()
    {
        DisplayStartingMessage();

        int totalSeconds = GetDuration();
        DateTime startTime = DateTime.Now;
        DateTime endTime = startTime.AddSeconds(totalSeconds);

        bool isFirstCycle = true;

        while (DateTime.Now < endTime)
        {
            int remainingSeconds = (int)(endTime - DateTime.Now).TotalSeconds;
            if (remainingSeconds <= 0)
            {
                break;
            }

            if (!isFirstCycle)
            {
                Console.WriteLine();
            }
            isFirstCycle = false;

            int inDuration = Math.Min(BreathInSeconds, remainingSeconds);
            Console.Write("Breathe in...");
            ShowCountDown(inDuration);
            Console.WriteLine();

            remainingSeconds = (int)(endTime - DateTime.Now).TotalSeconds;
            if (remainingSeconds <= 0)
            {
                break;
            }

            int outDuration = Math.Min(BreathOutSeconds, remainingSeconds);
            Console.Write("Breathe out...");
            ShowCountDown(outDuration);
            Console.WriteLine();
        }

        DisplayEndingMessage();
    }
}