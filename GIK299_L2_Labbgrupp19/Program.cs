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
        double median =analys.BeraknaMedian();
        Console.WriteLine($"Mediantemperaturen i maj är {median:F1} °C");
        Console.WriteLine($"Högsta temperaturen i maj är {analys.HamtaHogstaTemperatur():F1} °C");
        analys.VisaDagarMedHogstaTemperatur();
        analys.VisaDagarMedLagstaTemperatur();
        Console.WriteLine("\nTemperaturer i stigande ordning:");
        analys.SorteraTemperaturer(true);
        Console.WriteLine("\nTemperaturer i fallande ordning:");
        analys.SorteraTemperaturer(false);
        Console.Write("Ange temperaturgräns: ");
        if (double.TryParse(Console.ReadLine(), out double grans))
        {
            analys.VisaDagarOverTemperatur(grans);
        }
        else
        {
            Console.WriteLine("Ogiltig temperatur. Försök igen");
        }
        int dag;
        while (true)
        {
            Console.Write("Ange dag (1-31): ");
            if (int.TryParse(Console.ReadLine(), out dag) &&
                dag >= 1 && dag <= 31)
                {
                break;
                }

            Console.WriteLine("Ogiltigt dagnummer. Försök ige");
            }
        analys.VisaTemperaturForDag(dag);
        analys.VisaVanligasteTemperaturer();
    }
}