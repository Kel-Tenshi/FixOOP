namespace OOP_Fundamentals_Library
{
    public class Manager : Employee
    {
        public string Department { get; set; } = string.Empty;
        private readonly List<Employee> _team = new();

        public IReadOnlyCollection<Employee> Team => _team.AsReadOnly();

        public override void PrintInfo()
        {
            Console.WriteLine($"Manager: {Name}, {Age} years old, Department: {Department}");
        }

        public void AddTeamMember(Employee emp) => _team.Add(emp);

        public override void ProcessSalaryIncrease()
        {
            Salary += 2000;
        }
    }
}