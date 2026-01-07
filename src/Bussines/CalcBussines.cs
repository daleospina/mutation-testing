using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bussines
{
    public class CalcBussines
    {
        public int Add(int value1, int value2)
        {
            int result;
            result = value1 + value2;
            return result;
        }

        public int Substract(int value1, int value2)
        {
            int result;

            if (value1 < value2)
                throw new InvalidOperationException();

            result = value1 - value2;

            return result;
        }

        public int Multiply(int value1, int value2)
        {
            int result;
            result = value1 * value2;
            return result;
        }

        public int Divide(int divider, int dividend)
        {
            int result;

            if (dividend == 0)
                throw new DivideByZeroException();

            result = divider / dividend;

            return result;
        }
    }
}
