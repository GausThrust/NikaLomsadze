//Practice 1

Console.WriteLine("Enter integer number :");
int x1 = Convert.ToInt32(Console.ReadLine());

if (x1 % 2 == 0)
{
    Console.WriteLine("Entered number " + x1 + " is even");
}
else
{
    Console.WriteLine("Entered number " + x1 + " is odd");
}


//Practice 2

Console.WriteLine("Enter first number :");
int s1 = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Enter second number :");
int s2 = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Enter third number :");
int s3 = Convert.ToInt32(Console.ReadLine());

if (s1 + s2 > s3 && s1 + s3 > s2 && s2 + s3 > s1)
{
    Console.WriteLine("This should be a triangle !");
}
else
{
    Console.WriteLine("This is not a triangle !");
}


//Practice 3

Console.WriteLine("Enter number :");
int p = Convert.ToInt32(Console.ReadLine());

int square = Convert.ToInt32(Math.Pow(p, 2));

Console.WriteLine("The pow of the entered number is " + square);


//Practice 4

Console.WriteLine("Enter your birth year :");
int year = Convert.ToInt32(Console.ReadLine());

switch (year % 12)
{
    case 0:
        Console.WriteLine(year + " was Monkey year");
        break;
    case 1:
        Console.WriteLine(year + " was Rooster year");
        break;
    case 2:
        Console.WriteLine(year + " was Dog year");
        break;
    case 3:
        Console.WriteLine(year + " was Pig year");
        break;
    case 4:
        Console.WriteLine(year + " was Rat year");
        break;
    case 5:
        Console.WriteLine(year + " was Ox year");
        break;
    case 6:
        Console.WriteLine(year + " was Tiger year");
        break;
    case 7:
        Console.WriteLine(year + " was Rabbit year");
        break;
    case 8:
        Console.WriteLine(year + " was Dragon year");
        break;
    case 9:
        Console.WriteLine(year + " was Snake year");
        break;
    case 10:
        Console.WriteLine(year + " was Horse year");
        break;
    case 11:
        Console.WriteLine(year + " was Goat year");
        break;
}


//Practice 5

Console.WriteLine("Enter your day of birth:");
int day = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Enter your month of birth:");
string month = Console.ReadLine();

string sign;

switch (month)
{
    case "January": sign = day <= 19 ? "Capricorn" : "Aquarius"; break;
    case "February": sign = day <= 18 ? "Aquarius" : "Pisces"; break;
    case "March": sign = day <= 20 ? "Pisces" : "Aries"; break;
    case "April": sign = day <= 19 ? "Aries" : "Taurus"; break;
    case "May": sign = day <= 20 ? "Taurus" : "Gemini"; break;
    case "June": sign = day <= 20 ? "Gemini" : "Cancer"; break;
    case "July": sign = day <= 22 ? "Cancer" : "Leo"; break;
    case "August": sign = day <= 22 ? "Leo" : "Virgo"; break;
    case "September": sign = day <= 22 ? "Virgo" : "Libra"; break;
    case "October": sign = day <= 22 ? "Libra" : "Scorpio"; break;
    case "November": sign = day <= 21 ? "Scorpio" : "Sagittarius"; break;
    case "December": sign = day <= 21 ? "Sagittarius" : "Capricorn"; break;
    default: sign = "Invalid month"; break;
}
if (sign != "Invalid month ")
{
    Console.WriteLine(day + " " + month + " is " + sign);
}
else
{
    Console.WriteLine("Please enter a valid month.");
}