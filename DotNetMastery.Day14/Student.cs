using System;
using System.Collections.Generic;
using System.Text;

namespace DotNetMastery.Day14
{
    public class Student : Person
    {
        public double Marks { get; set; }
        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.WriteLine($"Role: Student | Marks: {Marks} | Grade: {(Marks >= 80 ? "A" : "B")}");
        }
    }
}
