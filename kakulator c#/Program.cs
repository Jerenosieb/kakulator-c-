using System;

namespace Kalkulator
{
    class Program
    {
        static void Main(string[] args)
        {
            int wybor;
            double a = 0, b = 0;

            do
            {
                PokazMenu();

                if (!int.TryParse(Console.ReadLine(), out wybor))
                {
                    Console.WriteLine("Niepoprawny wybor!");
                    continue;
                }

                if (wybor >= 1 && wybor <= 4)
                {
                    Console.Write("Podaj pierwsza liczbe: ");
                    while (!double.TryParse(Console.ReadLine(), out a))
                    {
                        Console.Write("Podaj poprawna liczbe: ");
                    }

                    Console.Write("Podaj druga liczbe: ");
                    while (!double.TryParse(Console.ReadLine(), out b))
                    {
                        Console.Write("Podaj poprawna liczbe: ");
                    }
                }

                switch (wybor)
                {
                    case 1:
                        Console.WriteLine($"Wynik: {Dodawanie(a, b)}");
                        break;
                    case 2:
                        Console.WriteLine($"Wynik: {Odejmowanie(a, b)}");
                        break;
                    case 3:
                        Console.WriteLine($"Wynik: {Mnozenie(a, b)}");
                        break;
                    case 4:
                        Console.WriteLine($"Wynik: {Dzielenie(a, b)}");
                        break;
                    case 0:
                        Console.WriteLine("Koniec programu.");
                        break;
                    default:
                        Console.WriteLine("Niepoprawny wybor!");
                        break;
                }

                Console.WriteLine(); 

            } while (wybor != 0);
        }

        static void PokazMenu()
        {
            Console.WriteLine("\n KALKULATOR ");
            Console.WriteLine("1. Dodawanie");
            Console.WriteLine("2. Odejmowanie");
            Console.WriteLine("3. Mnozenie");
            Console.WriteLine("4. Dzielenie");
            Console.WriteLine("0. Wyjscie");
            Console.Write("Wybierz opcje: ");
        }

        static double Dodawanie(double a, double b)
        {
            return a + b;
        }

        static double Odejmowanie(double a, double b)
        {
            return a - b;
        }

        static double Mnozenie(double a, double b)
        {
            return a * b;
        }

        static double Dzielenie(double a, double b)
        {
            if (b == 0)
            {
                Console.WriteLine("Blad! Dzielenie przez zero.");
                return 0;
            }
            return a / b;
        }
    }
}