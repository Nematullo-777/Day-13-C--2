using System;

namespace Task_1;

public class Computer
{
    private int Ram {get; set;}
    private int Storage {get;set;}
    private string _keyboard {get;set;} = "";

    public Computer(int ram,int storage,string keyboard)
    {
        Ram = ram;
        Storage = storage;
        _keyboard = keyboard;
    }

    public int AddRam(int RAM)
    {
        return Ram = RAM;
    }

    public int AddStorage(int Storage1)
    {
        return Storage = Storage1;
    }
}
