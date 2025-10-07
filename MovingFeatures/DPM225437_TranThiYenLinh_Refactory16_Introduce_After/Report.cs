using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225490_NguyenThiHuynhTran_Refactory16_Introduce_After
{
    class Report
    {
        private DateTime previousEnd = DateTime.Now;

        public void SendReport()
        {
            DateTime nextDay = NextDay(previousEnd);
            Console.WriteLine("Next day: " + nextDay.ToShortDateString());
        }

        // Đây là phương thức "Foreign Method"
        private static DateTime NextDay(DateTime date)
        {
            return date.AddDays(1);
        }
    }
}
