using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DonatingmedicineBLL.Service.ViewModles.UserViewModel
{
    internal class UserDonationHistoryViewModel
    {
        public int RequestId { get; set; }
        public string MedicineName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public DateTime RequestDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public string DonorContact { get; set; } = string.Empty;

    }
}
