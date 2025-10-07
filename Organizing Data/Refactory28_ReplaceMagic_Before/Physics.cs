using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refactory28_ReplaceMagic_Before
{
    class Physics
    {
        public double PotentialEnergy(double mass, double height)
        {
            // Magic number 9.81 (ý nghĩa: gia tốc trọng trường)
            return mass * height * 9.81;
        }
    }
}
