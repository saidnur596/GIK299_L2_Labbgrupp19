using System;

namespace GIK299_L2_Labbgrupp19;

///<summary>
/// Ansvarar för att lagra temperaturdata för alla 31 dagar i maj i en array
/// och utföra anayserna utan användning av LINQ
/// </summary>
public class TemperaturAnalys
{
    public const int AntalDagarIMaj = 31;
    
    // Fast array på 31 platser: index motsvarar 1 maj och index 30 motsvarar 31 maj.
    private readonly double[] temperaturer = new double[AntalDagarIMaj];
    private readonly Random slump = new Random();
    
    public TemperaturAnalys()
    {
        GenereraSlumpadeTemperaturer();}
        public void VisaTemperaturer()
        {
            for (int i = 0; i < temperaturer.Length; i++)
            {
                Console.WriteLine($"Dag {i + 1}: {temperaturer[i]} °C");
                }
            }
             public double beraknaMedeltemperatur()
             
             {
                 double summa = 0;

                 for (int i = 0; i < temperaturer.Length; i++)
                 {
                     summa += temperaturer[i];
                 }

                 return summa / temperaturer.Length;
             }

              public double HamtaHogstaTemperatur()
             {
                 double hogsta = temperaturer[0];
                 for (int i =1; i <temperaturer.Length; i++)
                 {
                     if (temperaturer[i] > hogsta)
                     {
                         hogsta = temperaturer[i];
                         }
                     }
                 return hogsta;
             }

             public double HamtaLagstaTemperatur()
             {
                 double lagsta = temperaturer[0];
                 for (int i = 1; i < temperaturer.Length; i++)
                     {
                         if (temperaturer[i] < lagsta)
                         {
                             lagsta = temperaturer[i];
                     }
                         
                     }
                 return lagsta;
             }

             public void VisaDagarMedLagstaTemperatur()
             {
                 double lagsta= HamtaLagstaTemperatur();
                 for (int i = 0; i < temperaturer.Length; i++)
                 {
                     if (temperaturer[i] == lagsta)
                     {
                         Console.WriteLine($"Dag {i + 1} hade lägsta temperaturen: {lagsta:F1} °C");
                         }
                     }
             }
             public double BeraknaMedian()
             {
                 double[] sorteradeTemperaturer = new double[temperaturer.Length];
                 Array.Copy(temperaturer, sorteradeTemperaturer, temperaturer.Length);
                 Array.Sort(sorteradeTemperaturer);
                 int mitten = sorteradeTemperaturer.Length / 2;
                 return sorteradeTemperaturer[mitten];
             }

             public void SorteraTemperaturer(bool stigande)
             {
                 double[] sorteradeTemperaturer = new double[temperaturer.Length];
                 Array.Copy(temperaturer, sorteradeTemperaturer, temperaturer.Length);
                 if (stigande)
                 {
                     Array.Sort(sorteradeTemperaturer);
                 }
                 else
                 {
                     
                 
                 Array.Sort(sorteradeTemperaturer);
                 Array.Reverse(sorteradeTemperaturer);
                 }

                 for (int i = 0; i < sorteradeTemperaturer.Length; i++)
                 {
                     Console.WriteLine($"{sorteradeTemperaturer[i]:F1} °C");
                 }  
                 
             }

             public void VisaDagarOverTemperatur(double grans)
             {
                 for (int i = 0; i < temperaturer.Length; i++)
                 {
                     if (temperaturer[i] > grans)
                     {
                         Console.WriteLine($"Dag {i + 1}: {temperaturer[i]:F1} °C");
                         
                         }
                         }
             }

             public void VisaTemperaturForDag(int dag)
             {
                 if (dag < 1 || dag > AntalDagarIMaj)
                 {
                     Console.WriteLine("Ogiltigt dagnummer. Ange ett nummer mellan 1 och 31.");
                     return;
                 }

                 int index = dag - 1;
                 Console.WriteLine($"Dag {dag}: {temperaturer[index]:F1} °C");
                 if (dag > 1)
                 {
                     Console.WriteLine($"Föregående dag ({dag - 1}): {temperaturer[index - 1]:F1} °C");
                 }
                 else
                 {
                     Console.WriteLine("Det finns ingen föregående dag.");
                 }

                 if (dag < AntalDagarIMaj)
                 {
                     Console.WriteLine($"Nästa dag ({dag + 1}) : {temperaturer[index + 1]:F1} °C");
                 }
                 else
                 {
                     Console.WriteLine("Det finns ingen nästa dag.");
                 }
             }
             public void VisaDagarMedHogstaTemperatur()
              {
                  double hogsta = HamtaHogstaTemperatur();
                  for (int i = 0; i < temperaturer.Length; i++)
                  {
                      if (temperaturer[i] == hogsta)
                      {
                          Console.WriteLine($"Dag {i + 1} hade högsta temperaturen: {hogsta:F1} °C");
                          }
                      }
                  }
              
             // Designval: Vi slumpar realistiska majtemperaturer (5,0-22,0 °C med en decimal
    // så att man slipper mata in 31 värden för hand vid varje test.
    public void GenereraSlumpadeTemperaturer()
    {
        const double minTemp = 5.0;
        const double MaxTemp = 22.0;
        for (int i = 0; i < temperaturer.Length; i++)
        { double temp = minTemp + slump.NextDouble() * (MaxTemp - minTemp);
            temperaturer[i] = Math.Round(temp, 1, MidpointRounding.AwayFromZero);
        }
    }
    public void VisaVanligasteTemperaturer()
    {
        int[] antalForekomster = new int [23];
        
        for (int i = 0; i < temperaturer.Length; i ++)
        {
            int grad = (int) Math.Round(temperaturer[i], MidpointRounding.AwayFromZero);
            antalForekomster[grad]++;
            }

        int flestForekomster = 0;
        for (int j = 0; j < antalForekomster.Length; j++)
        {
            if (antalForekomster[j] > flestForekomster)
            {
                flestForekomster = antalForekomster[j];
            }
        }

        if (flestForekomster == 1)
            {
                Console.WriteLine("Ingen temperatur förekommer mer än en gång.");
            }
            else
            {
                Console.WriteLine("Vanligaste temperaturen:");
                
                for (int k = 0; k <antalForekomster.Length; k++)
                {
                    if (antalForekomster[k] == flestForekomster)
                    {
                        Console.WriteLine($"{k} °C förekommer {flestForekomster} gånger.");
                    }
                    }
                
            }
        }
    }
