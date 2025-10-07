using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225437_TranThiYenLinh_Refactory26_Refactory_After
{
    class Program
    {
        static void Main(string[] args)
        {
            Person p = new Person();
            p.SetName("Nguyen Van A");     // dùng setter
            Console.WriteLine(p.GetName()); 
        }
    }
}
