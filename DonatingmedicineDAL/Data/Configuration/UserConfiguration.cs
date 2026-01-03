using DonatingmedicineDAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DonatingmedicineDAL.Data.Configuration
{
    internal class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {

            #region Attribute

            builder.HasKey(u => u.Id);

            builder.Property(u => u.FullName)
                    .IsRequired()
                    .HasMaxLength(70);

            builder.Property(u => u.Address)
                .IsRequired()
                .HasMaxLength(70);

            builder.Property(u => u.City)
                .IsRequired()
                .HasMaxLength(70);

            builder.Property(u => u.UserType)
                .IsRequired();

            #endregion

            #region Relationships

            builder.HasMany(u => u.UserMedicines)
                   .WithOne(m => m.Donor)
                   .HasForeignKey(m => m.DonorId)
                   .OnDelete(DeleteBehavior.Cascade);

            
            builder.HasMany(u => u.UserDonationRequest)
                   .WithOne(dr => dr.User)
                   .HasForeignKey(dr => dr.UserId)
                   .OnDelete(DeleteBehavior.Restrict);

            #endregion

        }
    }
}
