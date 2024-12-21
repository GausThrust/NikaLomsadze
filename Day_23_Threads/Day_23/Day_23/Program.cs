namespace Day_23
{
    using System;
    using System.Diagnostics;
    using System.Threading;

    class Program
    {
        static void Main()
        {
            Console.Write("Enter the start of the range: ");
            int start = int.Parse(Console.ReadLine());

            Console.Write("Enter the end of the range: ");
            int end = int.Parse(Console.ReadLine());

            Console.Write("Enter the number of threads to use: ");
            int threadCount = int.Parse(Console.ReadLine());

            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();

            PrimeFinder primeFinder = new PrimeFinder();
            List<int> primes = primeFinder.FindPrimesInRange(start, end, threadCount);

            stopwatch.Stop();
            Console.WriteLine("\nPrime numbers in the range:");
            foreach (var prime in primes)
            {
                Console.Write(prime + " ");
            }

            Console.WriteLine($"\nTime taken: {stopwatch.ElapsedMilliseconds} ms\n");

            TimerDisplay timer = new TimerDisplay();
            timer.StartTimer();
        }
    }

}
