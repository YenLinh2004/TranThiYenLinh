using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225490_NguyenThiHuynhTran_Refactory15_RemoveMiddle_After
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Department dept = new Department("Mr. John");
            Person person = new Person(dept);

            // Client gọi trực tiếp đến Department
            Console.WriteLine("Manager: " + person.GetDepartment().GetManager());
        }
    }
}