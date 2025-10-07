using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225437_TranThiYenLinh_Refactory20_Duplicate_After
{
    class IntervalWindow
    {
        string startField;
        string endField;
        string lengthField;
        Interval interval = new Interval();

        public IntervalWindow(string start, string end, string length)
        {
            startField = start;
            endField = end;
            lengthField = length;
        }

        public void StartField_FocusLost()
        {
            Console.WriteLine("Start field changed.");
            interval.Start = startField;
            interval.CalculateLength();
        }

        public void EndField_FocusLost()
        {
            Console.WriteLine("End field changed.");
            interval.End = endField;
            interval.CalculateLength();
        }

        public void LengthField_FocusLost()
        {
            Console.WriteLine("Length field changed.");
            interval.Length = lengthField;
            interval.CalculateEnd();
        }
    }
}
