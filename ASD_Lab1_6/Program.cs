using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;

class Program
{
    static void Main()
    {
        int baseN = 100;
        int[] sizes = new int[] { baseN, baseN * baseN, baseN * baseN * baseN }; // 100, 10_000, 1_000_000

        int repeatsFor100 = 50;
        int repeatsFor10000 = 10;
        int repeatsFor1000000 = 1;

        int seed = 12345;

        string outputPath = "results.csv";
        using StreamWriter writer = new StreamWriter(outputPath);
        writer.WriteLine("Size,AverageNanoseconds");

        foreach (int size in sizes)
        {
            int repeats = size == 100 ? repeatsFor100 :
                          size == 10000 ? repeatsFor10000 :
                          repeatsFor1000000;

            int[] baseData = GenerateRandomIntArray(size, seed);

            {
                int[] warmup = (int[])baseData.Clone();
                InsertionSort(warmup);
            }

            long totalNanoseconds = 0;

            for (int r = 0; r < repeats; r++)
            {
                int[] dataCopy = (int[])baseData.Clone();

                long elapsedNs = MeasureNanoseconds(() => InsertionSort(dataCopy));
                totalNanoseconds += elapsedNs;
            }

            long averageNanoseconds = totalNanoseconds / repeats;

            Console.WriteLine("Size=" + size + ", avg=" + averageNanoseconds + " ns, repeats=" + repeats);

            writer.WriteLine(size.ToString(CultureInfo.InvariantCulture) + "," +
                             averageNanoseconds.ToString(CultureInfo.InvariantCulture));
        }

        Console.WriteLine();
        Console.WriteLine("Saved: " + outputPath);
        Console.WriteLine("Open results.csv in Excel and build a chart (X=Size, Y=AverageNanoseconds).");
    }

    static int[] GenerateRandomIntArray(int size, int seed)
    {
        Random random = new Random(seed);
        int[] data = new int[size];

        for (int i = 0; i < size; i++)
        {
            data[i] = random.Next(0, 1_000_000);
        }

        return data;
    }

    static long MeasureNanoseconds(Action action)
    {
        long start = Stopwatch.GetTimestamp();
        action();
        long end = Stopwatch.GetTimestamp();

        long ticks = end - start;
        double nanoseconds = (double)ticks * 1_000_000_000.0 / Stopwatch.Frequency;
        return (long)nanoseconds;
    }

    static void InsertionSort(int[] array)
    {
        for (int i = 1; i < array.Length; i++)
        {
            int key = array[i];
            int j = i - 1;

            while (j >= 0 && array[j] > key)
            {
                array[j + 1] = array[j];
                j--;
            }

            array[j + 1] = key;
        }
    }
}