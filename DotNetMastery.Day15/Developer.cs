using System;
using System.Collections.Generic;
using System.Text;

namespace DotNetMastery.Day15
{
    public class Developer : Employee, IPayable
    {
        public double Salary { get; set; }
        public override void ShowRole()
        {
            Console.WriteLine($"{Name} is a Developer");
        }
        public double CalculatePay()
        {
            return Salary + 10000;
        }
    }
}
