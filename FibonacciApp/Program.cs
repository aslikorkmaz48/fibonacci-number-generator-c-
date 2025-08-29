using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Fibonacci Dizisi Oluşturucu ===\n");

        Console.Write("Kaç adet Fibonacci sayısı görmek istiyorsunuz? ");

        if (int.TryParse(Console.ReadLine(), out int count) && count > 0)
        {
            Console.WriteLine($"\nİlk {count} Fibonacci sayısı:\n");

            // Method 1: Iterative (Önerilen - hızlı ve bellek verimli)
            Console.WriteLine("--- Iterative Yöntem ---");
            PrintFibonacciIterative(count);

            // Method 2: Recursive (Eğitim amaçlı - büyük sayılar için yavaş)
            if (count <= 35) // Recursive için sınırlama
            {
                Console.WriteLine("\n--- Recursive Yöntem ---");
                PrintFibonacciRecursive(count);
            }

            // Method 3: Array kullanarak
            Console.WriteLine("\n--- Array Yöntemi ---");
            PrintFibonacciArray(count);
        }
        else
        {
            Console.WriteLine("Lütfen geçerli bir pozitif sayı girin!");
        }

        Console.WriteLine("\nÇıkmak için herhangi bir tuşa basın...");
        Console.ReadKey();
    }

    // Iterative yöntem - En verimli
    static void PrintFibonacciIterative(int n)
    {
        if (n >= 1)
        {
            Console.Write("0 ");
        }
        if (n >= 2)
        {
            Console.Write("1 ");
        }

        long prev1 = 0, prev2 = 1;

        for (int i = 3; i <= n; i++)
        {
            long current = prev1 + prev2;
            Console.Write($"{current} ");
            prev1 = prev2;
            prev2 = current;
        }
        Console.WriteLine();
    }

    // Recursive yöntem - Eğitim amaçlı
    static void PrintFibonacciRecursive(int n)
    {
        for (int i = 0; i < n; i++)
        {
            Console.Write($"{FibonacciRecursive(i)} ");
        }
        Console.WriteLine();
    }

    static long FibonacciRecursive(int n)
    {
        if (n <= 1)
            return n;
        return FibonacciRecursive(n - 1) + FibonacciRecursive(n - 2);
    }

    // Array yöntemi
    static void PrintFibonacciArray(int n)
    {
        if (n <= 0) return;

        long[] fibonacci = new long[n];

        if (n >= 1) fibonacci[0] = 0;
        if (n >= 2) fibonacci[1] = 1;

        for (int i = 2; i < n; i++)
        {
            fibonacci[i] = fibonacci[i - 1] + fibonacci[i - 2];
        }

        for (int i = 0; i < n; i++)
        {
            Console.Write($"{fibonacci[i]} ");
        }
        Console.WriteLine();
    }
}

// Bonus: Fibonacci hesaplayıcı sınıfı
public static class FibonacciCalculator
{
    // Belirli bir indeksteki Fibonacci sayısını bulur
    public static long GetFibonacci(int index)
    {
        if (index <= 1) return index;

        long a = 0, b = 1;
        for (int i = 2; i <= index; i++)
        {
            long temp = a + b;
            a = b;
            b = temp;
        }
        return b;
    }

    // Fibonacci dizisini liste olarak döndürür
    public static System.Collections.Generic.List<long> GetFibonacciSequence(int count)
    {
        var sequence = new System.Collections.Generic.List<long>();

        if (count >= 1) sequence.Add(0);
        if (count >= 2) sequence.Add(1);

        for (int i = 2; i < count; i++)
        {
            sequence.Add(sequence[i - 1] + sequence[i - 2]);
        }

        return sequence;
    }
}