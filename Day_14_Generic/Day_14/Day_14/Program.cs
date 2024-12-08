namespace Day_14
{
    public class Program
    {
        //Method for swap (Task 1)

        static void SwapElements<T>(T[] array, T element1, T element2)
        {            
            if (array == null)
            {
                Console.WriteLine("The array cannot be null.");
                return;
            }

            bool element1Exists = false;
            bool element2Exists = false;

            for (int i = 0; i < array.Length; i++)
            {
                if (array[i].Equals(element1) == true)
                {
                    element1Exists = true;
                }
                if (array[i].Equals(element2) == true)
                {
                    element2Exists = true;
                }
            }

            if (!element1Exists || !element2Exists)
            {
                Console.WriteLine("One or both elements are not found in the array.");
                return;
            }

            int index1 = Array.IndexOf(array, element1);
            int index2 = Array.IndexOf(array, element2);

            if (index1 == index2)
            {
                Console.WriteLine("Both elements are the same. No swap needed.");
                return;
            }

            T temp = array[index1];
            array[index1] = array[index2];
            array[index2] = temp;

            Console.WriteLine($"Swapped elements: {element1} and {element2}");
        }


        //Method for finding maximum (Task 2)

        static T FindMaximum<T>(T[] array) where T : IComparable<T>
        {
            if (array == null || array.Length == 0)
            {
                Console.WriteLine("The array cannot be null or empty.");
            }

            T max = array[0]; 
            for (int i = 1; i < array.Length; i++)
            {
                if (array[i].CompareTo(max) > 0)
                { 
                    max = array[i]; 
                }
            }

            return max;
        }


        static void Main(string[] args)
        {
            
        }
    }
}
