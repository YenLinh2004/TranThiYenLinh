using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225490_NguyenThiHuynhTran_Refactory17_IntroduceLocal_After
{
    class DateTimeExtension
    {
        private DateTime date;

        public DateTimeExtension(DateTime date)
        {
            this.date = date;
        }

        // Phương thức mở rộng: trả về ngày kế tiếp
        public DateTime NextDay()
        {
            return date.AddDays(1);
        }

        // Có thể thêm nhiều hàm mở rộng khác nữa
        public DateTime PreviousDay()
        {
            return date.AddDays(-1);
        }
    }
}
