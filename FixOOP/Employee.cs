namespace OOP_Fundamentals_Library
{
    public class Employee : Person
    {
        private decimal _salary;
        public string Position { get; set; } = string.Empty;

        public decimal Salary
        {
            get => _salary;
            set => _salary = value >= 0 ? value : throw new ArgumentException("Зарплата не может быть отрицательной");
        }

        public override void PrintInfo()
        {
            Console.WriteLine($"Employee: {Name}, {Age} years old, Position: {Position}");
        }

        public virtual void ProcessSalaryIncrease()
        {
            Salary += 1000;
        }
    }
}