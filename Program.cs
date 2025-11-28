using System;

namespace CurrencyConverterApp
{
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Converter converter = new Converter(usdRate: 41.20m, eurRate: 43.80m);

            while (true)
            {
                Console.WriteLine("\nОберіть операцію:");
                Console.WriteLine("1 - З гривні у долари");
                Console.WriteLine("2 - З доларів у гривні");
                Console.WriteLine("3 - З гривні у євро");
                Console.WriteLine("4 - З євро у гривні");
                Console.WriteLine("0 - Вихід");
                Console.Write("Ваш вибір: ");
                string? choice = Console.ReadLine();

                if (choice == "0")
                    break;

                Console.Write("Введіть суму: ");
                if (!decimal.TryParse(Console.ReadLine(), out decimal amount))
                {
                    Console.WriteLine("Помилка вводу суми!");
                    continue;
                }

                decimal result = 0;

                switch (choice)
                {
                    case "1":
                        result = converter.ConvertFromUahToUsd(amount);
                        Console.WriteLine($"{amount} грн = {result:F2} USD");
                        break;

                    case "2":
                        result = converter.ConvertFromUsdToUah(amount);
                        Console.WriteLine($"{amount} USD = {result:F2} грн");
                        break;

                    case "3":
                        result = converter.ConvertFromUahToEur(amount);
                        Console.WriteLine($"{amount} грн = {result:F2} EUR");
                        break;

                    case "4":
                        result = converter.ConvertFromEurToUah(amount);
                        Console.WriteLine($"{amount} EUR = {result:F2} грн");
                        break;

                    default:
                        Console.WriteLine("Невірний вибір!");
                        break;
                }
            }

            Console.WriteLine("Дякуємо за використання конвертера!");
        }
    }
}
