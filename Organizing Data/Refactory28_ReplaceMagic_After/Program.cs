using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refactory28_ReplaceMagic_After
{
    class Program
    {
        static void Main(string[] args)
        {
            Physics p = new Physics();
            Console.WriteLine("Potential Energy = " + p.PotentialEnergy(5, 10));
        }
    }

}
