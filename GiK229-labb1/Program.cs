
using System;

namespace GiK229_labb1;

class Program
{
    static void Main(string[] args)
    {
        // Skapar variabler
        double temperatur;
        double vindhastighet;
        double wct;
        string enhet;
        bool shouldRun = true;

        // Håller programmet igång
        while (shouldRun)
        {
            // Visar menyn
            Console.WriteLine();
            Console.WriteLine("1. Beräkna Wind chill-faktor");
            Console.WriteLine("2. Avsluta");
            Console.Write("Välj alternativ: ");
            string menyval = Console.ReadLine()!;

            switch (menyval)
            {
                case "1":

                    // Läser in temperaturen
                    Console.Write("Ange temperatur i Celsius: ");
                    while (!double.TryParse(Console.ReadLine(), out temperatur))
                    {
                        Console.Write("Felaktigt värde. Försök igen: ");
                    }

                    // Väljer enhet
                    Console.WriteLine("1. km/h");
                    Console.WriteLine("2. m/s");
                    Console.Write("Välj enhet: ");
                    enhet = Console.ReadLine()!;

                    while (enhet != "1" && enhet != "2")
                    {
                        Console.Write("Ogiltigt val. Försök igen: ");
                        enhet = Console.ReadLine()!;
                    }

                    // Läser in vindhastigheten
                    Console.Write("Ange vindhastighet: ");
                    while (!double.TryParse(Console.ReadLine(), out vindhastighet))
                    {
                        Console.Write("Felaktigt värde. Försök igen: ");
                    }

                    // Omvandlar m/s till km/h
                    if (enhet == "2")
                    {
                        vindhastighet = vindhastighet * 3.6;
                    }
                    
                    // Räknar ut WCT
                    wct = 13.12 + 0.6215 * temperatur
                          - 11.37 * Math.Pow(vindhastighet, 0.16)
                          + 0.3965 * temperatur
                                   * Math.Pow(vindhastighet, 0.16);

                    // Skriver ut resultatet
                    Console.WriteLine();
                    Console.WriteLine($"Wind chill-faktorn är {wct.ToString("F1")} grader.");

                    // Klassificerar WCT
                    if (wct > -25)
                    {
                        Console.WriteLine("Kallt");
                    }
                    else if (wct >= -35)
                    {
                        Console.WriteLine("Mycket kallt");
                    }
                    else if (wct >= -60)
                    {
                        Console.WriteLine("Risk för frostskada");
                    }
                    else
                    {
                        Console.WriteLine("Stor risk för frostskada");
                    }

                    break;

                case "2":
                    // Avslutar programmet
                    Console.WriteLine("Programmet avslutas.");
                    shouldRun = false;
                    break;

                default:
                    // Felaktigt menyval
                    Console.WriteLine("Ogiltigt val. Försök igen.");
                    break;
            }
        }
    }
}


            