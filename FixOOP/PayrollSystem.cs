namespace OOP_Fundamentals_Library
{
    public class PayrollSystem
    {
        public void ProcessSalary(Employee employee)
        {
            Console.WriteLine($"Processing salary for {employee.Name}. Current: {employee.Salary}");
            employee.ProcessSalaryIncrease();
        }
    }
}