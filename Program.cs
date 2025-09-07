using System;


class Program
{
    static void Main()
    {
        Console.WriteLine("Тестирование логических выражений:");
        Console.WriteLine($"k=5, m=3, n=7: {Expression22(5, 3, 7)}");
        Console.WriteLine($"k=-2, m=-1, n=4: {Expression22(-2, -1, 4)}");
        Console.WriteLine($"k=0, m=-5, n=-3: {Expression22(0, -5, -3)}");
    }
    static bool Expression22(int k, int m, int n)
    {
        return k > 0 || m > 0 || n > 0;
    }
}