using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225490_NguyenThiHuynhTran_Refactory17_IntroduceLocal_Before
{
    class Program
    {
        static void Main(string[] args)
        {
            DateTime today = DateTime.Now;
            DateTime nextDay = today.AddDays(1); // cần thêm nhiều logic nhưng không thể mở rộng DateTime
            Console.WriteLine("Next day: " + nextDay.ToShortDateString());
        }
    }
}
