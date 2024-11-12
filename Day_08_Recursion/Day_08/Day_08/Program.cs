//Practice 1

static void Counter(int num)
{
    if (num < 1)
    {
        return;
    }

    Counter(num - 1);

    Console.Write(num + " ");
}


//Practice 2

static int Adder(int num)
{
    if (num <= 1)
    {
        return 0;
    }

    int sum = num + Adder(num - 1);

    return sum;
}


//Practice 3

static int DigitCounter(int num)
{
    if (num >= -9 && num <= 9)
    {
        return 1;
    }

    return 1 + DigitCounter(num / 10);
}


//Practice 4

static int PowerOf(int num, int power)
{
    if (power == 0)
    {
        return 1;
    }

    return num * PowerOf(num, power - 1);
}


//Practice 5

static bool IsPalindrome(string str)
{
    if (str.Length <= 1)
    {
        return true;
    }

    if (str[0] != str[^1])
    {
        return false;
    }
    
    return IsPalindrome(str.Substring(1, str.Length - 2));
}

