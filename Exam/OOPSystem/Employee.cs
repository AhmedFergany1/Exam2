namespace OOPSystem
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Salary { get; set; }
        public string Department { get; set; }

        public Employee(int id, string name, decimal salary, string department)
        {
            Id = id;
            Name = name;
            Salary = salary;
            Department = department;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"ID: {Id}");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Salary: {Salary:C}");
            Console.WriteLine($"Department: {Department}");
        }

        public virtual decimal CalculateBonus()
        {
            return Salary * 0.1m;
        }
    }

}

//Create Employee class with :
//- Id
//- Name
//- Salary
//- Department