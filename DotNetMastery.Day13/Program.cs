using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

class Program
{
    static List<Student> students = new List<Student>();
    static string filePath = "students.txt";

    static void Main()
    {
        // Auto Load old data on start
        LoadFromFile();

        while (true)
        {
            Console.Clear();
            Console.WriteLine("====== STUDENT MANAGEMENT SYSTEM - Day 13 ======");
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. View All Students");
            Console.WriteLine("3. Search Student by Name");
            Console.WriteLine("4. Save to File");
            Console.WriteLine("5. Delete Student");
            Console.WriteLine("6. Exit");
            Console.Write("Choose (1-6): ");

            string choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1": AddStudent(); break;
                    case "2": ViewStudents(); break;
                    case "3": SearchStudent(); break;
                    case "4": SaveToFile(); break;
                    case "5": DeleteStudent(); break;
                    case "6":
                        SaveToFile();
                        Console.WriteLine("Data Saved. Allah Hafiz!");
                        return;
                    default:
                        Console.WriteLine("Invalid Choice! Press any key...");
                        Console.ReadKey();
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine("Press any key...");
                Console.ReadKey();
            }
        }
    }

    static void AddStudent()
    {
        Console.Clear();
        Console.WriteLine("--- Add New Student ---");
        Console.Write("Enter Name: ");
        string name = Console.ReadLine();

        Console.Write("Enter Age: ");
        if (!int.TryParse(Console.ReadLine(), out int age))
        {
            Console.WriteLine("Invalid Age! Must be number.");
            Console.ReadKey(); return;
        }

        Console.Write("Enter Marks: ");
        if (!double.TryParse(Console.ReadLine(), out double marks))
        {
            Console.WriteLine("Invalid Marks!");
            Console.ReadKey(); return;
        }

        students.Add(new Student { Name = name, Age = age, Marks = marks });
        Console.WriteLine("Student Added Successfully!");
        Console.ReadKey();
    }

    static void ViewStudents()
    {
        Console.Clear();
        Console.WriteLine("--- All Students ---");
        if (students.Count == 0)
            Console.WriteLine("No Students Found!");
        else
        {
            foreach (var s in students)
                Console.WriteLine($"Name: {s.Name} | Age: {s.Age} | Marks: {s.Marks} | Grade: {s.GetGrade()}");
        }
        Console.WriteLine("\nPress any key...");
        Console.ReadKey();
    }

    static void SearchStudent()
    {
        Console.Clear();
        Console.Write("Enter Name to Search: ");
        string search = Console.ReadLine();
        // LINQ - Day 10
        var found = students.Where(s => s.Name.ToLower().Contains(search.ToLower())).ToList();
        if (found.Count == 0)
            Console.WriteLine("Not Found!");
        else
            foreach (var s in found)
                Console.WriteLine($"Found: {s.Name} | Age: {s.Age} | Marks: {s.Marks}");
        Console.ReadKey();
    }

    static void DeleteStudent()
    {
        Console.Clear();
        Console.Write("Enter Name to Delete: ");
        string name = Console.ReadLine();
        var student = students.FirstOrDefault(s => s.Name.ToLower() == name.ToLower());
        if (student != null)
        {
            students.Remove(student);
            Console.WriteLine("Deleted!");
        }
        else Console.WriteLine("Not Found!");
        Console.ReadKey();
    }

    static void SaveToFile()
    {
        try
        {
            List<string> lines = new List<string>();
            foreach (var s in students)
                lines.Add($"{s.Name},{s.Age},{s.Marks}");
            File.WriteAllLines(filePath, lines);
            Console.WriteLine("Saved to students.txt");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"File Save Error: {ex.Message}");
        }
        Console.ReadKey();
    }

    static void LoadFromFile()
    {
        try
        {
            if (File.Exists(filePath))
            {
                string[] lines = File.ReadAllLines(filePath);
                foreach (string line in lines)
                {
                    string[] parts = line.Split(',');
                    if (parts.Length == 3)
                    {
                        students.Add(new Student
                        {
                            Name = parts[0],
                            Age = int.Parse(parts[1]),
                            Marks = double.Parse(parts[2])
                        });
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Load Error: {ex.Message}");
        }
    }
}

// Class + Property + Method - Day 6, 11
class Student
{
    public string Name { get; set; }
    public int Age { get; set; }
    public double Marks { get; set; }

    public string GetGrade()
    {
        if (Marks >= 80) return "A";
        if (Marks >= 60) return "B";
        if (Marks >= 40) return "C";
        return "F";
    }
}