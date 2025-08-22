using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment06.Third_project
{
    internal class PercentageDiscount:Discount
    {
        public decimal Percentage { get; set; }
        public override decimal CalculateDiscount(decimal price, int quantity)
        {
            return price * quantity * (Percentage / 100);
        }

        
    }
}
