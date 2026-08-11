// Child class for running activity trak
using System;

public class Running : Activity // heritance from parent Activity
{
    private double _distance; // unique attribute for running only

    // Constructor pass date and minutes to father base constructor
    public Running(string date, int minutes, double distance) : base(date, minutes)
    {
        _distance = distance;
    }

    // Override the abstract methods with running logic formulas
    public override double GetDistance()
    {
        return _distance; // return distance directly because stored
    }

    public override double GetSpeed()
    {
        // speed kph = (distance / minutes) * 60
        return (_distance / base.GetMinutes()) * 60;
    }

    public override double GetPace()
    {
        // pace = minutes / distance
        return base.GetMinutes() / _distance;
    }
}
