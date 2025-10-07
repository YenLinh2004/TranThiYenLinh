using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225490_NguyenThiHuynhTran_Refactory17_IntroduceLocal_After
{
    class Program
    {
        static void Main(string[] args)
        {
            DateTime today = DateTime.Now;
            DateTimeExtension ext = new DateTimeExtension(today);

            Console.WriteLine("Today: " + today.ToShortDateString());
            Console.WriteLine("Next day: " + ext.NextDay().ToShortDateString());
            Console.WriteLine("Previous day: " + ext.PreviousDay().ToShortDateString());
        }
    }
}
