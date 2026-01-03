using DonatingmedicineDAL.Entities.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DonatingmedicineDAL.Entities
{
    public class DonationRequest : BaseEntity
    {

        #region Attribute

        [Display(Name = "Request Status")]
        public DonationStatus Status { get; set; }

        [Required]
        [Range(1, 3, ErrorMessage = "Quantity must be between 1 and 3")]
        public int Quantity { get; set; }

        [MinLength(30)]
        [Display(Name = "Notes")]
        public string? Notes { get; set; } = null!;

        #endregion

        #region Relationship

        // Medicine Relationship
        public int MedicineId { get; set; }
        public Medicine Medicine { get; set; } = null!;


        // User Relationship
        public int UserId { get; set; }
        public User User { get; set; } = null!;

        #endregion

    }
}
