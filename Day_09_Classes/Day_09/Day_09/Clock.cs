using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//Practice 3
namespace Day_09
{
    public class Clock
    {
        private int hours;
        private int minutes;
        private int seconds;

        public int Hours
        {
            get => hours;
            set
            {
                if (value >= 0 && value <= 23)
                    hours = value;
                else
                    hours = 0; // თუ არასწორი მნიშვნელობაა, მიენიჭება ნულოვანი
            }
        }

        public int Minutes
        {
            get => minutes;
            set
            {
                if (value >= 0 && value <= 59)
                    minutes = value;
                else
                    minutes = 0; // თუ არასწორი მნიშვნელობაა, მიენიჭება ნულოვანი
            }
        }

        public int Seconds
        {
            get => seconds;
            set
            {
                if (value >= 0 && value <= 59)
                    seconds = value;
                else
                    seconds = 0; // თუ არასწორი მნიშვნელობაა, მიენიჭება ნულოვანი
            }
        }

        public Clock(int hours, int minutes, int seconds)
        {
            Hours = hours;
            Minutes = minutes;
            Seconds = seconds;
        }

        public void AddSecond()
        {
            seconds++;
            if (seconds > 59)
            {
                seconds = 0;
                AddMinute();
            }
        }

        public void AddMinute()
        {
            minutes++;
            if (minutes > 59)
            {
                minutes = 0;
                AddHour();
            }
        }

        public void AddHour()
        {
            hours++;
            if (hours > 23)
            {
                hours = 0;
            }
        }

        public void SubtractSecond()
        {
            seconds--;
            if (seconds < 0)
            {
                seconds = 59;
                SubtractMinute();
            }
        }

        public void SubtractMinute()
        {
            minutes--;
            if (minutes < 0)
            {
                minutes = 59;
                SubtractHour();
            }
        }

        public void SubtractHour()
        {
            hours--;
            if (hours < 0)
            {
                hours = 23;
            }
        }

        public void GetCurrentTime()
        {
            Console.WriteLine($"{hours:D2}:{minutes:D2}:{seconds:D2}");
        }
    }
}
