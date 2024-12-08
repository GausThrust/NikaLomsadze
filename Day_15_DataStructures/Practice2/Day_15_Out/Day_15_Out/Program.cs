namespace Day_15_Out
{
    public enum Status
    {
        Success,
        PowMustBeaPositiveOrZero,
        MinMustBeValid
    }

    public static class MATH
    {
        public static double Pow(double baseNumber, double exponent, out Status status)
        {
            if (exponent < 0)
            {
                status = Status.PowMustBeaPositiveOrZero;
                return 0;
            }

            double result = 1;
            for (int i = 0; i < exponent; i++)
            {
                result *= baseNumber;
            }

            status = Status.Success;
            return result;
        }

        public static double Min(double number1, double number2, out Status status)
        {
            if (number1 == number2)
            {
                status = Status.MinMustBeValid;
                return 0;
            }

            status = Status.Success;
            return number1 < number2 ? number1 : number2;
        }

        public static double Max(double number1, double number2, out Status status)
        {
            status = Status.Success;
            return number1 > number2 ? number1 : number2;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter base number for Pow function:");
            double baseNumber = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Enter exponent for Pow function:");
            double exponent = Convert.ToDouble(Console.ReadLine());

            Status status;
            double result = MATH.Pow(baseNumber, exponent, out status);
            Console.WriteLine($"Pow result: {result}, Status: {status}");

            Console.WriteLine("\nEnter first number for Min function:");
            double number1 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Enter second number for Min function:");
            double number2 = Convert.ToDouble(Console.ReadLine());

            result = MATH.Min(number1, number2, out status);
            Console.WriteLine($"Min result: {result}, Status: {status}");

            Console.WriteLine("\nEnter first number for Max function:");
            double number3 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Enter second number for Max function:");
            double number4 = Convert.ToDouble(Console.ReadLine());

            result = MATH.Max(number3, number4, out status);
            Console.WriteLine($"Max result: {result}, Status: {status}");
        }
    }
}
