using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225437_TranThiYenLinh_Refactory21_Self_Before
{
    class Program
    {
        static void Main(string[] args)
        {
            Range range = new Range(10, 20);
            Console.WriteLine(range.Includes(15)); // true
            Console.WriteLine(range.Includes(25)); // false
        }
    }
}
