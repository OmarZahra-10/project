using System;
using System.Linq;

class Program
{
    static void Main()
    {
        // program 1
        int[] data = { 115, 182, 191, 31, 196, 1099, 5, 172, 10, 179, 83, 21, 20, 21, 186, 177, 195, 193, 188, 199, 62, 109, 105, 183, 110 };

        Array.Sort(data);
        int n = data.Length;

        // 1 Mean
        double mean = data.Average();
        Console.WriteLine("Mean = " + mean);

        // 2 Mode
        int mode = data.GroupBy(x => x)
                       .OrderByDescending(g => g.Count())
                       .First().Key;
        Console.WriteLine("Mode = " + mode);

        // 3 Median 
        double median;
        if (n % 2 == 0)
            median = (data[n / 2 - 1] + data[n / 2]) / 2.0;
        else
            median = data[n / 2];

        Console.WriteLine("Median = " + median);

        // 4 Variance
        double variance = data.Select(x => Math.Pow(x - mean, 2)).Average();
        Console.WriteLine("Variance = " + variance);

        // 5 P20
        double P20 = Percentile(data, 20);
        Console.WriteLine("P20 = " + P20);

        // 6 P50 
        double P50 = Percentile(data, 50);
        Console.WriteLine("P50 = " + P50);

        // 7 Q3
        double Q3 = Percentile(data, 75);
        Console.WriteLine("Q3 = " + Q3);

        // 8 Q2
        double Q2 = Percentile(data, 50);
        Console.WriteLine("Q2 = " + Q2);

        // 9 Third quartile 
          Console.WriteLine("Q3 again = " + Q3);

        // 10 Range
        double range = data.Max() - data.Min();
        Console.WriteLine("Range = " + range);

        // 11 IQR
        double Q1 = Percentile(data, 25);
        double IQR = Q3 - Q1;
        Console.WriteLine("IQR = " + IQR);

        // 12 Standard Deviation
        double stdDev = Math.Sqrt(variance);
        Console.WriteLine("Standard Deviation = " + stdDev);

        // 13 Sum of Deviations
        double sumDev = data.Sum(x => x - mean);
        Console.WriteLine("Sum of Deviations = " + sumDev);

        // program 2
        double lower = Q1 - 1.5 * IQR;
        double upper = Q3 + 1.5 * IQR;

        Console.WriteLine("\nOutliers:");
        foreach (var x in data)
        {
            if (x < lower || x > upper)
                Console.WriteLine(x);
        }
    }

    // Function لحساب Percentile
    static double Percentile(int[] sortedData, double percentile)
    {
        double index = (percentile / 100.0) * (sortedData.Length - 1);
        int lower = (int)Math.Floor(index);
        int upper = (int)Math.Ceiling(index);

        if 0(lower == upper)
            return sortedData[lower];

        return sortedData[lower] + (sortedData[upper] - sortedData[lower]) * (index - lower);
    }
}