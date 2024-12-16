namespace Day_23;

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;

public class PrimeFinder
{
    private List<int> primeNumbers = new List<int>(); // შედეგების სია
    private object lockObj = new object(); // lock ობიექტი სინქრონიზაციისთვის

    public List<int> FindPrimesInRange(int start, int end, int threadCount)
    {
        int rangePerThread = (end - start + 1) / threadCount;
        Thread[] threads = new Thread[threadCount];

        for (int i = 0; i < threadCount; i++)
        {
            int threadStart = start + i * rangePerThread;
            int threadEnd = (i == threadCount - 1) ? end : threadStart + rangePerThread - 1;

            threads[i] = new Thread(() => FindPrimes(threadStart, threadEnd));
            threads[i].Start();
        }

        foreach (Thread thread in threads)
        {
            thread.Join();
        }

        primeNumbers.Sort();
        return primeNumbers;
    }

    private void FindPrimes(int start, int end)
    {
        for (int i = start; i <= end; i++)
        {
            if (IsPrime(i))
            {
                lock (lockObj)
                {
                    primeNumbers.Add(i);
                }
            }
        }
    }

    private bool IsPrime(int number)
    {
        if (number < 2) return false;
        for (int i = 2; i <= Math.Sqrt(number); i++)
        {
            if (number % i == 0) return false;
        }
        return true;
    }
}
