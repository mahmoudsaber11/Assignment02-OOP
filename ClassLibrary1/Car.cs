using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    public class Car
    {
        public string Brand { get; set; } = "Toyota";
        public int Year { get; set; }



        public void UpdateYear(int year)
        {
            if(year < 1886)
            {
                Console.WriteLine("Year must be ≥ 1886.");
            }
            else
            {
                Year = year;
            }
        }
        public int CarAge()
        {
            return DateTime.Now.Year - Year;
        }
        public bool IsClassic()
        {
            return CarAge() > 25;
        }
        public void DisplayCar()
        {
            Console.WriteLine($"Brand: {Brand}");
            Console.WriteLine($"Year: {Year}");
            Console.WriteLine($"Age: {CarAge()} years");
            Console.WriteLine($"Classic: {(IsClassic() ? "Yes" : "No")}");
        }

    }
}
