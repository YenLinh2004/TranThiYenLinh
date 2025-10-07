using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225437_TranThiYenLinh_Refactory20_Duplicate_After
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== AFTER REFACTORING ===");
            IntervalWindow window = new IntervalWindow("10", "20", "10");

            window.StartField_FocusLost();
            window.EndField_FocusLost();
            window.LengthField_FocusLost();

            Console.ReadLine();
        }
    }
}
