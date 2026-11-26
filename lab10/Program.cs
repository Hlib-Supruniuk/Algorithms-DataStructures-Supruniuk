using System;
using System.Collections.Generic;

class Request
{
    public string Name { get; set; }
    public int Priority { get; set; }
    public int Seq { get; set; }

    public Request(string name, int priority, int seq)
    {
        Name = name;
        Priority = priority;
        Seq = seq;
    }
}

class Program
{
    // Задача 1. Обробка за пріоритетом
    static void ProcessAll(List<Request> incoming)
    {
        PriorityQueue<Request, int> queue =
            new PriorityQueue<Request, int>();

        foreach (Request request in incoming)
        {
            queue.Enqueue(request, request.Priority);
        }

        Console.WriteLine("Задача 1:");

        int number = 1;

        while (queue.Count > 0)
        {
            Request request = queue.Dequeue();

            Console.WriteLine(
                $"{number}. {request.Name} | Пріоритет: {request.Priority} | Seq: {request.Seq}");

            number++;
        }
    }

    // Задача 2. Передбачуваний порядок
    static void ProcessStable(List<Request> incoming)
    {
        PriorityQueue<Request, (int, int)> queue =
            new PriorityQueue<Request, (int, int)>();

        foreach (Request request in incoming)
        {
            queue.Enqueue(
                request,
                (request.Priority, request.Seq));
        }

        Console.WriteLine("\nЗадача 2:");

        int number = 1;

        while (queue.Count > 0)
        {
            Request request = queue.Dequeue();

            Console.WriteLine(
                $"{number}. {request.Name} | Пріоритет: {request.Priority} | Seq: {request.Seq}");

            number++;
        }
    }

    // Задача 3. Заявка, що надійшла під час обробки
    static void ProcessWithLate(
        List<Request> incoming, Request late)
    {
        PriorityQueue<Request, (int, int)> queue =
            new PriorityQueue<Request, (int, int)>();

        foreach (Request request in incoming)
        {
            queue.Enqueue(
                request,
                (request.Priority, request.Seq));
        }

        Console.WriteLine("\nЗадача 3:");

        int number = 1;

        // Обробляємо перші дві заявки
        for (int i = 0; i < 2; i++)
        {
            Request request = queue.Dequeue();

            Console.WriteLine(
                $"{number}. {request.Name} | Пріоритет: {request.Priority} | Seq: {request.Seq}");

            number++;
        }

        // Додаємо нову заявку
        queue.Enqueue(late, (late.Priority, late.Seq));

        // Продовжуємо обробку
        while (queue.Count > 0)
        {
            Request request = queue.Dequeue();

            Console.WriteLine(
                $"{number}. {request.Name} | Пріоритет: {request.Priority} | Seq: {request.Seq}");

            number++;
        }
    }

    static void Main()
    {
        // Вхідні дані
        List<Request> incoming = new List<Request>
        {
            new Request("Оновити підпис у листі", 3, 1),
            new Request("Сервер не відповідає", 1, 2),
            new Request("Не друкує принтер", 2, 3),
            new Request("Не працює термінал оплати", 1, 4),
            new Request("Змінити шпалери", 3, 5)
        };

        // Нова заявка для задачі 3
        Request late = new Request(
            "Відвалився інтернет у відділі", 1, 6);

        ProcessAll(incoming);

        ProcessStable(incoming);

        ProcessWithLate(incoming, late);
    }
}