//Practice 1

Console.Write("Enter array size: ");
int x1 = Convert.ToInt32(Console.ReadLine());

int[] array1 = new int[x1];

for (int i = 0; i < array1.Length; i++)
{
    Console.Write("Enter number for index " + i + ": ");
    array1[i] = Convert.ToInt32(Console.ReadLine());

}

Console.WriteLine("Here is you array!");
for (int i = 0; i < array1.Length; i++)
{
    Console.WriteLine(array1[i]);
}


//Practice 2

Console.Write("Enter array size: ");
int x2 = Convert.ToInt32(Console.ReadLine());

int[] array2 = new int[x2];

for (int i = 0; i < array2.Length; i++)
{
    Console.Write("Enter number for index " + i + ": ");
    array2[i] = Convert.ToInt32(Console.ReadLine());
}

Console.WriteLine("Here is your array in reverse order!");
for (int i = array2.Length - 1; i >= 0; i--)
{
    Console.WriteLine(array2[i]);
}

//Practice 3

Console.Write("Enter array size: ");
int x3 = Convert.ToInt32(Console.ReadLine());

int sum = 0;
int[] array3 = new int[x3];

for (int i = 0; i < array3.Length; i++)
{
    Console.Write("Enter number for index " + i + ": ");
    array3[i] = Convert.ToInt32(Console.ReadLine());
}

for (int i = 0; i < array3.Length; i++)
{
    sum += array3[i];
}
Console.WriteLine(sum);

//Practice 4

Console.Write("Enter array size: ");
int x4 = Convert.ToInt32(Console.ReadLine());

int mult = 1;
int[] array4 = new int[x4];

for (int i = 0; i < array4.Length; i++)
{
    Console.Write("Enter number for index " + i + ": ");
    array4[i] = Convert.ToInt32(Console.ReadLine());
}

for (int i = 0; i < array4.Length; i++)
{
    mult *= array4[i];
}
Console.WriteLine(mult);

//Practice 5
Console.Write("Enter array size: ");
int x5 = Convert.ToInt32(Console.ReadLine());
int[] array5 = new int[x5];

for (int i = 0; i < array5.Length; i++)
{
    Console.Write("Enter number for index " + i + ": ");
    array5[i] = Convert.ToInt32(Console.ReadLine());
}

Console.WriteLine("Unique elements of array are:");
for (int i = 0; i < array5.Length; i++)
{
    int count = 0;
    for (int j = 0; j < array5.Length; j++)
    {
        if (array5[i] == array5[j])
        {
            count++;
        }
    }

    if (count == 1)
    {
        Console.WriteLine(array5[i]);
    }
}

//Practice 6
Console.Write("Enter array row size: ");
int x6 = Convert.ToInt32(Console.ReadLine());
Console.Write("Enter array column size: ");
int x7 = Convert.ToInt32(Console.ReadLine());
int[,] array6 = new int[x6, x7];

for (int i = 0; i < array6.GetLength(0); i++)
{
    for (int j = 0; j < array6.GetLength(1); j++)
    {
        Console.Write("Enter number for index " + i + "," + j + ":");
        array6[i, j] = Convert.ToInt32(Console.ReadLine());
    }
}

Console.WriteLine("Here is matrix view of multidimensional array!");
for (int i = 0; i < array6.GetLength(0); i++)
{
    for (int j = 0; j < array6.GetLength(1); j++)
    {
        Console.Write(array6[i, j] + ", ");
    }
    Console.WriteLine();
}

//Practice 7

Console.Write("Enter array row size: ");
int x8 = Convert.ToInt32(Console.ReadLine());
Console.Write("Enter array column size: ");
int x9 = Convert.ToInt32(Console.ReadLine());
int[,] array7 = new int[x8, x9];
int[,] array8 = new int[x8, x9];
int[,] sumedArray = new int[x8, x9];
Console.WriteLine("Fill first matrix");
for (int i = 0; i < array7.GetLength(0); i++)
{
    for (int j = 0; j < array7.GetLength(1); j++)
    {
        Console.Write("Enter number for index " + i + "," + j + ":");
        array7[i, j] = Convert.ToInt32(Console.ReadLine());
    }
}

Console.WriteLine("Fill second matrix");
for (int i = 0; i < array8.GetLength(0); i++)
{
    for (int j = 0; j < array8.GetLength(1); j++)
    {
        Console.Write("Enter number for index " + i + "," + j + ":");
        array8[i, j] = Convert.ToInt32(Console.ReadLine());
    }
}

Console.WriteLine("Here is sum of two martices");
for (int i = 0; i < sumedArray.GetLength(0); i++)
{
    for (int j = 0; j < sumedArray.GetLength(1); j++)
    {
        sumedArray[i, j] = array7[i, j] + array8[i, j];
    }
}

for (int i = 0; i < sumedArray.GetLength(0); i++)
{
    for (int j = 0; j < sumedArray.GetLength(1); j++)
    {
        Console.Write(sumedArray[i, j] + ", ");
    }
    Console.WriteLine();
}

//Practice 8

int[][] matrix1 = {
            new int[] { 0, 1, 1, 1, 1, 1, 1 },
            new int[] { 0, 0, 1, 1, 1, 1, 1 },
            new int[] { 0, 0, 0, 1, 1, 1, 1 },
            new int[] { 0, 0, 0, 0, 1, 1, 1 },
            new int[] { 0, 0, 0, 0, 0, 1, 1 },
            new int[] { 0, 0, 0, 0, 0, 0, 1 },
            new int[] { 0, 0, 0, 0, 0, 0, 0 }
        };

Console.WriteLine("Matrix 1:");
for (int i = 0; i < matrix1.Length; i++)
{
    for (int j = 0; j < matrix1[i].Length; j++)
    {
        Console.Write(matrix1[i][j] + " ");
    }
    Console.WriteLine();
}

int[][] matrix2 = new int[matrix1[0].Length][];
for (int i = 0; i < matrix2.Length; i++)
{
    matrix2[i] = new int[matrix1.Length];
}

for (int i = 0; i < matrix1.Length; i++)
{
    for (int j = 0; j < matrix1[i].Length; j++)
    {
        matrix2[j][matrix1.Length - 1 - i] = matrix1[i][j];
    }
}

Console.WriteLine("Matrix 2:");
for (int i = 0; i < matrix2.Length; i++)
{
    for (int j = 0; j < matrix2[i].Length; j++)
    {
        Console.Write(matrix2[i][j] + " ");
    }
    Console.WriteLine();
}