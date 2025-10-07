using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225490_NguyenThiHuynhTran_Refactory16_Introduce_Before
{
    class Report
    {
        private DateTime previousEnd = DateTime.Now;

        public void SendReport()
        {
            // Cần lấy ngày kế tiếp
            DateTime nextDay = previousEnd.AddDays(1);

            Console.WriteLine("Next day: " + nextDay.ToShortDateString());
        }
    }
}
