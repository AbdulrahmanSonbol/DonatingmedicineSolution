using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DonatingmedicineDAL.Entities.Enums
{
    public enum DonationStatus
    {
        // حالة الطلب 

        Pending,  // قيد الانتظار
        Approved, // تم الموافقة
        Rejected  // مرفوض

    }
}
