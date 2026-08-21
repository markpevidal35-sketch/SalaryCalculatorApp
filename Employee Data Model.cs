using System;
using System.Collections;

namespace SalaryCalculatorApp
{

    // Class 1: Employee Data Model
    public class Employee
    {
        public string Status { get; set; }
        public double Tenure { get; set; }
        public double BaseSalary { get; set; }

        public Employee(string status, double tenure, double salary)
        {
            Status = status;
            Tenure = tenure;
            BaseSalary = salary;
        }
    }
}