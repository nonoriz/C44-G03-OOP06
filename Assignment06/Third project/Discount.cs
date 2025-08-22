using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment06.Third_project
{
    internal abstract class Discount
    {
        public abstract decimal CalculateDiscount(decimal price, int quantity);
        public string? Name { get; set; }
    }
}
