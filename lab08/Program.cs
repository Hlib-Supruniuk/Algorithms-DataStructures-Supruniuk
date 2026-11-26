using System;
using System.Collections.Generic;

class Client
{
    public int Id { get; set; }
    public string Name { get; set; }

    public Client(int id, string name)
    {
        Id = id;
        Name = name;
    }
}

class Order
{
    public int Number { get; set; }
    public int ClientId { get; set; }
    public int Sum { get; set; }

    public Order(int number, int clientId, int sum)
    {
        Number = number;
        ClientId = clientId;
        Sum = sum;
    }
}

class Program
{
    static void Main()
    {
        // Вхідні дані
        List<Client> clients = new List<Client>
        {
            new Client(101, "Коваленко"),
            new Client(102, "Мельник"),
            new Client(103, "Шевчук"),
            new Client(104, "Бондар"),
            new Client(105, "Ткачук"),
            new Client(106, "Гриценко")
        };

        List<Order> orders = new List<Order>
        {
            new Order(1, 103, 450),
            new Order(2, 101, 120),
            new Order(3, 105, 980),
            new Order(4, 103, 300),
            new Order(5, 102, 75),
            new Order(6, 106, 1500),
            new Order(7, 101, 220),
            new Order(8, 103, 60)
        };

        List<int> blocked = new List<int> { 102, 104 };

        // Фрагмент 1. Ім'я клієнта для кожного замовлення

        // Старий варіант:
        /*
        foreach (Order order in orders)
        {
            foreach (Client client in clients)
            {
                if (client.Id == order.ClientId)
                {
                    Console.WriteLine(
                        $"Замовлення {order.Number} — {client.Name}");
                }
            }
        }
        */

        // Новий варіант із Dictionary
        Dictionary<int, Client> clientsById =
            new Dictionary<int, Client>();

        foreach (Client client in clients)
        {
            clientsById[client.Id] = client;
        }

        Console.WriteLine("Фрагмент 1:");

        foreach (Order order in orders)
        {
            Client client = clientsById[order.ClientId];

            Console.WriteLine(
                $"Замовлення {order.Number} — {client.Name}");
        }

        // Фрагмент 2. Сума замовлень, крім заблокованих клієнтів

        // Старий варіант:
        /*
        int total = 0;

        foreach (Order order in orders)
        {
            if (!blocked.Contains(order.ClientId))
            {
                total += order.Sum;
            }
        }
        */

        // Новий варіант із HashSet
        HashSet<int> blockedSet = new HashSet<int>(blocked);

        int total = 0;

        foreach (Order order in orders)
        {
            if (!blockedSet.Contains(order.ClientId))
            {
                total += order.Sum;
            }
        }

        Console.WriteLine(
            "\nСума прийнятих замовлень: " + total);

        // Фрагмент 3. Кількість замовлень у кожного клієнта

        // Старий варіант:
        /*
        List<int> counted = new List<int>();

        foreach (Order order in orders)
        {
            if (counted.Contains(order.ClientId))
                continue;

            int count = 0;

            foreach (Order other in orders)
            {
                if (other.ClientId == order.ClientId)
                {
                    count++;
                }
            }

            counted.Add(order.ClientId);
            Console.WriteLine(order.ClientId + ": " + count);
        }
        */

        // Новий варіант із Dictionary
        Dictionary<int, int> orderCounts =
            new Dictionary<int, int>();

        foreach (Order order in orders)
        {
            if (orderCounts.ContainsKey(order.ClientId))
            {
                orderCounts[order.ClientId]++;
            }
            else
            {
                orderCounts[order.ClientId] = 1;
            }
        }

        Console.WriteLine("\nФрагмент 3:");

        HashSet<int> printed = new HashSet<int>();

        foreach (Order order in orders)
        {
            if (printed.Add(order.ClientId))
            {
                Console.WriteLine(
                    order.ClientId + ": " +
                    orderCounts[order.ClientId]);
            }
        }

        // Фрагмент 4. Найбільше замовлення

        Order best = orders[0];

        foreach (Order order in orders)
        {
            if (order.Sum > best.Sum)
            {
                best = order;
            }
        }

        Console.WriteLine(
            "\nНайбільше замовлення: " + best.Sum);
    }
}