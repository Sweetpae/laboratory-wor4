using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите количество элементов: ");
        int n = int.Parse(Console.ReadLine()!);

        Console.WriteLine("Введите элементы:");
        double[] arr = new double[n];

        for (int i = 0; i < n; i++)
            arr[i] = double.Parse(Console.ReadLine()!);

        double result = Analyzer.MaxAbs(arr);
        Console.WriteLine($"Максимум из модулей элементов: {result}");
    }
}
