using DonatingmedicineBLL.Service.ViewModles.MedicineViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DonatingmedicineBLL.Service.interfaces
{
    public interface IMedicineService
    {
        // Get all medicines available for donation
        Task<IEnumerable<MedicineItemViewModel>> GetAllAvailableMedicines();

        // Get details of a specific medicine by its ID
        Task<MedicineViewModel?> GetMedicineById(int id);

        // Add a new medicine for donation
        Task<bool> AddMedicine(MedicineViewModel model, int donorId);

        // Update existing medicine information
        Task<bool> UpdateMedicine(MedicineViewModel model);

        // Delete a medicine from the system by ID
        Task<bool> DeleteMedicineById(int id);

    }
}
