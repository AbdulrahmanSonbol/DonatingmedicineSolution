using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace DonatingmedicineBLL.Service.ViewModles.DonationRequestViewModel
{
    public class DonationRequestViewModel
    {
        [Required]
        public int MedicineId { get; set; } 

        [Required(ErrorMessage = "Please specify the quantity you need")]
        [Range(1, 100, ErrorMessage = "Invalid quantity")]
        public int RequestedQuantity { get; set; }

        [Required(ErrorMessage = "Please provide a reason or medical case")]
        public string Notes { get; set; } = string.Empty;
    }
}
