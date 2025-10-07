using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225437_TranThiYenLinh_Refactory23_ReplaceArray_After
{
    class Performance
    {
        private string name;
        private string wins;

        public string GetName()
        {
            return name;
        }

        public void SetName(string name)
        {
            this.name = name;
        }

        public string GetWins()
        {
            return wins;
        }

        public void SetWins(string wins)
        {
            this.wins = wins;
        }

        public void PrintInfo()
        {
            Console.WriteLine("Team: " + name);
            Console.WriteLine("Wins: " + wins);
        }
    }
}
