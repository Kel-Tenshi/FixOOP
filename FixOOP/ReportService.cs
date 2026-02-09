namespace OOP_Fundamentals_Library
{
    public static class ReportService
    {
        // Универсальный метод вместо дублирования
        public static void GenerateReport(Person person)
        {
            Console.WriteLine("REPORT");
            person.PrintInfo();

            if (person is Employee emp)
            {
                Console.WriteLine($"Financial Info: {emp.Salary}");
            }
        }
    }
}