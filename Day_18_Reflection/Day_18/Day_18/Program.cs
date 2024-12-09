namespace Day_18
{
    using System;
    using System.Reflection;

    class Calculator
    {
        
        public double Add(double a, double b) => a + b;
        public double Subtract(double a, double b) => a - b;
        public double Multiply(double a, double b) => a * b;
        public double Divide(double a, double b)
        {
            if (b == 0)
                throw new ArgumentException("Division by zero is not allowed.");
            return a / b;
        }

        
        public double Power(double a, double b) => Math.Pow(a, b);
    }

    class Program
    {
        static void Main()
        {
            
            Type calculatorType = typeof(Calculator);
            object calculatorInstance = Activator.CreateInstance(calculatorType);

            Console.WriteLine("Calculator class has given methods: ");
            MethodInfo[] methods = calculatorType.GetMethods(BindingFlags.Public | BindingFlags.Instance)
            .Where(m => m.DeclaringType == typeof(Calculator)) 
            .ToArray();

            foreach (var method in methods)
            {
                string parameters = string.Join(", ", method.GetParameters().Select(p => $"{p.ParameterType.Name} {p.Name}"));
                Console.WriteLine($"- {method.Name} ({parameters})");
            }



            while (true)
            {
                try
                {
                    Console.WriteLine("\nchoose a method or write 'exit' to exit calculator:");
                    string methodName = Console.ReadLine();

                    if (methodName.ToLower() == "exit")
                        break;

                    MethodInfo method = calculatorType.GetMethod(methodName, BindingFlags.Public | BindingFlags.Instance);
                    if (method == null)
                    {
                        Console.WriteLine("wrong method name. try again.");
                        continue;
                    }

                    ParameterInfo[] parameters = method.GetParameters();
                    object[] args = new object[parameters.Length];

                    for (int i = 0; i < parameters.Length; i++)
                    {
                        Console.Write($"enter {parameters[i].Name} ({parameters[i].ParameterType.Name}): ");
                        string input = Console.ReadLine();

                        if (parameters[i].ParameterType == typeof(double))
                        {
                            if (!double.TryParse(input, out double parsedValue))
                            {
                                Console.WriteLine("wrong parameter. try again.");
                                i--;
                                continue;
                            }
                            args[i] = parsedValue;
                        }
                    }

                    object result = method.Invoke(calculatorInstance, args);
                    Console.WriteLine($"result: {result}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"mistake: {ex.Message}");
                }
            }
        }
    }

}
