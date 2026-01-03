using DonatingmedicineDAL.Entities.Enums;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DonatingmedicineDAL.Entities
{
    public class User : IdentityUser<int>
    {

        #region Attribute

        [Required(ErrorMessage = "Full Name is required")]
        [StringLength(70, MinimumLength = 2, ErrorMessage = "Full Name must be between 2 and 70 characters")]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone Number is required")]
        [RegularExpression(@"^01[0125][0-9]{8}$", ErrorMessage = "Invalid Egyptian Phone Number (must be 11 digits starting with 010, 011, 012, or 015)")]
        [Display(Name = "Phone Number")]
        public override string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Address is required")]
        [StringLength(200, MinimumLength = 10)] 
        [Display(Name = "Detailed Address")]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "City is required")]
        [StringLength(50, MinimumLength = 3)]
        [Display(Name = "City/Governorate")]
        public string City { get; set; } = string.Empty;

        [Required(ErrorMessage = "User Type must be selected")]
        [Display(Name = "User Role")]
        public UserType UserType { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool IsDeleted { get; set; }
        #endregion

        #region Relationships

        // Medicine Relationship
        public ICollection<Medicine> UserMedicines { get; set; } = new HashSet<Medicine>();


        // DonationRequest Relationship
        public ICollection<DonationRequest> UserDonationRequest { get; set;} = new HashSet<DonationRequest>();

        #endregion

    }
}
