// Base abstract class for all generic exercise types
// it stores shared variables like date and duration in minuts
using System;

public abstract class Activity
{
    // private variables for base activity trak safely
    private string _date;
    private int _minutes; // time length of exercise

    // Constructor to init the shared values at birth
    public Activity(string date, int minutes)
    {
        _date = date;
        _minutes = minutes;
    }

    // Getter for minutes because child class need it for compute speed and pace
    public int GetMinutes()
    {
        return _minutes;
    }

    // Abstract methods: no body {} here, childern classes MUST override to do calculation
    public abstract double GetDistance();
    public abstract double GetSpeed();
    public abstract double GetPace();

    // Shared method for report summary: write once here, no need override in childs
    public string GetSummary()
    {
        // call the virtual and abstract methods using polymorphism at runtime
        return $"{_date} {GetType().Name} ({_minutes} min): Distance {GetDistance():F1} km, Speed {GetSpeed():F1} kph, Pace: {GetPace():F2} min per km";
    }
}
