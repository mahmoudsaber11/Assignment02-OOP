using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    public struct Rectangle
    {
        double width;
        double heigh;

        public double Width
        {
            get { return width; }
            set { 
                if(value < 0)
                {
                    Console.WriteLine("Width cannot be negative");
                    return;
                }
                else
                width = value;
            }
        }
        public double Heigh
        {
            get { return heigh; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Width cannot be negative");
                    return;
                }
                else
                    heigh = value;
            }
        }

        public double Area
        {
            get
            {
                return width * heigh;
            }
        }
        public void DisplayInfo()
        {
            Console.WriteLine($"Width: {Width} , Height : {Heigh}, Area : {Area}");
     
        }


    }
}
