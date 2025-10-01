using ClassLibrary1;

namespace Assignment02_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Q (1)
            /* Person[] person = new Person[3];

             person[0] = new Person { Name = "Ali", Age = 20 };
             person[1] = new Person { Name = "Sara", Age = 25 };
             person[2] = new Person { Name = "Omar", Age = 30 };

             foreach (Person p in person)
             {
                 Console.WriteLine($"Name : {p.Name}, Age : {p.Age}");
             }
            

            //Q (2)
            Point point1 = new Point();
            Console.WriteLine("enter the coordinates of the first point : ");
            point1.X = Convert.ToDouble(Console.ReadLine());
            point1.Y = Convert.ToDouble(Console.ReadLine());

            Point point2 = new Point();
            Console.WriteLine("enter the coordinates of the second point : ");
            point2.X = Convert.ToDouble(Console.ReadLine());
            point2.Y = Convert.ToDouble(Console.ReadLine());

            double distance = Math.Sqrt(
                     Math.Pow(point2.X - point1.X, 2) +
                     Math.Pow(point2.Y - point1.Y, 2));

            Console.WriteLine($"distance = {distance}");
            

            //Q (3)
            Console.WriteLine("Enter name and age of 3 Persons : ");
            Person[] people = new Person[3];
            for(int i=0; i < people.Length; i++)
            {
                Console.WriteLine($"Enter name of person {i + 1}:");
                 string? name = Console.ReadLine();
                Console.WriteLine($"Enter age of person {i + 1}:");
                int age = Convert.ToInt32(Console.ReadLine());

                people[i] = new Person { Name = name! ,Age =age};

            }

            Person oldest = people[0];
            for(int i =0; i < people.Length; i++)
            {
                if (people[i].Age > oldest.Age)
                {
                    oldest = people[i];
                }
            }

            Console.WriteLine($"Oldest person: {oldest.Name}, Age: {oldest.Age}");
            //Q (4)

            Rectangle rectangle = new Rectangle();
            rectangle.Width = 10;
            rectangle.Heigh = 5;
            rectangle.DisplayInfo();

            rectangle.Width = -3;
            rectangle.Heigh = 8;
            rectangle.DisplayInfo();
            

            //Q (5)
            BankAccount account1 = new BankAccount();
            account1.Deposit(500);
            account1[0] = 1000;
            Console.WriteLine(account1[0]);
            

            //Q (6)
            Student student = new Student
            {
                Name = "Sara",
                Age = 20
            };

            student[0] = 90;
            student[1] = 85;

            Console.WriteLine(student[0]); 

            student.DisplayStudent();
            

            //Q (7)
            Employee emp = new Employee();
            emp[0] = "C#";
            emp[1] = "SQL";
            emp.Salary = 10000;
            emp.IncreaseSalary (1000);
            emp.AnnualSalary();
            Console.WriteLine(emp[1]);
            emp.DisplayEmployee();
            

            //Q (8)
            Car car = new Car();
            car.UpdateYear(1995);
            car.Brand = "Honda";


            car.DisplayCar();
            */

            //Q (9)
            





        }
    }
}
