using System;
using System.Collections.Generic;
using System.Threading;

namespace WekkerApp
{
    class Program
    {
        delegate void WekActie();

        static Timer timer;

        static int sluimerMinuten = 5;

        static List<WekActie> acties = new List<WekActie>();

        static void Main(string[] args)
        {
            bool doorgaan = true;

            while (doorgaan)
            {
                Console.Clear();
                Console.WriteLine("=== Wekker Menu ===");
                Console.WriteLine("1. Stel wektijd in (over aantal seconden)");
                Console.WriteLine("2. Stel sluimertijd in (minuten)");
                Console.WriteLine("3. Stop alarm / sluimer");
                Console.WriteLine("4. Wek-acties beheren");
                Console.WriteLine("5. Afsluiten");
                Console.Write("Keuze: ");
                string keuze = Console.ReadLine();

                switch (keuze)
                {
                    case "1":
                        StelWekTijdIn();
                        break;
                    case "2":
                        StelSluimerTijdIn();
                        break;
                    case "3":
                        StopAlarm();
                        break;
                    case "4":
                        BeheerWekActies();
                        break;
                    case "5":
                        doorgaan = false;
                        break;
                }
            }
        }

        static void StelWekTijdIn()
        {
            Console.Write("Over hoeveel seconden moet de wekker afgaan? ");
            int seconden = int.Parse(Console.ReadLine());

            timer = new Timer(WekkerGaatAf, null, TimeSpan.FromSeconds(seconden), Timeout.InfiniteTimeSpan);
            Console.WriteLine($"Wekker ingesteld over {seconden} seconden.");
            Console.ReadKey();
        }

        static void StelSluimerTijdIn()
        {
            Console.Write("Geef sluimertijd in minuten: ");
            sluimerMinuten = int.Parse(Console.ReadLine());
            Console.WriteLine($"Sluimertijd ingesteld op {sluimerMinuten} minuten.");
            Console.ReadKey();
        }

        static void StopAlarm()
        {
            Console.WriteLine("Alarm gestopt.");
            Console.WriteLine("S = sluimer, andere toets = volledig stoppen");
            var toets = Console.ReadKey().KeyChar;

            switch (toets)
            {
                case 's':
                case 'S':
                    timer = new Timer(WekkerGaatAf, null,
                        TimeSpan.FromMinutes(sluimerMinuten),
                        Timeout.InfiniteTimeSpan);
                    Console.WriteLine($"\nSluimer gestart ({sluimerMinuten} minuten).");
                    break;
                default:
                    timer.Dispose();
                    Console.WriteLine("\nAlarm volledig gestopt.");
                    break;
            }
            Console.ReadKey();
        }

        static void BeheerWekActies()
        {
            Console.WriteLine("Welke acties wil je aan/uit zetten?");
            Console.WriteLine("1. Geluid");
            Console.WriteLine("2. Boodschap");
            Console.WriteLine("3. Knipperlicht");
            Console.Write("Keuze: ");
            string keuze = Console.ReadLine();

            switch (keuze)
            {
                case "1":
                    ToggleActie(MaakGeluid);
                    break;
                case "2":
                    ToggleActie(ToonBoodschap);
                    break;
                case "3":
                    ToggleActie(KnipperLicht);
                    break;
            }
        }

        static void ToggleActie(WekActie actie)
        {
            if (acties.Contains(actie))
            {
                acties.Remove(actie);
                Console.WriteLine("Actie gedeactiveerd.");
            }
            else
            {
                acties.Add(actie);
                Console.WriteLine("Actie geactiveerd.");
            }
            Console.ReadKey();
        }

        static void WekkerGaatAf(object state)
        {
            Console.WriteLine("\n=== Wekker gaat af! ===");
            foreach (var actie in acties)
            {
                actie();
            }
        }

        static void MaakGeluid()
        {
            Console.Beep();
            Console.WriteLine("BEEP!");
        }

        static void ToonBoodschap()
        {
            Console.WriteLine("Wakker worden!");
        }

        static void KnipperLicht()
        {
            for (int i = 0; i < 5; i++)
            {
                Console.BackgroundColor =
                    Console.BackgroundColor == ConsoleColor.Black
                    ? ConsoleColor.White
                    : ConsoleColor.Black;
                Console.Clear();
                Thread.Sleep(300);
            }
            Console.ResetColor();
        }
    }
}
