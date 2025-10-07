using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225490_NguyenThiHuynhTran_Refactory10_Before
{
    public class Customer
    {
        public string Name { get; set; }
        public Account Account { get; set; }

        public Customer(string name, Account account)
        {
            Name = name;
            Account = account;
        }

        // Phương thức này dùng dữ liệu của Account rất nhiều
        public double GetAccountInterest()
        {
            return Account.Balance * Account.InterestRate;
        }
    }
}
