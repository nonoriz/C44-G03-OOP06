using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo06.Sealed
{
    internal class Parent
    {
        public virtual int salary
        {
            get { return salary; }
            set { salary = value + 1000; }
        }
        public virtual void myFun()
        {
            Console.WriteLine("i am Parent ");
        }

    }

    class Child : Parent
    {
        public sealed override void myFun()
        {
            Console.WriteLine("i am Child");
        }
        public sealed override int salary
        {
            get { return base.salary; }
            set { base.salary = value + 2000; }
        }
    }

    class GrandChild : Child
    {
        //can't be oveeriden 
        //public override void myFun() //invalid
        //{
        //    Console.WriteLine("i am GrandChild");
        //}
        //public override int salary
        //{
        //    get { return base.salary; }
        //    set { base.salary = value + 3000; }
        //}

    }
}
