using DonatingmedicineDAL.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore; 
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace DonatingmedicineDAL.Data.Context
{
    public class DonatingmedicineDBContext : IdentityDbContext<User, IdentityRole<int>, int>
    {
        public DonatingmedicineDBContext(DbContextOptions<DonatingmedicineDBContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            modelBuilder.Entity<User>().HasQueryFilter(u => !u.IsDeleted);
            modelBuilder.Entity<Medicine>().HasQueryFilter(m => !m.IsDeleted);
            modelBuilder.Entity<DonationRequest>().HasQueryFilter(dr => !dr.IsDeleted);
        }

        #region DBSet

        public DbSet<DonationRequest> DonationRequests { get; set; }
        public DbSet<Medicine> Medicines { get; set; }

        #endregion
    }
}