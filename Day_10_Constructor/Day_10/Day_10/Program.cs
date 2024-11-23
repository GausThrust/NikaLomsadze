 namespace Day_10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Home home1 = new Home("Kutaisi", "Kiu Dorms1");
            Home home2 = new Home("Tbilisi", "Varketili");
            Home home3 = new Home("Kutaisi", "Kiu Dorms3");


            Person nika = new Person("Nika", 20, "1121", home1);
            Person dato = new Person("Dato", 17, "0015", home2);
            Person luka = new Person("Luka", 25, "0101", home3);

            Person[] people = new Person[3];
            people[0] = nika;
            people[1] = dato;
            people[2] = luka;
        }
    }
}
