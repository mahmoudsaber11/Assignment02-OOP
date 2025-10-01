using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    public class Student
    {
        public required string Name { get; init; }

        private int age;

        public int Age {
            get => age;
            init
            {
               if(value >=0)
                    age = value;
               else
                    throw new ArgumentException("Age must be ≥ 0");
            }
        }
        public bool IsAdult()
        {
            if(Age >= 18)
            {
                return true;
            }

            return false;
        }
        private int[] grades = new int[5];

        public int this[int index]
        {
            get => grades[index];
            set => grades[index] = value;
        }



        public int YearsUntilGraduation(int graduationAge = 22)
        {
            return age <= graduationAge ? graduationAge - age : 0;
        }

        public void DisplayStudent()
        {
            Console.WriteLine($"Name : {Name} , Age : {Age}");
            Console.WriteLine($"IsAdult : {IsAdult()}");
            Console.WriteLine($"YearsUntilGraduation : {YearsUntilGraduation()}");
            Console.WriteLine("Grades:");
            for (int i = 0; i < grades.Length; i++)
            {
                Console.WriteLine($"  Grade[{i}] = {grades[i]}");
            }

        }
    }
}
