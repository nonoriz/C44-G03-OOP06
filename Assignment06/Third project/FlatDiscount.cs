using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace Assignment06.Third_project
{
    internal class FlatDiscount : Discount
    {
        public decimal Amount { get; set; }
        public override decimal CalculateDiscount(decimal price, int quantity)
        {
           return Amount*Math.Min(quantity, 1);
        }
    }
}
