using Demo06.Abstraction;
using Demo06.partial;
using Demo06.Sealed;
using Demo06.Static;

namespace Demo06
{
    internal class Program
    {
        static void ProcessShape(Shape shape)
        {
            if (shape is not null)
            {
                Console.WriteLine($"Area: {shape.CalcArea()}");
                Console.WriteLine($"Perimeter: {shape.perimeter}");
            }
        }

        static void Main(string[] args)
        {
            #region Abstraction
            //Shape shape = new Shape(); //invalid
            //we can not craete an instance of an abstract class
            //but we can create a reference of an abstract class refer to an object
            //from class that inherit and implement the abstract class

            //Shape shapeRef = new Rectangle();

            //Rectangle rectangle = new Rectangle() { Dim01=10,Dim02=20};
            //ProcessShape(rectangle);
            //Console.WriteLine($"Rectangle Area: {rectangle.CalcArea()}");
            //Console.WriteLine($"Rectangle Perimeter: {rectangle.perimeter}");

            //Squere squere = new Squere(10);
            //Console.WriteLine($"Squere Area: {squere.CalcArea()}");
            //Console.WriteLine($"Squere Perimeter: {squere.perimeter}");

            //Circle circle = new Circle(10);
            //Console.WriteLine($"Circle Area: {circle.CalcArea()}");
            //Console.WriteLine($"Circle Perimeter: {circle.perimeter}");
            #endregion

            #region Static
            //Utility u01 = new Utility(1, 2);
            ////Console.WriteLine($"Meter to Cm: {u01.MeterToCm(1.2)}");
            //Console.WriteLine($"circle area : {u01.CalculateCircleArea(10)}");
            //u01.x = 10;
            //u01.y = 20;

            ////Console.WriteLine($"after change value of x and y");
            ////Console.WriteLine($"Meter to Cm: {u01.MeterToCm(1.2)}");
            //////the result of calling method [MeterToCm] doesn't change by changing object state [x,y]


            //Utility utility = new Utility(100, 200);
            //Console.WriteLine("different object");
            //Console.WriteLine($"Meter to Cm: {utility.MeterToCm(2.5)}");
            ////the result of calling method [MeterToCm] will not differ when you call it from different object

            //Console.WriteLine(Utility.MeterToCm(2));

            #endregion

            #region Sealed
            //Parent parent = new Parent();
            //parent.salary = 100000;
            //Console.WriteLine($"Parent Salary: {parent.salary}");
            //parent.myFun();

            //Child child = new Child();
            //child.salary = 100000;
            //Console.WriteLine($"Child Salary: {child.salary}");
            //child.myFun();

            //GrandChild grandChild = new GrandChild();
            //grandChild.salary = 100000;
            //Console.WriteLine($"GrandChild Salary: {grandChild.salary}");
            //grandChild.myFun();

            //Parent parentRef=new GrandChild();
            //parentRef.salary = 100000;
            //Console.WriteLine($"ParentRef Salary: {parentRef.salary}");
            //parentRef.myFun(); 
            #endregion

            #region Partial
            //Employee emp = new Employee() { id = 1, Name = "ali", Age = 30 };
            //emp.print(); 
            #endregion





        }

    }
}
