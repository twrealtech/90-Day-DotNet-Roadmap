using DotNetMastery.Day11;

Console.WriteLine("=== LINQ - Day 11 ===");

List<Student> students = new()
{
    new Student{ Id= 1 , Name = "Tariq", Marks = 95, City = "Lahore" },
    new Student{ Id= 2 , Name = "Ali", Marks = 45, City = "Faisalabad" },
    new Student{ Id= 3 , Name = "Ahmad", Marks = 82, City = "Karachi" },
    new Student{ Id= 4 , Name = "Bilal", Marks = 38, City = "Islamabad" },
    new Student{ Id= 5 , Name = "Usman", Marks = 78, City = "Sialkot" },

};

// 1. Where - Filter
Console.WriteLine("\n--- Passed Students (Marks = >50) ---");
var passed = students.Where(s => s.Marks >= 50).ToList();
foreach (var s in passed)
    Console.WriteLine($"{s.Name} - {s.Marks}");

// 2. orderByDecsending - Topper First
Console.WriteLine("\n--- Passed Students (Marks=>50) ---");
var toppers = students.OrderByDescending(s => s.Marks).ToList();
foreach (var s in toppers)
    Console.WriteLine($"{s.Name} - {s.Marks}");

// 3. FirstOrDefault - Find one
Console.WriteLine("\n--- Find Tariq  ---");
var tariq = students.FirstOrDefault(s => s.Name == "Tariq");
Console.WriteLine(tariq != null ? $"{tariq.Name} - {tariq.Marks}":"Not Found");

// 4. Select - Only Names
Console.WriteLine("\n-- - Only Names  ---");
var names = students.Select(s => s.Name).ToList();
foreach (var n in names)
Console.WriteLine(n);

// 5. Count / Sum / Average
Console.WriteLine($"\nTotal Students: {students.Count}");
Console.WriteLine($"Passed Count: {passed.Count}");
Console.WriteLine($"Average Marks: {students.Average(s => s.Marks)}");
Console.WriteLine($"Higest Marks: {passed.Max(s => s.Marks)}");

// 6. Where +  City Filter
Console.WriteLine("\n--- Students from Lahore ---");
var lahore = students.Where(s => s.City =="Lahore").ToList();
foreach (var s in lahore)
    Console.WriteLine($"{s.Name} - {s.City}");

