namespace OOPSystem
{
    public class Developer : Employee
    {
        public Developer(int id, string name, decimal salary, string department) : base(id, name, salary, department)
        {

        }
        public override decimal CalculateBonus()
        {
            return Salary * 0.15m;
        }
    }

}

//Create Employee class with :
//- Id
//- Name
//- Salary
//- Department