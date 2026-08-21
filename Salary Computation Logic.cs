// Class 2: Salary Computation Logic (Business Logic)
using SalaryCalculatorApp;

public class SalaryCalculator
{
    public double PercentRate { get; private set; }
    public double RaiseAmount { get; private set; }
    public double NewSalary { get; private set; }

    public void Compute(Employee emp)
    {
        // Determine percentage raise based on company table
        if (emp.Status.Equals("Full Time", StringComparison.OrdinalIgnoreCase))
        {
            PercentRate = (emp.Tenure < 5) ? 4.0 : 5.0;
        }
        else if (emp.Status.Equals("Part Time", StringComparison.OrdinalIgnoreCase))
        {
            PercentRate = (emp.Tenure < 5) ? 2.5 : 3.0;
        }
        else
        {
            PercentRate = 0.0;
        }

        // Calculations
        RaiseAmount = emp.BaseSalary * (PercentRate / 100);
        NewSalary = emp.BaseSalary + RaiseAmount;
    }
}
