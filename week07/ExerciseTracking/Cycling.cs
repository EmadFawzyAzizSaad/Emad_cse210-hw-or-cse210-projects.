// Child class for bicycle stationary activity trak
using System;

public class Cycling : Activity
{
    private double _speed; // unique attribute for cycling only

    public Cycling(string date, int minutes, double speed) : base(date, minutes)
    {
        _speed = speed;
    }

    // Override abstract methods with cycling logic formulas
    public override double GetDistance()
    {
        // distance = (speed * minutes) / 60
        return (_speed * base.GetMinutes()) / 60;
    }

    public override double GetSpeed()
    {
        return _speed; // return speed directly because stored
    }

    public override double GetPace()
    {
        // pace = 60 / speed
        return 60 / _speed;
    }
}
