namespace Employees
{
    public abstract class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        private long PhoneNumber { get; set; }        // changed to long
        public int Salary { get; set; } = 0;
        public int HourRate { get; set; }

        protected Employee(int id, string name, long phoneNumber, int salary, int hourRate)
        {
            this.Id = id;
            this.Name = name;
            this.PhoneNumber = phoneNumber;
            this.Salary = salary;
            this.HourRate = hourRate;                 // fixed to use the correct parameter
        }
        public abstract void Review();
        public void print(Employee employee)
        {
            Console.WriteLine($"Employee Review - ID: {employee.Id}, Name: {employee.Name}, Phone: {employee.PhoneNumber}");
        }
    }
    public class Fulltime : Employee
    {
        int HourRate = 200;

        public string department { get; set; }
        public Fulltime(int Salary, string Department, int Id, string Name, int PhoneNumber, string WorkPlace, int HourRate)
            : base(Id, Name, PhoneNumber, 0, HourRate)
        {
            Department = Department;
        }
        public void CalculateSalary(Employee employee)
        {
            Salary = HourRate * 160;
            Console.WriteLine($"Full-time Employee {employee.Name} has a monthly salary of ${Salary}");
        }
        public override void Review()
        {
            Console.WriteLine("Full-time Employee review: Good performance.");
        }

        internal static void CalculateSalary()
        {
            throw new NotImplementedException();
        }
    }
    public class Freelance : Employee
    {
        int HourRate = 70;
        private int v1;
        private string v2;
        private long v3;
        private int v4;
        private int v5;

        public Freelance(int id, string name, long phoneNumber, int salary, int hourRate)
            : base(id, name, phoneNumber, salary, hourRate)
        {
            this.v1 = id;
            this.v2 = name;
            this.v3 = phoneNumber;
            this.v4 = salary;
            this.v5 = hourRate;
        }

        protected Freelance(int Id, string Name, int PhoneNumber, int Salary, int HourRate) : base(Id, Name, PhoneNumber, Salary, HourRate)
        {

        }
        public void CalculateSalary(Employee employee, int HourRate)
        {
            if (HourRate > 70)
            {
                employee.Salary = HourRate;
            }
            else
            {
                employee.Salary = Salary < HourRate ? Salary : HourRate;
            }
        }
        public override void Review()
        {
            Console.WriteLine("freelance employee review: Good performance.");
        }
    }
    public class PartTime : Employee
    {
        int HourRate = 20;

        public PartTime(int Id, string Name, int PhoneNumber, int HourRate, int Salary) : base(Id, Name, PhoneNumber, 0, HourRate)
        {
            this.Salary = Salary; 
            this.HourRate = HourRate;
        }
        public void CalculateSalary(Employee employee, int hoursWorked)
        {
            if (HourRate > 15)
            {
                Salary = hoursWorked * 15;
                Console.WriteLine($"Part-time Employee {employee.Name} worked {hoursWorked} hours at ${employee.HourRate} per hour. Total salary: ${Salary}");


            }
            else
            {
                Salary = hoursWorked * 10;
                Console.WriteLine($"Part-time Employee {employee.Name} worked {hoursWorked} hours at ${employee.HourRate} per hour. Total salary: ${Salary}");
            }
        }
        public override void Review()
        {
            Console.WriteLine("Part-time Employee review: Good performance.");
        }
    }
    public class CompanySystem
    {
        List<Employee> employees = new List<Employee>();

        public void AddEmployee(Employee employee)
        {
            employees.Add(employee);
        }
        public void ShowEmployee()
        {
            foreach (Employee employee in employees)
            {
                Console.WriteLine($"Employee: {employee.Name}, ID: {employee.Id}");
            }
        }
        public void ShowSalaries()
        {
            foreach (Employee employee in employees)
            {
                Console.WriteLine($"Employee: {employee.Name}, Salary: ${employee.Salary}");
            }
        }
        static void Main(string[] args)
        {
            CompanySystem companySystem = new CompanySystem();
            Employee emp1 = new Fulltime(0, "IT", 1, "Alice", 1234567890, "Office", 200);
            Employee emp2 = new Freelance(2, "Bob", 9876543210, 0, 70);
            Employee emp3 = new PartTime(3, "Charlie", 55, 20, 0);
            companySystem.AddEmployee(emp1);
            companySystem.AddEmployee(emp2);
            companySystem.AddEmployee(emp3);

            companySystem.ShowEmployee();
            companySystem.ShowSalaries();

            Fulltime.CalculateSalary();
        }
    }
}