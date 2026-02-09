namespace OOP_Fundamentals_Library
{
    public abstract class Person
    {
        private string _name = string.Empty;
        private int _age;

        public string Name
        {
            get => _name;
            set => _name = !string.IsNullOrWhiteSpace(value) ? value : throw new ArgumentException("Имя не может быть пустым");
        }

        public int Age
        {
            get => _age;
            set => _age = value >= 0 ? value : throw new ArgumentException("Возраст не может быть отрицательным");
        }

        public abstract void PrintInfo();
    }
}