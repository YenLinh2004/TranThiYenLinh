using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refactory27_EncapsulateCollection_Before
{
    class Course
    {
        // Collection field
        private List<string> students = new List<string>();

        // Getter và Setter trực tiếp → ❌ nguy hiểm
        public List<string> Students
        {
            get { return students; }
            set { students = value; }
        }
    }
}
