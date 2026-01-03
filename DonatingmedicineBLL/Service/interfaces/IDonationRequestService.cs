using DonatingmedicineBLL.Service.ViewModles.DonationRequestViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DonatingmedicineBLL.Service.interfaces
{
    internal interface IDonationRequestService
    {
        // 1. A recipient requests a medicine using a specialized ViewModel
        Task<bool> CreateRequest(DonationRequestViewModel model, int recipientId);

        // 2. Donor views all pending requests for their donated medicines
        Task<IEnumerable<DonationRequestItemViewModel>> GetPendingRequestsForDonor(int donorId);

        // 3. Donor takes action on a request (Approve or Reject)
        Task<bool> HandleRequestStatus(int requestId, bool approve);

    }
}
