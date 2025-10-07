using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DPM225513_BuiThanhNhan_refactoring01_ExtractMethod_After
{
    static class Program
    {
        static string name = "Nguyen Van A";

        static void Main(string[] args)
        {
            printOwing();
            Console.ReadLine();
        }

        static void printOwing()
        {
            printBanner();
            double outstanding = getOutstanding();
            printDetails(outstanding);
        }

        static void printBanner()
        {
            Console.WriteLine("*************************");
            Console.WriteLine("***** Customer Owes *****");
            Console.WriteLine("*************************");
        }

        // ✅ Hàm mới được tách ra
        static void printDetails(double outstanding)
        {
            Console.WriteLine("name: " + name);
            Console.WriteLine("amount: " + outstanding);
        }

        static double getOutstanding()
        {
            return 1200.50;
        }
    }
}
