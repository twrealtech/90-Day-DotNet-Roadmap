Console.WriteLine("=== File Handling + Exception Handling - Day 12 ===");
string filePath = "student.txt";

//1. Write to file

try
{
	Console.WriteLine("\n--- Writing to File ---");
	List<string> lines = new()
	{
		"1. Tariq, 95, Lahore",
		"2. Ali, 45, Faisalabad",
		"3. Ahmad, 82, Karachi"
	};
	File.WriteAllLines(filePath, lines);
	Console.WriteLine("File Saved Successfully!");

}
catch (Exception ex)
{
	Console.WriteLine($"Error saving file: {ex.Message}");
}

//2. Read from file
try
{
	Console.WriteLine("\n--- Reading from File ---");
    if (File.Exists(filePath))
    {
		string[] allLines = File.ReadAllLines(filePath);
		foreach (string line in allLines)
		{
			string[] parts = line.Split(',');
			Console.WriteLine($"ID: {parts[0]} | Name: {parts[1]} | City: {parts[2]}");
		}
    }
    else
    {
		 Console.WriteLine("File Not Found!");
    }

}
catch (Exception ex)
{
	Console.WriteLine($"Error Reading file: {ex.Message}");
}

//3. Append to File

try
{
	Console.WriteLine("\n--- Appending New Student ---");
	File.AppendAllText(filePath, "4.Bilal,78,Sialkot");
	Console.WriteLine("New Student Added!");

}
catch (Exception ex)
{
	Console.WriteLine($"Error: {ex.Message}");
}
//2. Read again after append from file
try
{
    Console.WriteLine("\n--- Reading again from File after append new student ---");
    if (File.Exists(filePath))
    {
        string[] allLines = File.ReadAllLines(filePath);
        foreach (string line in allLines)
        {
            string[] parts = line.Split(',');
            Console.WriteLine($"ID: {parts[0]} | Name: {parts[1]} | City: {parts[2]}");
        }
    }
    else
    {
        Console.WriteLine("File Not Found!");
    }

}
catch (Exception ex)
{
    Console.WriteLine($"Error Reading file: {ex.Message}");
}
//4. Divided by zero - Exception Handling Demo

Console.WriteLine("\n--- Exception Handling Demo ---");
try
{
	Console.Write("Enter Number 1: ");
	int num1 = int.Parse(Console.ReadLine()??"0");
	Console.Write("Enter Number 2: ");
	int num2 = int.Parse(Console.ReadLine()??"0");
	int result = num1 / num2;
	Console.WriteLine($"Result: {result}");
}
catch (DivideByZeroException)
{
	Console.WriteLine($"Error:  Cannot Divide by Zero!");
}
catch (FormatException)
{
	Console.WriteLine($"Error:  Please Enter numbers only!");
}
catch (Exception ex)
{
	Console.WriteLine($"Unexpected eEror:  {ex.Message}");
}
finally
{
	Console.WriteLine($"Program finished - Finally Alway Runs!");

}
Console.WriteLine("\nPress any key to exit...");
Console.ReadKey();