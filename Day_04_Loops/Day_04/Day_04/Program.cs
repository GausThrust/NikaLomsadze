//Practice 1

int sum1 = 0;
int n1 = 0;
while (n1 < 10)
{
    n1++;
    sum1 += n1;
}

Console.Write("Sum from 0 to 10 is " + sum1);

//Practice 2

int n2 = 0;
int sum2 = 0;

Console.Write("Enter a number:");
int x1 = Convert.ToInt32(Console.ReadLine());

while (n2 < x1)
{
    n2++;
    sum2 += n2;
}

Console.Write("Sum from 1 to " + x1 + " is " + sum2);

//Practice 3

Console.Write("Enter a number: ");
int x2 = Convert.ToInt32(Console.ReadLine());

for (int i = 1; i <= x2; i++)
{
    Console.Write(i + " cubed is " + Math.Pow(i, 3));

}

//Practice 4

int sum4 = 0;
Console.Write("Enter a number: ");
int x4 = Convert.ToInt32(Console.ReadLine());

for (int i = 0; i <= x4; i++)
{
    if (i % 2 == 1)
    {
        sum4 += i;
    }
}

Console.WriteLine("The sum of odd numbers from 1 to " + x4 + " is " + sum4);

//Practice 5


Console.Write("Enter the number of rows for Floyd's Triangle: ");
int rows = Convert.ToInt32(Console.ReadLine());

for (int i = 1; i <= rows; i++)
{
    int num1 = i % 2;

    for (int j = 1; j <= i; j++)
    {
        if (j == i)
        {
            Console.Write("1 ");
        }
        else
        {
            Console.Write(num1 + " ");
            num1 = 1 - num1;
        }
    }
    Console.WriteLine();
}

//Practice 6

Console.Write("Enter a number:");
int x6 = Convert.ToInt32(Console.ReadLine());
int num2 = 0;

Console.Write("divisors of " + x6 + " are: ");
for (int i = 1; i <= x6; i++)
{
    if (x6 % i == 0)
    {
        Console.Write(i + " ");

    }

}

//Practice 7

Console.Write("Enter a number: ");
int n7 = Convert.ToInt32(Console.ReadLine());

int a = 0;
int b = 1;
int nextNum;

Console.Write(a);

for (int i = 0; i < n7; i++)
{
    Console.Write(", " + b);
    nextNum = a + b;
    a = b;
    b = nextNum;
}

//Practice 8

Console.Write("Enter an integer: ");
int n8 = int.Parse(Console.ReadLine());

string binary = "";

if (n8 == 0)
{
    binary = "0";
}
else
{
    while (n8 > 0)
    {
        int remainder = n8 % 2;
        binary = remainder + binary;
        n8 /= 2;
    }
}

Console.WriteLine("decimal " + n8 + " in binary is " + binary);
