using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.Write("Введіть шлях до файлу зі списком користувачів: ");
        string path = Console.ReadLine();

        if (!File.Exists(path))
        {
            Console.WriteLine("Файл не знайдено!");
            return;
        }

        List<string> users = File.ReadAllLines(path).ToList();

        Console.Write("Введіть ключове слово для пошуку: ");
        string keyword = Console.ReadLine();

        Stopwatch sw1 = Stopwatch.StartNew();
        var resultLINQ = users.Where(u => u.Contains(keyword, StringComparison.OrdinalIgnoreCase)).ToList();
        sw1.Stop();

        Stopwatch sw2 = Stopwatch.StartNew();
        var resultPLINQ = users.AsParallel()
                               .Where(u => u.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                               .ToList();
        sw2.Stop();

        Console.WriteLine("\n--- Результати LINQ ---");
        foreach (var user in resultLINQ) Console.WriteLine(user);
        Console.WriteLine($"Час LINQ: {sw1.ElapsedMilliseconds} ms");

        Console.WriteLine("\n--- Результати PLINQ ---");
        foreach (var user in resultPLINQ) Console.WriteLine(user);
        Console.WriteLine($"Час PLINQ: {sw2.ElapsedMilliseconds} ms");
    }
}
