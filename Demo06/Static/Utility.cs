using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo06.Static
{
    internal class Utility
    {
        public Utility(int x, int y)
        {
            this.x = x;
            this.y = y;
        }

        public int x { get; set; }
        public  int y { get; set; }

        static Utility()
        {
            //used to initialize static feilds
            Console.WriteLine("Static Constructor");
            pi = 3.14;//valid [static readonly attribute]
        }
        //class member field - static field
        private static readonly double pi = 3.14;
        //class member property - static property
        //must be deal with static field or constant only

        public static  double Pi
        {
            get { return pi; }
            //set { pi = value; } invalid
        }

        //class member method - static method
        public  static double MeterToCm(double value)
        { 
          return value * 100;
        }

        public static double CalculateCircleArea(double radius)
        {
         return pi * radius * radius; //can't use pi [non-static member]
           // return Math.PI * radius * radius;
        }


    }
}
