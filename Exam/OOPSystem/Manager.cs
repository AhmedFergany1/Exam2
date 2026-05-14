namespace OOPSystem
{
    public class Manager : Employee
    {
        public Manager(int id, string name, decimal salary, string department) : base(id, name, salary, department)
        {

        }

        public override decimal CalculateBonus()
        {
            return Salary * 0.2m;
        }

    }

}

//Create Employee class with :
//- Id
//- Name
//- Salary
//- Department