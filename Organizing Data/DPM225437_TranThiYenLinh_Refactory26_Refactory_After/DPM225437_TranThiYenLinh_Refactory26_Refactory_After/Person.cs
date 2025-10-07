using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225437_TranThiYenLinh_Refactory26_Refactory_After
{
    class Person
    {
        private string name; // Bao gói thành private

        public string GetName()
        {
            return name;
        }

        public void SetName(string value)
        {
            // Có thể thêm logic kiểm tra dữ liệu ở đây
            name = value;
        }
    }
}
