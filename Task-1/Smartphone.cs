using System;

namespace Task_1;

public class Smartphone : Computer
{
    private int NumberOfSelfies;

    public Smartphone(int ram, int storage, string keyboard, int selfies)
        : base(ram, storage, keyboard)
    {
        NumberOfSelfies = selfies;
    }

    public void TakeSelfie()
    {
        NumberOfSelfies++;
        Console.WriteLine("Selfie taken. Total selfies: " + NumberOfSelfies);
    }
}
