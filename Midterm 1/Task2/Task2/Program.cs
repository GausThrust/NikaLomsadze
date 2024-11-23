namespace Task2
{
    internal class Program
    {
        static int Finder(int[] array1, int[] array2)
        {
            int sum1 = 0, sum2 = 0;

            for (int i = 0; i < array1.Length; i++)
            {
                sum1 += array1[i];
                sum2 += array2[i];
            }

            sum2 += array2[array2.Length - 1];


            return sum2 - sum1;
        }

        static void Main(string[] args)
        {
            //int[] array1 = { 2, 3, 4, 5, 6, 7, 8, 9 };
            //int[] array2 = { 1, 2, 3, 4, 5, 6, 7, 8, 9 };

            //Console.WriteLine(Finder(array1, array2));
        }
    }
}
