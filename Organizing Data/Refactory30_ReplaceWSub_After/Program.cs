using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refactory30_ReplaceWSub_After
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee e1 = Employee.Create("Engineer");
            Employee e2 = Employee.Create("Manager");

            Console.WriteLine("Engineer salary: " + e1.GetSalary());
            Console.WriteLine("Manager salary: " + e2.GetSalary());
        }
    }
}
