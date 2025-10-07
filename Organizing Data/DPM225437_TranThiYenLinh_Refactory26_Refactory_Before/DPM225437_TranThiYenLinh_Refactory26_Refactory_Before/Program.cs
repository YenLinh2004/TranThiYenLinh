using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225437_TranThiYenLinh_Refactory26_Refactory_Before
{
    class Program
    {
        static void Main(string[] args)
        {
            Person p = new Person();
            p.name = "Nguyen Van A"; // Truy cập trực tiếp field
            Console.WriteLine(p.name);
        }
    }
}
