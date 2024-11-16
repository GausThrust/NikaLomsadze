namespace Task1
{
    internal class Program
    {
        static void ShowPairs(int number, int[] array)
        {
            int left = 0;
            int right = array.Length - 1;

            while (left < right)
            {
                int sum = array[left] + array[right];

                if(sum == number)
                {
                    Console.WriteLine($"[{array[left]}, {array[right]}]");
                    left++;
                    right--;
                }
                else if (sum < number)
                {
                    left++;
                }
                else
                {
                    right--;
                }
            }
            
        } 

        static void Main(string[] args)
        {
            //int[] array = { 1, 2, 3, 5, 6, 7, 8, 10, 11, 13, 14 };
            //ShowPairs(5, array);

        }
    }
}
