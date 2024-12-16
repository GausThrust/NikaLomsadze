

namespace Day_23;

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;

public class TimerDisplay
{
    private int seconds = 0;
    private bool running = true;

    public void StartTimer()
    {
        Console.WriteLine("Press 'R' to reset timer, 'Q' to quit.");
        Thread timerThread = new Thread(TimerFunction);
        timerThread.Start();

        while (running)
        {
            var key = Console.ReadKey(true).Key;
            if (key == ConsoleKey.R)
            {
                ResetTimer();
            }
            else if (key == ConsoleKey.Q)
            {
                running = false;
            }
        }

        timerThread.Join();
    }

    private void TimerFunction()
    {
        while (running)
        {
            Console.SetCursorPosition(0, 1);
            Console.Write($"Timer: {seconds} seconds     ");
            seconds++;
            Thread.Sleep(1000);
        }
    }

    private void ResetTimer()
    {
        seconds = 0;
    }
}
