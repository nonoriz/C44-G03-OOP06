using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment06.First_Project
{
    internal class Point3D:ICloneable
    {
        #region Q1 [1.	Define 3D Point Class and the basic Constructors (use chaining in constructors).]
        public int x { get; set; }

        public int y { get; set; }
        public int z { get; set; }

        public Point3D()
        {

            x = 0;
            y = 0;
            z = 0;
        }

        public Point3D(int x, int y, int z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }

        public Point3D(int x, int y) : this(x, y, 0) { }

        #endregion

        #region Q2[2.	Override the ToString Function to produce this output:]
        public override string ToString()
        {
            return $"Point Coordinates : ({x}, {y}, {z})";
        }

        public object Clone()
        {
            return new Point3D()
            {
                x = this.x,
                y=this.y,
                z = this.z
            };
        }
        #endregion

        #region Q4 [	Try to use  ==]
        public static bool operator ==(Point3D left, Point3D right)
        {
            if (left.x == right.x)
                if (left.y == right.y)
                    return left.z == right.z;
            return false;
        }

        public static bool operator !=(Point3D left, Point3D right)
        {
            if (left.x != right.x)
                if (left.y != right.y)
                    return left.z != right.z;
            return false;
        } 
        #endregion


    }
}
