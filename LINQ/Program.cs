namespace LINQ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            //linq sintaxis
            var evenNumbersQuery = from num in numbers
                                   where num % 2 == 0
                                   select num;

            Console.WriteLine("even numbres query syntax");
            foreach (int num in evenNumbersQuery)
            {
                Console.WriteLine(num);
            }

            //LINQ metodos

            var evenNumbersmethod = numbers.Where(num => num % 2 == 0);

            Console.WriteLine("evenNumbersmethod");

            foreach(int num in evenNumbersmethod)
            {
                Console.WriteLine(num);
            }




            List<Student> students = new List<Student>
            {
                new Student("Aldo", 12),
                new Student("iorch", 13),
                new Student("Kevin", 14),
                new Student("Juan Daniel", 15),
                new Student("Monse", 16),

            };

            var orderedStudents = students.OrderBy(s => s.Name).ThenBy(s => s.Age).ToList();
            var orderedStudentsDescs = students.OrderByDescending(s => s.Name).ThenByDescending(s => s.Age).ToList();
            var groupedStudentd = students.GroupBy(s => s.Age).ToList();

            Console.WriteLine("Students grouped by age");

            foreach(var group in groupedStudentd)
            {
                Console.WriteLine($"Age group: {group.Key}");
                foreach(var student in group)
                {
                    Console.WriteLine($"- {student.Name}, Age {student.Age}");                }
            }

        }
    }
    public class Student
    {
        public int Age { get; set; }

        public String Name { get; set; }
        public Student(string name, int age)
        {
            Age = age;
            Name = name;
        }
    }
}
