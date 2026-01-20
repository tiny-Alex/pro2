using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Введите число элементов в массиве: ");
        int n = int.Parse(Console.ReadLine());

        int[] a = new int[n];
        for (int i = 0; i < n; i++)
        {
            Console.Write($"Введите {i + 1}-й элемент массива: ");
            a[i] = int.Parse(Console.ReadLine());
        }

        int max = a[0];
        for (int i = 1; i < n; i++)
        {
            if (a[i] > max)
                max = a[i];
        }

        int count = 0;
        for (int i = 0; i < n; i++)
        {
            if (a[i] == max)
                count++;
        }

        Console.WriteLine(count);
        Console.ReadKey();
    }
}