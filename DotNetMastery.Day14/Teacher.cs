using System;
using System.Collections.Generic;
using System.Text;

namespace DotNetMastery.Day14
{
    public class Teacher : Person
    {
        public double Salary { get; set; }
        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.WriteLine($"Role: Teacher | Salary: Rs. {Salary}");
        }
    }
}
