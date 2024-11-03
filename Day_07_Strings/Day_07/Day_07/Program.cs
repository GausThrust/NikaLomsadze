// Practice 1
using System.Text;


string text = "Hello";


static void CountChar(string input, bool countVowels = true)
{
    int count = 0;
    input = input.ToLower();

    foreach (char ch in input)
    {
        if (char.IsLetter(ch))
        {
            bool isVowel = "aeiou".Contains(ch);

            if ((countVowels && isVowel) || (!countVowels && !isVowel))
            {
                count++;
            }
        }
    }

    Console.WriteLine($"{(countVowels ? "Vowel" : "Consonant")} count: {count}");
}

static void GetChar(string input, bool getVowels = true)
{
    StringBuilder result = new StringBuilder();
    input = input.ToLower();

    foreach (char ch in input)
    {
        if (char.IsLetter(ch))
        {
            bool isVowel = "aeiou".Contains(ch);

            if ((getVowels && isVowel) || (!getVowels && !isVowel))
            {
                result.Append(ch + " ");
            }
        }
    }

    Console.WriteLine($"{(getVowels ? "Vowels" : "Consonants")}: " + result.ToString().Trim());
}

CountChar(text, false);
GetChar(text, false);


//Practie 2 

static String ReversedString(String input)
{
    char[] chars = input.ToCharArray();
    Array.Reverse(chars);
    return new String(chars);
}

Console.WriteLine(ReversedString(text));


//Practice 3
static string AddSpaces(string input)
{
    StringBuilder spacedString = new StringBuilder();

    for (int i = 0; i < input.Length; i++)
    {
        spacedString.Append(input[i]);

        // Add a space after every character except the last one
        if (i < input.Length - 1)
        {
            spacedString.Append(' ');
        }
    }

    return spacedString.ToString();
}

Console.WriteLine(AddSpaces(text));

//Practice 4

static int CountWords(string input)
{
    if (string.IsNullOrWhiteSpace(input))
    {
        return 0;
    }

    int wordCount = 0;
    bool inWord = false;

    foreach (char ch in input)
    {
        if (char.IsWhiteSpace(ch))
        {
            inWord = false;
        }
        else
        {
            if (!inWord)
            {
                wordCount++;
                inWord = true;
            }
        }
    }

    return wordCount;
}

string LongText = "Hello, my name is Nika Lomsadze";

Console.WriteLine(CountWords(LongText));

//Practice 5

static int CountLetters(string input)
{
    int count = 0;

    foreach (char ch in input)
    {
        if (char.IsLetter(ch))
        {
            count++;
        }
    }

    return count;
}

static int CountNumbers(string input)
{
    int count = 0;

    foreach (char ch in input)
    {
        if (char.IsDigit(ch))
        {
            count++;
        }
    }

    return count;
}

static void DisplayCounts(string input, int letterCount, int numberCount)
{
    int otherCount = input.Length - letterCount - numberCount;

    Console.WriteLine($"\"{input}\" ->  Letters: {letterCount}, Numbers: {numberCount}, Others: {otherCount}");
}

string LastString = "Hello 1 !";

DisplayCounts(LastString,  CountLetters(LastString), CountNumbers(LastString));