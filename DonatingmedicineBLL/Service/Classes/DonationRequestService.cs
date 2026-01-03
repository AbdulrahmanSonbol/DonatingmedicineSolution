using DonatingmedicineBLL.Service.interfaces;
using DonatingmedicineBLL.Service.ViewModles.DonationRequestViewModel;
using DonatingmedicineDAL.Entities;
using DonatingmedicineDAL.Entities.Enums;
using DonatingmedicineDAL.Reposotories.interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DonatingmedicineBLL.Service.Classes
{
    public class DonationRequestService(IUnitOfWork unitOfWork) : IDonationRequestService
    {
        private readonly IUnitOfWork unitOfWork = unitOfWork;

        public async Task<bool> HandleRequestStatus(int requestId, bool approve)
        {
            var requestRepo = unitOfWork.GetRepository<DonationRequest>();
            var medicineRepo = unitOfWork.GetRepository<Medicine>();

            var request = await requestRepo.GetById(requestId);
            if (request == null) return false;

            if (approve)
            {
                var medicine = await medicineRepo.GetById(request.MedicineId);
               
                if (medicine != null && medicine.Quantity > 0)
                {
                    medicine.Quantity -= 1; 
                    request.Status = DonationStatus.Approved;
                    medicineRepo.Update(medicine);
                }
                else return false;
            }
            else
            {
                request.Status = DonationStatus.Rejected;
            }

            requestRepo.Update(request);
            return await unitOfWork.SaveChange() > 0;
        }
        
        public async Task<bool> CreateRequest(DonationRequestViewModel model, int recipientId)
        {
            var request = new DonationRequest
            {
                MedicineId = model.MedicineId,
                UserId = recipientId, 
                Notes = model.Notes,
                Status = DonationStatus.Pending, 
                CreatedAt = DateTime.Now
            };

            await unitOfWork.GetRepository<DonationRequest>().Add(request);
            return await unitOfWork.SaveChange() > 0;
        }

        public async Task<IEnumerable<DonationRequestItemViewModel>> GetPendingRequestsForDonor(int donorId)
        {
            var allRequests = await unitOfWork.GetRepository<DonationRequest>().GetAll();

            return allRequests
                .Where(r => r.Medicine.DonorId == donorId && r.Status == DonationStatus.Pending)
                .Select(r => new DonationRequestItemViewModel
                {
                    Id = r.Id,
                    MedicineName = r.Medicine.Name,
                    RecipientName = r.User.FullName, 
                    Notes = r.Notes,
                    CreatedAt = r.CreatedAt,
                    Status = r.Status.ToString()

                }).ToList();
        }
    }
}
