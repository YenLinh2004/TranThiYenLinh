using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225437_TranThiYenLinh_Refactory20_Duplicate_Before
{
    class IntervalWindow
    {
        string startField;
        string endField;
        string lengthField;

        public IntervalWindow(string start, string end, string length)
        {
            startField = start;
            endField = end;
            lengthField = length;
        }

        public void StartField_FocusLost()
        {
            Console.WriteLine("Start field changed.");
            calculateLength();
        }

        public void EndField_FocusLost()
        {
            Console.WriteLine("End field changed.");
            calculateLength();
        }

        public void LengthField_FocusLost()
        {
            Console.WriteLine("Length field changed.");
            calculateEnd();
        }

        void calculateLength()
        {
            Console.WriteLine("Calculating length...");
            // Giả lập tính toán
        }

        void calculateEnd()
        {
            Console.WriteLine("Calculating end...");
            // Giả lập tính toán
        }
    }
}
