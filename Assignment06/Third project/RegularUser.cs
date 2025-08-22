using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment06.Third_project
{
    internal class RegularUser: User
    {
        public override Discount GetDiscount()
        {
            return new PercentageDiscount { Percentage = 5 };
        }

    }
}
