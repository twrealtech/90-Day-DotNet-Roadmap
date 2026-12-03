using System;
using System.Collections.Generic;
using System.Text;

namespace DotNetMastery.Day15
{
    public class Designer : Employee, IPayable
    {
        public double Salary { get; set; }
        public override void ShowRole()
        {
            Console.WriteLine($"{Name} is a Designer");
        }
        public double CalculatePay()
        {
            return Salary + 5000;
        }
    }
}
