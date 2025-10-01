using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    public class Employee
    {
        private double salary;
        public double Salary {

            get { 
              return salary;
            }

            set
            {
                if (salary <= 0)
                {
                    Console.WriteLine("must not be negative.");
                }
                salary = value;
            }
        }
        public void IncreaseSalary(double amount) { 
            
            if(amount > 0)
            {
                Salary += amount;
            }
            Console.WriteLine("Error: Increase amount must be positive.");

        }
        public double AnnualSalary()=> salary * 12; 

        public double ApplyBonus(double percentage) {
            return Salary + (Salary * percentage / 100);
        }

        public void DisplayEmployee()
        {
            Console.WriteLine($"salary = {Salary}");
            Console.WriteLine($"AnnualSalary = {AnnualSalary()}");
        }

        private string[] skills = new string[7];
        public string this[int index]
        {
            get => skills[index];
            set => skills[index] = value;
        }
        }
    }
