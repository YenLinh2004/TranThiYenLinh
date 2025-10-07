using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225490_NguyenThiHuynhTran_Refactory10_After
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

        // Bây giờ gọi phương thức từ Account
        public double GetAccountInterest()
        {
            return Account.CalculateInterest();
        }
    }
}
