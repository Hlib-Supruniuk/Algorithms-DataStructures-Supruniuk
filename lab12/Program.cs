using System;

class Node
{
    public int Value { get; set; }
    public Node? Left { get; set; }
    public Node? Right { get; set; }

    public Node(int value)
    {
        Value = value;
        Left = null;
        Right = null;
    }
}

class Program
{
    static int compareCount = 0;

    // Функція 1. Вставка числа в дерево
    static Node Insert(Node? node, int key)
    {
        if (node == null)
        {
            return new Node(key);
        }

        if (key < node.Value)
        {
            node.Left = Insert(node.Left, key);
        }
        else if (key > node.Value)
        {
            node.Right = Insert(node.Right, key);
        }

        return node;
    }

    // Функція 2. Пошук числа
    static bool Search(Node? node, int key)
    {
        if (node == null)
        {
            return false;
        }

        compareCount++;

        if (key == node.Value)
        {
            return true;
        }

        if (key < node.Value)
        {
            return Search(node.Left, key);
        }

        return Search(node.Right, key);
    }

    // Функція 3. Симетричний обхід
    static void Inorder(Node? node)
    {
        if (node == null)
        {
            return;
        }

        Inorder(node.Left);

        Console.Write(node.Value + " ");

        Inorder(node.Right);
    }

    // Підрахунок кількості вузлів
    static int CountNodes(Node? node)
    {
        if (node == null)
        {
            return 0;
        }

        return 1 + CountNodes(node.Left) + CountNodes(node.Right);
    }

    // Визначення глибини дерева
    static int GetDepth(Node? node)
    {
        if (node == null)
        {
            return 0;
        }

        int leftDepth = GetDepth(node.Left);
        int rightDepth = GetDepth(node.Right);

        return 1 + Math.Max(leftDepth, rightDepth);
    }

    static void Main()
    {
        // Вхідні дані — порядок не змінювати
        int[] values = { 42, 18, 65, 9, 27, 55, 90, 33 };

        Node? root = null;

        // Побудова дерева
        foreach (int value in values)
        {
            root = Insert(root, value);
        }

        // Кількість вузлів
        Console.WriteLine("Кількість вузлів: " +
            CountNodes(root));

        // Симетричний обхід
        Console.WriteLine("\nСиметричний обхід:");

        Inorder(root);

        Console.WriteLine();

        // Пошук числа 55
        compareCount = 0;

        bool result55 = Search(root, 55);

        Console.WriteLine("\nПошук числа 55: " + result55);
        Console.WriteLine("Кількість порівнянь: " +
            compareCount);

        // Пошук числа 30
        compareCount = 0;

        bool result30 = Search(root, 30);

        Console.WriteLine("\nПошук числа 30: " + result30);
        Console.WriteLine("Кількість порівнянь: " +
            compareCount);

        // Глибина дерева
        Console.WriteLine("\nГлибина дерева: " +
            GetDepth(root));

        // Повторна вставка числа 27
        root = Insert(root, 27);

        Console.WriteLine("\nКількість вузлів після повторної вставки 27: " +
            CountNodes(root));
    }
}