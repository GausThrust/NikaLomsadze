internal class Program
{

    //Practice 1

    static int NumAtIndex(int[] array, int index)
    {
        Console.Write("Number at index 4 in the array is " + array[index]);
        return array[index];

    }


    //Practice 2

    static int SumOfDigits(int[] array, int index)
    {
        int num = array[index];
        int sum = 0;

        while (num > 0)
        {
            int digit = num - (num / 10) * 10;
            sum += digit;
            num = num / 10;
        }
        Console.Write("The sum of the digits of a number at index " + index + " is " + sum);
        return sum;
    }

    //Practice 3

    static int[] ArrayIntCreator()
    {
        Console.Write("Enter size of array: ");
        int size = Convert.ToInt32(Console.ReadLine());

        int[] array = new int[size];
        for (int i = 0; i < size; i++)
        {
            Console.Write("Enter integer for the index " + i + ": ");
            array[i] = Convert.ToInt32(Console.ReadLine());
        }

        return array;
    }

    static int FindHighAndLow(int[] array)
    {
        if (array == null || array.Length == 0)
        {
            Console.WriteLine("Array is empty or null");
        }

        int highest = array[0];
        int lowest = array[0];

        for (int i = 1; i < array.Length; i++)
        {
            if (highest < array[i])
            {
                highest = array[i];
            }

            if (lowest > array[i]) 
            {
                lowest = array[i];
            }

        }
        Console.Write("The minimum number in array is " + lowest);
        Console.WriteLine();
        Console.Write("The maximum number in array is " + highest);
        return highest;
    }

    //Practice 4

    static double ArithmeticAverage(int[] array) 
    {
        if (array == null || array.Length == 0)
        {
            Console.WriteLine("Array is empty or null");
        }

        int sum = 0;
        for (int i = 0; i < array.Length; i++)
        {
            sum += array[i];
        }

        double average = (double)sum / array.Length;
        Console.Write("Arithmetic average of array is " + average);
        return average;
    }

    //Practice 5

    static int FactorialIfExists(int[] array, int number)
    {
        
        if (array == null || array.Length == 0)
        {
            Console.WriteLine("Array is empty or null");
            return -1;         }
        
        
        bool found = false;
        for (int i = 0; i < array.Length; i++)
        {
            if (array[i] == number)
            {
                found = true;
                break;
            }
        }

        if (!found)
        {
            Console.WriteLine("Number " + number + " was not found in the given array");
            return -1; 
        }

        int factorial = 1;
        for (int i = 1; i <= number; i++)
        {
            factorial *= i;
        }

        Console.WriteLine("Factorial of " + number + " is " + factorial);
        return factorial;
    }

    //Practice 6

    static char[] ArrayCharCreator()
    {
        Console.Write("Enter size of array: ");
        int size = Convert.ToInt32(Console.ReadLine());

        char[] array = new char[size];
        for (int i = 0; i < size; i++)
        {
            Console.Write("Enter char for the index " + i + ": ");
            array[i] = Convert.ToChar(Console.ReadLine());
        }

        return array;
    }

    static int CountChar(char[] array, char targetChar)
    {
        if (array == null || array.Length == 0)
        {
            Console.WriteLine("Array is empty or null");
            return 0; 
        }

        int count = 0;

        for (int i = 0; i < array.Length; i++)
        {
            if (array[i] == targetChar)
            {
                count++;
            }
        }
        Console.Write("'" + targetChar + "' shegvxvda " + count + "-jer");
        return count;
    }


    //Practice 7

    static int[,] TwoDimArrayCreator()
    {
        Console.Write("Enter count of rows:");
        int x = Convert.ToInt32(Console.ReadLine());
        Console.Write("Enter counts of columns:");
        int y = Convert.ToInt32(Console.ReadLine());
        int[,] array = new int[x, y];

        for (int i = 0; i < array.GetLength(0); i++)
        {
            for (int j = 0; j < array.GetLength(1); j++)
            {
                Console.Write("Enter integer for index " + i + "," + j + ":");
                array[i, j] = Convert.ToInt32(Console.ReadLine());
            }
        }
        
        return array;
    }

    static int[,] SumOfTwoArrays(int[,] array1, int[,] array2)  
    {
        if (array1.GetLength(0) != array2.GetLength(0) || array1.GetLength(1) != array2.GetLength(1))
        {
            Console.WriteLine("Arrays do not have the same dimensions.");
            return null;
        }

        int rows = array1.GetLength(0);
        int cols = array1.GetLength(1);

        int[,] resultArray = new int[rows, cols];

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                resultArray[i, j] = array1[i, j] + array2[i, j];
            }
        }

        Console.WriteLine("Here is the sum of two matrices");
        for (int i = 0; i < rows; i++)
        {
            for(int j = 0;j < cols; j++)
            {
                Console.Write(resultArray[i, j] + ", ");
            }
            Console.WriteLine();
        }
        return resultArray;

    }

    //Practice 8

    static int GiveNumber()
    {
        Console.Write("Enter a positive number: ");
        int num = Convert.ToInt32(Console.ReadLine());
        return num;
    }

    static void BreakdownInteger(int number)
    {
        
        if (number < 0)
        {
            Console.Write("-");
            number = -number; 
        }

        if (number == 0)
        {
            Console.WriteLine("0 * 10^0");
            return;
        }

        int temp = number;
        int power = 0;
        while (temp >= 10)
        {
            temp /= 10;
            power++;
        }

        temp = number;
        while (power >= 0)
        {
            int divisor = (int)Math.Pow(10, power); 
            int digit = temp / divisor; 
            temp %= divisor; 

            Console.Write($"{digit} * 10^{power}");

            if (power > 0)
            {
                Console.Write(" + ");
            }

            power--;
        }

        Console.WriteLine();
    }

    //Practice 9

    static int MultiplyElements(params int[] numbers)
    {
       
        int product = 1;

        if (numbers.Length == 0)
        {
            Console.WriteLine("No numbers provided to multiply.");
            return 0; 
        }

        foreach (int number in numbers)
        {
            product *= number;
        }

        Console.Write("The product of array elements is: " + product);
        return product;
    }



   
}




