// Class 3: Main Program Execution using ArrayList
using SalaryCalculatorApp;
using System.Collections;

public class Program
{
    static void Main(string[] args)
    {
        // Using ArrayList to store employee and calculation records
        ArrayList recordList = new ArrayList();

        Console.WriteLine("=== PABLO WORLD MANUFACTURING COMPANY ===");
        Console.WriteLine("Multi-Class OOP Salary System\n");

        // User Inputs
        Console.Write("Enter Employee Status (Full Time / Part Time): ");
        string status = Console.ReadLine();

        Console.Write("Enter Years of Service: ");
        double tenure = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter Present Base Salary: ");
        double salary = Convert.ToDouble(Console.ReadLine());

        // Instantiate Classes
        Employee emp = new Employee(status, tenure, salary);
        SalaryCalculator calculator = new SalaryCalculator();
        calculator.Compute(emp);

        // Storing results or objects in ArrayList
        recordList.Add(emp);
        recordList.Add(calculator);

        // Display Results
        Console.WriteLine("\n--- COMPUTATION RESULTS ---");
        Console.WriteLine($"Status        : {emp.Status}");
        Console.WriteLine($"Tenure        : {emp.Tenure} years");
        Console.WriteLine($"Base Salary   : Php {emp.BaseSalary:F2}");
        Console.WriteLine($"Percent Raise : {calculator.PercentRate}%");
        Console.WriteLine($"Raise Amount  : Php {calculator.RaiseAmount:F2}");
        Console.WriteLine($"New Salary    : Php {calculator.NewSalary:F2}");

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}