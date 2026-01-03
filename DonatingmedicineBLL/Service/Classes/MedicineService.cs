using DonatingmedicineBLL.Service.interfaces;
using DonatingmedicineBLL.Service.ViewModles.MedicineViewModel;
using DonatingmedicineDAL.Entities;
using DonatingmedicineDAL.Reposotories.interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DonatingmedicineBLL.Service.Classes
{
    internal class MedicineService : IMedicineService
    {
        private readonly IUnitOfWork _unitOfWork;

        public MedicineService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> AddMedicine(MedicineViewModel model, int donorId)
        {
            var medicine = new Medicine
            {
                Name = model.Name,
                Category = model.Category,
                Quantity = model.Quantity,
                ExpiryDate = model.ExpiryDate,
                Description = model.Description,
                DonorId = donorId, 
                CreatedAt = DateTime.Now
            };

            await _unitOfWork.GetRepository<Medicine>().Add(medicine);
            return await _unitOfWork.SaveChange() > 0;
        }

        public async Task<bool> AddMedicineAsync(MedicineViewModel model, int donorId)
        {
            var medicine = new Medicine
            {
                Name = model.Name,
                Category = model.Category,
                Quantity = model.Quantity,
                ExpiryDate = model.ExpiryDate,
                Description = model.Description,
                DonorId = donorId, 
                CreatedAt = DateTime.Now
            };

            await _unitOfWork.GetRepository<Medicine>().Add(medicine);
            return await _unitOfWork.SaveChange() > 0;
        }

        public async Task<bool> DeleteMedicineById(int id)
        {
            var medicine = await _unitOfWork.GetRepository<Medicine>().GetById(id);
            if (medicine == null) return false;

            _unitOfWork.GetRepository<Medicine>().Delete(medicine);
            return await _unitOfWork.SaveChange() > 0;
        }

        public async Task<IEnumerable<MedicineItemViewModel>> GetAllAvailableMedicines()
        {
            var medicines = await _unitOfWork.GetRepository<Medicine>().GetAll();

            return medicines.Select(m => new MedicineItemViewModel
            {
                Id = m.Id,
                Name = m.Name,
                Category = m.Category,
                Quantity = m.Quantity,
                ExpiryDate = m.ExpiryDate,
                DonorName = m.Donor?.FullName ?? "Unknown",
                City = m.Donor?.City ?? "N/A"
            }).ToList();
        }


        public async Task<MedicineViewModel?> GetMedicineById(int id)
        {
            var medicine = await _unitOfWork.GetRepository<Medicine>().GetById(id);
            if (medicine == null) return null;

            return new MedicineViewModel
            {
                Id = medicine.Id,
                Name = medicine.Name,
                Category = medicine.Category,
                Quantity = medicine.Quantity,
                ExpiryDate = medicine.ExpiryDate,
                Description = medicine.Description
            };
        }

        public async Task<bool> UpdateMedicine(MedicineViewModel model)
        {
            var existingMedicine = await _unitOfWork.GetRepository<Medicine>().GetById(model.Id);
            if (existingMedicine == null) return false;

            existingMedicine.Name = model.Name;
            existingMedicine.Category = model.Category;
            existingMedicine.Quantity = model.Quantity;
            existingMedicine.ExpiryDate = model.ExpiryDate;
            existingMedicine.Description = model.Description;

            _unitOfWork.GetRepository<Medicine>().Update(existingMedicine);
            return await _unitOfWork.SaveChange() > 0;
        }
    }
}
