using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225437_TranThiYenLinh_Refactory20_Duplicate_After
{
    class Interval
    {
        public string Start { get; set; }
        public string End { get; set; }
        public string Length { get; set; }

        public void CalculateLength()
        {
            Console.WriteLine("Calculating length inside Interval...");
        }

        public void CalculateEnd()
        {
            Console.WriteLine("Calculating end inside Interval...");
        }
    }
}
