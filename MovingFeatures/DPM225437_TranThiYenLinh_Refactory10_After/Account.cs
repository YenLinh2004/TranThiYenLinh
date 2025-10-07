using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225490_NguyenThiHuynhTran_Refactory10_After
{
    public class Account
    {
        public double Balance { get; set; }
        public double InterestRate { get; set; }

        public Account(double balance, double interestRate)
        {
            Balance = balance;
            InterestRate = interestRate;
        }

        // Phương thức đã được chuyển sang đây
        public double CalculateInterest()
        {
            return Balance * InterestRate;
        }
    }

}
