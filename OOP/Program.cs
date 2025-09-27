namespace OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
            Person person1 = new Person( "Aldo", 30, "Ally",null,new DateTime(1993,1,1));
            Person person2 = new Person("Aldo2", 31, "Ally", null, new DateTime(1993, 1, 1));
            Person person3 = new Person("Aldo3", 33, "Ally", null, new DateTime(1993, 1, 1));
            Person person4 = new Person("Aldo4", 34, "Ally", null, new DateTime(1993, 1, 1));
            Person person5 = new Person("Aldo5", 35, "Ally", null, new DateTime(1993, 1, 1));

            person1.Introduce();
            person2.Introduce();
            person3.Introduce();
            person4.Introduce();
            person5.Introduce();*/

            Employee employee1 = new Employee("Aldo Colin", 21, "Caldo", null, new DateTime(2004, 1, 1), "Microsoft", 1000);
            employee1.Introduce();

        }
    }
    public class Person
    {
        //auto-implemented property
        public string Name { get; set; } = string.Empty;

        //full property
        private int _age;
        public int Age
        {
            get { return _age; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Age cannot be negative");
                _age = value;
            }

        }
        //property with default value
        public string Nikename { get; set; } = "no Nikename";

        //nullable property
        public int? Couple { get; set; }

        //read-only property
        public DateTime BirthDate = DateTime.Now;


        // Static property 
        public static int Population { get; private set; } = 0;

        //cosntructor
        public Person()
        {
            if(this.Name.Length==0)
            this.Name = "desconocido";
            Population++;
        }

        public Person(string name, int age, string nikename, int? couple, DateTime birthDate): this()
        {
            Name = name;
            Age = age;
            Nikename = nikename;
            Couple = couple;
            BirthDate = birthDate;
        }

        public virtual void Introduce()
        {
            Console.WriteLine($"hello my name is {Name} and i am {Age} years old");
        }

    }

    //herencia 
    public class  Employee: Person 
    {
        public string Company { get; set; } = "no company";

        //validacion para que el salario no sea menor al minimo
        
        public decimal _salary { get; set; } = 0;

        public decimal Salary
        {
            get { return _salary; }
            set
            {
                if (value < 300)
                    throw new ArgumentException("Salary cannot be minimun");
                _salary = value;
            }
        }


        public Employee(string name, int age, string nikename, int? couple, DateTime birthDate, string company, decimal salary) 
            : base(name, age, nikename, couple, birthDate)
        {
            Company = company;
            _salary = salary;
        }
        public override void Introduce()
        {
            base.Introduce();
            Console.WriteLine($"I work at {Company} and my salary is {Salary:c}");
        }
    }

}

