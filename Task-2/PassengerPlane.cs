using System;

namespace Task_2;

public class PassengerPlane : Airplane
{
    public int CrewCount;

    public PassengerPlane(string name, int maxSpeed, int capacity, int flightRange, int crew)
        : base(name, maxSpeed, capacity, flightRange)
    {
        CrewCount = crew;
    }

    public override void ShowInfo()
    {
        base.ShowInfo();
        Console.WriteLine($"Crew count: {CrewCount}");
    }
}
