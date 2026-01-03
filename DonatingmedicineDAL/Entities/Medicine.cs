using DonatingmedicineDAL.Entities.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DonatingmedicineDAL.Entities
{
    public class Medicine : BaseEntity
    {

        #region Attribute

        [Required(ErrorMessage = "Medicine name is required")]
        [MinLength(2)]
        [Display(Name = "Medicine Name")]
        public string Name { get; set; } = null!;


        [Required]
        public string Category { get; set; } = null!; 


        [Range(1, 70, ErrorMessage = "Quantity must be between 1 and 70")]
        public int Quantity { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Expiry Date")]
        public DateTime ExpiryDate { get; set; }


        [MinLength(30)]
        public string? Description { get; set; }

        public MedicineStatus Status { get; set; }

        #endregion

        #region Relationships

        // User Relationship
        public int DonorId { get; set; }
        public User Donor { get; set; } = null!;


        // DonationRequest Relationship
        public ICollection<DonationRequest> DonationRequests { get; set; } = new HashSet<DonationRequest>();

        #endregion

    }
}
