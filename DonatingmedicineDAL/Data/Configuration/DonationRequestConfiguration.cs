using DonatingmedicineDAL.Entities;
using DonatingmedicineDAL.Entities.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DonatingmedicineDAL.Data.Configuration
{
    public class DonationRequestConfiguration : IEntityTypeConfiguration<DonationRequest>
    {
        public void Configure(EntityTypeBuilder<DonationRequest> builder)
        {

            #region Attribute

            builder.Property(dr => dr.Notes)
                   .IsRequired(false)
                   .HasMaxLength(300);

            builder.Property(dr => dr.Status)
                .HasDefaultValue(DonationStatus.Pending)
                .IsRequired(); 

            #endregion

            #region Relationships

            // Relationship with Medicine

            builder.HasOne(DR => DR.Medicine)
                   .WithMany(M => M.DonationRequests)
                   .HasForeignKey(dr => dr.MedicineId)
                   .OnDelete(DeleteBehavior.ClientSetNull);



            // Relationship with Recipient (User)

            builder.HasOne(DR => DR.User)
           .WithMany(U => U.UserDonationRequest)
           .HasForeignKey(DR => DR.UserId)
           .OnDelete(DeleteBehavior.Restrict);


            #endregion

        }
    }
}
