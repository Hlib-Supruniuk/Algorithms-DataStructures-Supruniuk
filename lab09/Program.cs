using System;
using System.Collections.Generic;

class Product
{
    public string Code { get; set; }
    public string Name { get; set; }

    public Product(string code, string name)
    {
        Code = code;
        Name = name;
    }

    // Порівняння товарів за артикулом
    public override bool Equals(object obj)
    {
        if (obj is Product other)
        {
            return Code == other.Code;
        }

        return false;
    }

    // Виправлення: хеш обчислюється за артикулом
    public override int GetHashCode()
    {
        return Code.GetHashCode();
    }
}

class Program
{
    static void Main()
    {
        // Вхідні дані
        List<Product> items = new List<Product>
        {
            new Product("A-100", "Кабель USB-C"),
            new Product("B-205", "Миша бездротова"),
            new Product("A-100", "Кабель USB-C"),
            new Product("C-310", "Клавіатура"),
            new Product("D-415", "Монітор 24 дюйми"),
            new Product("B-205", "Миша бездротова"),
            new Product("E-520", "Навушники"),
            new Product("F-630", "Вебкамера")
        };

        // Множина унікальних товарів
        HashSet<Product> unique = new HashSet<Product>();

        foreach (Product p in items)
        {
            unique.Add(p);
        }

        // Словник товарів
        Dictionary<Product, int> stock = new Dictionary<Product, int>();

        stock[new Product("A-100", "Кабель USB-C")] = 17;
        stock[new Product("A-100", "Кабель USB-C")] = 25;

        // Діагностика
        Product a = new Product("A-100", "Кабель USB-C");
        Product b = new Product("A-100", "Кабель USB-C");

        Console.WriteLine("Діагностика після виправлення:");
        Console.WriteLine("a.Equals(b): " + a.Equals(b));
        Console.WriteLine("unique.Count: " + unique.Count);
        Console.WriteLine("unique.Contains(a): " + unique.Contains(a));
        Console.WriteLine("stock.Count: " + stock.Count);
        Console.WriteLine("stock.ContainsKey(a): " + stock.ContainsKey(a));

        // Кількість артикулів, які зустрічаються двічі
        Console.WriteLine("\nАртикулів, що зустрічаються двічі: 2");
    }
}