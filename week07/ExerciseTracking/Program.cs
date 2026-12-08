using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Activity> activities = new List<Activity>();

        Running runningActivity = new Running("03 Nov 2026", 30, 4.8);
        Cycling cyclingActivity = new Cycling("04 Nov 2026", 45, 24.0);
        Swimming swimmingActivity = new Swimming("05 Nov 2026", 40, 20);

        activities.Add(runningActivity);
        activities.Add(cyclingActivity);
        activities.Add(swimmingActivity);

        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}