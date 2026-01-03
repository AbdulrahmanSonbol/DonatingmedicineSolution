using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DonatingmedicineBLL.Service.ViewModles.DonationRequestViewModel
{
    public class DonationRequestItemViewModel
    {
        
        public int Id { get; set; }

        public string MedicineName { get; set; } = string.Empty;

        public string RecipientName { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; }

        public string Status { get; set; } = string.Empty;

    }
}
