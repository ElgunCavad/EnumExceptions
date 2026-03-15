using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnumExceptions.Helpers
{
    public class PriceMustBeGreaterThanZeroException : Exception
    {
        public PriceMustBeGreaterThanZeroException() : base("Price 0-dan boyuk olmalidir.")
        {

        }
    }
}
