using System;

namespace Task_2;

public class Train : Transport
{
    public int Wagons;

    public Train(string name, int maxSpeed, int capacity, int wagons)
        : base(name, maxSpeed, capacity)
    {
        Wagons = wagons;
    }

    public override void ShowInfo()
    {
        base.ShowInfo();
        Console.WriteLine($"Number of wagons: {Wagons}");
    }
}
