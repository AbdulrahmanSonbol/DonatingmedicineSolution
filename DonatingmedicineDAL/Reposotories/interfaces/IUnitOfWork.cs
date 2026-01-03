using DonatingmedicineDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DonatingmedicineDAL.Reposotories.interfaces
{
    public interface IUnitOfWork : IDisposable
    {

        IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity, new();

        Task<int> SaveChange();
    }
}
