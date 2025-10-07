using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225490_NguyenThiHuynhTran_Refactory10_Before
{
    public class Program
    {
        public static void Main()
        {
            Account acc = new Account(1000, 0.05);
            Customer cus = new Customer("Tran", acc);

            Console.WriteLine("Account Interest: " + cus.GetAccountInterest());
        }
    }
}
