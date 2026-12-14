 using System;

namespace GIK299_L2_Labbgrupp19;

internal class Program
{
    static void Main(string[] args)
    {
        TemperaturAnalys analys = new TemperaturAnalys();
        analys.VisaTemperaturer();
        double medel = analys.beraknaMedeltemperatur();
        Console.WriteLine ($"Medeltemperaturen i maj är {medel:F1} °C");
    }
}