using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//Practice 1
namespace Day_09
{
    public class Cat
    {
        private string name;
        private string breed;
        private int age;
        private string sex;
        private int EatenFoodInBite = 10;

        public string Name
        {
            get
            {
                return name;
            }
            set
            {
                name = value;
            }
        }

        public string Breed { get; set; }

        public int Age
        {
            get
            {
                return age;
            }
            set
            {
                if (age >= 0)
                {
                    age = value;
                }
                else Console.WriteLine("Age cannot be negative.");
            }
        }

        public string Sex { get; set; }

        public void Meow(int times)
        {
            for (int i = 0; i < times; i++)
            {
                Console.WriteLine("Meowing ...");
            }
        }

        public void Eat(int grams)
        {
            int bite = grams / EatenFoodInBite;
            Console.WriteLine($"{Name} start eating.");

            if (grams % EatenFoodInBite != 0)
            {
                bite += 1;
            }

            for (int i = 0; i < bite; i++)
            {
                Console.WriteLine("Eating ...");
            }
        }
    }
}
