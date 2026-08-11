// Child class for swimming in lap pool activity trak
using System;

public class Swimming : Activity
{
    private int _laps; // unique attribute for swimming laps only

    public Swimming(string date, int minutes, int laps) : base(date, minutes)
    {
        _laps = laps;
    }

    // Override abstract methods with swimming math hints formulas
    public override double GetDistance()
    {
        // distance km = laps * 50 / 1000
        return (_laps * 50.0) / 1000.0;
    }

    public override double GetSpeed()
    {
        // speed = (distance / minutes) * 60
        return (GetDistance() / base.GetMinutes()) * 60;
    }

    public override double GetPace()
    {
        // pace = minutes / distance
        return base.GetMinutes() / GetDistance();
    }
}
