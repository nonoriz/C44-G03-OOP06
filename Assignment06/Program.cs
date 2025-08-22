using Assignment06.First_Project;
using Assignment06.Second_Progect;
using Assignment06.Third_project;
using System.Drawing;
using System.Security.Cryptography.X509Certificates;

namespace Assignment06
{
    internal class Program
    {
        #region Q3[3.	Read from the User the Coordinates for 2 points P1, P2 (Check the input using try Pares, Parse, Convert)]
        public static void UserInput()
        {
            Point3D p1 = new Point3D();
            Point3D p2 = new Point3D();

            int X, Y, Z;
            bool isParsed;
            Console.WriteLine("enter the coordinate for the first point");
            do
            {
                Console.Write("enter X coordinates");
                isParsed = int.TryParse(Console.ReadLine(), out X);
            } while (!isParsed);
            p1.x = X;
            do
            {
                Console.Write("enter the y coordinate:");
                isParsed = int.TryParse(Console.ReadLine(), out Y);
            } while (!isParsed);
            p1.y = Y;
            do
            {
                Console.Write("enter the z coordinate:");
                isParsed = int.TryParse(Console.ReadLine(), out Z);
            } while (!isParsed);
            p1.z = Z;


            Console.WriteLine("enter the coordinate for the second point");
            do
            {
                Console.Write("enter X coordinates");
                isParsed = int.TryParse(Console.ReadLine(), out X);
            } while (!isParsed);
            p2.x = X;
            do
            {
                Console.Write("enter the y coordinate:");
                isParsed = int.TryParse(Console.ReadLine(), out Y);
            } while (!isParsed);
            p2.y = Y;
            do
            {
                Console.Write("enter the z coordinate:");
                isParsed = int.TryParse(Console.ReadLine(), out Z);
            } while (!isParsed);
            p2.z = Z;


            #region Q4 [Try to use ==]
            Console.Write("Does P1==P2: ");
            Console.WriteLine(p1 == p2 ? "Yes" : "No");

            #endregion

        }
        #endregion

        static void Main(string[] args)
        {
            //UserInput();
            #region Q5 [5.	Define an array of points and sort this array based on X & Y coordinates.]
            Point3D[] points = {
                new Point3D(10,5,3),
                new Point3D(3,2,1),
                new Point3D(3,3,5),
                new Point3D(7,1,1),
                new Point3D(11,2,4),
                new Point3D(1,8,3)
            };

            Array.Sort(points);

            foreach (Point3D point in points)
            {
                Console.WriteLine(point);
            }

            #endregion

            #region SecondProject
            //int x = 2, y = 5;
            //Console.WriteLine(Maths.Add(x, y));
            //Console.WriteLine(Maths.Subtract(x, y));
            //Console.WriteLine(Maths.Multiply(x, y));
            //Console.WriteLine(Maths.Divide(x, y)); 
            #endregion

            #region ThirdProject
            //Console.WriteLine("enter user type (Regular, Premium, or Guest)");
            //string userType = Console.ReadLine();

            //User user;
            //if(userType == "regular" || userType=="Regular")
            //{
            //    user = new RegularUser();
            //}
            //else if (userType == "premium" || userType=="Premium")
            //{
            //    user = new PremiumUser();
            //}
            //else if (userType == "guest" || userType=="Guest")
            //{
            //    user = new GuestUser();
            //}
            //else
            //{      
            //    Console.WriteLine("Invalid user type. Defaulting to Guest.");
            //    user = new GuestUser();
            //}

            //Console.Write("enter product price : ");
            //decimal price = Convert.ToDecimal(Console.ReadLine());
            //Console.Write("enter product quantity : ");
            //int quantity = Convert.ToInt32(Console.ReadLine());

            //Discount discount=user.GetDiscount();

            //decimal discountAmount = discount.CalculateDiscount(price, quantity);
            //decimal totalPrice = (price * quantity) - discountAmount;
            //Console.WriteLine($"Total Price after discount: {totalPrice}");
            //Console.WriteLine($"Discount Applied: {discountAmount}");



            #endregion



        }
    }
}
