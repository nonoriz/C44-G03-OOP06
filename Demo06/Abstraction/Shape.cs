using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo06.Abstraction
{
    //Abstract class : is a container for common code for other classes
    //common code => [fully implemented members = Abstracted method]

    internal abstract class Shape
    {
        public decimal Dim01 { get; set; }

        public decimal Dim02 { get; set; }

        public abstract decimal CalcArea();
        public abstract decimal perimeter { get; }
    }

    abstract class RecBase : Shape
    {
        public override decimal CalcArea()
        {
            return Dim01 * Dim02;
        }
    }

    //cocrete class: fully implemented class
    internal class Rectangle : RecBase
    {
        public override decimal CalcArea()
        {
            return Dim01 * Dim02;
        }
        public override decimal perimeter { get => Dim01 * Dim02 * 2; }
    }
    class Squere : RecBase

    {

        public Squere(decimal dim01)
        {
            Dim01 = dim01;
            Dim02 = dim01; // A square has equal dimensions
        }
        public override decimal CalcArea()
        {
            return Dim01 * Dim01;
        }
        public override decimal perimeter { get => Dim01 * 4; }
    }

    class Circle : Shape
    {
        public Circle(decimal radius)
        {
            Dim01 = Dim02 = radius; // Assuming Dim01 is the radius
                                    // Not used for circle, but required by the base class
        }
        public override decimal CalcArea()
        {
            return (decimal)Math.PI * Dim01 * Dim01; // Area = πr²
        }
        public override decimal perimeter { get => 2 * (decimal)Math.PI * Dim01; } // Circumference = 2πr
    }
}
