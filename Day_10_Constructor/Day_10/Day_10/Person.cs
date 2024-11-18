using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day_10
{
    public class Person
    {
        public string Name { get; private set; }
        public int Age { get; set; }
        public string PersonalID { get; private set; }

        public Home home { get; set; }

        public Person(string name, int age, string personalID, Home home)
        {
            Name = name;
            Age = age;
            PersonalID = personalID;
        }
    }
}
