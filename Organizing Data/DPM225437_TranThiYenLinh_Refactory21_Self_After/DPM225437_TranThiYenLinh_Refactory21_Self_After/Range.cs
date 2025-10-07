using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225437_TranThiYenLinh_Refactory21_Self_After
{
    class Range
    {
        private int low, high;

        public Range(int low, int high)
        {
            this.low = low;
            this.high = high;
        }

        public bool Includes(int arg)
        {
            return arg >= GetLow() && arg <= GetHigh();
        }

        public int GetLow()
        {
            return low;
        }

        public int GetHigh()
        {
            return high;
        }
    }
}
