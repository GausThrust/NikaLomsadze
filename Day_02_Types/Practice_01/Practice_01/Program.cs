int a = 5;
int b = 7;
Console.WriteLine("a was " + a);
Console.WriteLine("b was " + b);
// ა)
int c;
c = a;
a = b;
b = c;
Console.WriteLine("now a is " + a);
Console.WriteLine("now b is " + b);

// ბ)
a = 5;
b = 7;
a = a + b;
b = a - b;
a = a - b;
Console.WriteLine("now a is " + a);
Console.WriteLine("now b is " + b);