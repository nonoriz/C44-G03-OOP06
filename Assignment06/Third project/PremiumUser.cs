using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment06.Third_project
{
    internal class PremiumUser: User
    {
        public override Discount GetDiscount()
        {
            return new FlatDiscount { Amount=100};
        }
   
    }
}
