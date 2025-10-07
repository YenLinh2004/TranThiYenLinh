using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DPM225513_BuiThanhNhan_refactoring01_ExtractMethod_Before
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            PrintOwing("Nguyen Van A", 10000);
        }

        static void PrintOwing(string name, double amount)
        {
            Console.WriteLine("************************");
            Console.WriteLine("*****Customer Owes******");
            Console.WriteLine("************************");
            Console.WriteLine("Name: " +name);
            Console.WriteLine("Amount: " +amount);
        }
    }
}
