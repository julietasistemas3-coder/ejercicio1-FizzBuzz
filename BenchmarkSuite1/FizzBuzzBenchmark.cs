using System;
using BenchmarkDotNet.Attributes;
using Microsoft.VSDiagnostics;

[CPUUsageDiagnoser]
public class FizzBuzzBenchmark
{
    private int limit;
    [GlobalSetup]
    public void Setup()
    {
        // Simulate the input parsing logic from Program.cs
        string input = "123456";
        string ultimos3 = input.Length >= 3 ? input.Substring(input.Length - 3) : input.PadLeft(3, '0');
        limit = int.Parse(ultimos3);
        if (limit < 100)
            limit += 100;
    }

    [Benchmark(Baseline = true)]
    public int Original()
    {
        int count = 0;
        for (int i = 1; i <= limit; i++)
        {
            bool esMult3 = i % 3 == 0;
            bool esMult5 = i % 5 == 0;
            if (esMult3 && esMult5)
            {
                // FooBar
                count++;
            }
            else if (esMult3)
            {
                // Foo
                count++;
            }
            else if (esMult5)
            {
                // Bar
                count++;
            }
            else
            {
                count++;
            }
        }

        return count;
    }

    [Benchmark]
    public int CycleCounters()
    {
        // Avoid modulo by tracking cycles
        int count = 0;
        int c3 = 0, c5 = 0;
        for (int i = 1; i <= limit; i++)
        {
            c3++;
            c5++;
            bool is3 = false, is5 = false;
            if (c3 == 3)
            {
                is3 = true;
                c3 = 0;
            }

            if (c5 == 5)
            {
                is5 = true;
                c5 = 0;
            }

            if (is3 && is5)
                count++;
            else if (is3)
                count++;
            else if (is5)
                count++;
            else
                count++;
        }

        return count;
    }
}