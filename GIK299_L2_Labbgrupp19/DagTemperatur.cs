dagtemperatur: using System;
using System.Globalization;

namespace GIK299_L2_Labbgrupp19;

/// <summary>
/// Representerar en dag i maj (1-31) och dess temperatur.
/// <summary>
public class DagTemperatur
{
    public int Dag { get;}
    public double Temperatur { get;}
        
    public DagTemperatur (int dag, double temperatur)
    {       
        if(dag < 1 || dag > 31)
        {
            throw new ArgumentOutOfRangeException(nameof(dag), "Dagen måste vara mellan 1 och 31");
        }

        Dag = dag;
        Temperatur = temperatur;
    }
    public override string ToString()
    {
        return $"{Dag,2} maj: {Temperatur.ToString("F1",
            CultureInfo.GetCultureInfo("sv-SE")),5}°C";
    }
}