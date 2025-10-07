using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refactory29_ReplaceWClass_Before
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee e1 = new Employee("Alice", 0);
            Employee e2 = new Employee("Bob", 1);

            e1.Display();
            e2.Display();
        }
    }
}
