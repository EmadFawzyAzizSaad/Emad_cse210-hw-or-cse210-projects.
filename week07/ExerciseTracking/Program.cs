// Entry point for exercise tracking program without menu interface
using System;
using System.Collections.Generic; // important for using list structure

class Program
{
    static void Main(string[] args)
    {
        // create a unified list of Activity parent type for polymorphism
        List<Activity> activitiesList = new List<Activity>();

        // make one object instance of each exercise type with some data values
        Running run1 = new Running("11 ِAug 2026", 30, 4.8); // 4.8 km distance
        Cycling cycle1 = new Cycling("12 Aug 2026", 45, 20.0); // 20.0 kph speed
        Swimming swim1 = new Swimming("13 Aug 2026", 20, 40); // 40 laps in pool "End Of Cours Date XD"

        // add all derived objects into the same parent list safely
        activitiesList.Add(run1);
        activitiesList.Add(cycle1);
        activitiesList.Add(swim1);

        Console.WriteLine("++++++++++++++++++++++++++++++++++++++++++++++++++");
        Console.WriteLine("      Emad's EXERCISE TRACKING REPORT             ");
        Console.WriteLine("++++++++++++++++++++++++++++++++++++++++++++++++++");

        // iterate through list and call get summary on each exercise item
        foreach (Activity exercise in activitiesList)
        {
            // polymorphism calls the correct formulas at run time
            Console.WriteLine(exercise.GetSummary());
        }

        Console.WriteLine("--------------------------------------------------");
    }
}
