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
    internal class MedicineConfiguration : IEntityTypeConfiguration<Medicine>
    {
        public void Configure(EntityTypeBuilder<Medicine> builder)
        {

            #region Attribute

            builder.HasKey(x => x.Id);

            builder.Property(m => m.Name)
                .IsRequired()
                .HasMaxLength(70);

            builder.Property(m => m.Description)
                .HasMaxLength(300);

            builder.Property(m => m.Category)
                .IsRequired()
                .HasMaxLength(70);

            builder.Property(m => m.ExpiryDate)
                .HasColumnType("date");

            builder.Property(m => m.Quantity)
                .IsRequired();

            builder.Property(m => m.Status)
                .HasDefaultValue(MedicineStatus.Available);
            
            #endregion

            #region Relationships

            // Medicine - User (Donor) : Many-to-One

            builder.HasOne(M => M.Donor)             
           .WithMany(U => U.UserMedicines)   
           .HasForeignKey(M => M.DonorId)   
           .OnDelete(DeleteBehavior.Cascade); 

            #endregion

        }
    }
}
