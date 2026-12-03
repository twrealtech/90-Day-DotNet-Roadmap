using DotNetMastery.Day14;
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<Person> people = new List<Person>();
        people.Add(new Student { Name = "Ahmed", Age = 20, Marks = 85 });
        people.Add(new Teacher { Name = "Sir Ali", Age = 35, Salary = 80000 });
        people.Add(new Student { Name = "Fatima", Age = 19, Marks = 92 });

        foreach (var p in people)
        {
            p.ShowInfo();
            Console.WriteLine("------------------");
        }
        Console.ReadKey();
    }
}