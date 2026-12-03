using DotNetMastery.Day15;
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<Employee> team = new List<Employee>();
        team.Add(new Developer { Name = "Ahmed", Salary = 80000 });
        team.Add(new Designer { Name = "Fatima", Salary = 70000 });

        foreach (var emp in team)
        {
            emp.ShowRole();
            IPayable p = (IPayable)emp;
            Console.WriteLine($"Total Pay: Rs. {p.CalculatePay()}");
            Console.WriteLine("------------------");
        }
        Console.ReadKey();
    }
}