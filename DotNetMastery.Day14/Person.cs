using System;
using System.Collections.Generic;
using System.Text;

namespace DotNetMastery.Day14
{
    public class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }

        public virtual void ShowInfo()
        {
            Console.WriteLine($"Name: {Name} | Age: {Age}");
        }
    }
}
