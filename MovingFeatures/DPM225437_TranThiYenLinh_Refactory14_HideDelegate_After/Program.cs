using DPM225490_NguyenThiHuynhTran_Refactory14_HideDelegate_After;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225490_NguyenThiHuynhTran_Refactory14_HideDelegate_After
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Department dept = new Department("Mr. John");
            Person person = new Person(dept);

            // Client chỉ cần gọi đến Person
            Console.WriteLine("Manager: " + person.GetManager());
        }
    }
}
