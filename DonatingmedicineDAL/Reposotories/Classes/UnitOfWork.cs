using DonatingmedicineDAL.Data.Context;
using DonatingmedicineDAL.Entities;
using DonatingmedicineDAL.Reposotories.interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DonatingmedicineDAL.Reposotories.Classes
{
    public class UnitOfWork(DonatingmedicineDBContext dbContext) : IUnitOfWork
    {
        private readonly Dictionary<Type, object> _repositories = []; 

        public IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity, new()
        {
            var entityType = typeof(TEntity);

            if (_repositories.TryGetValue(entityType, out var repo))
                return (IGenericRepository<TEntity>)repo;

            var newRepo = new GenericRepository<TEntity>(dbContext);
            _repositories[entityType] = newRepo;

            return newRepo;
        }

        public async Task<int> SaveChange() => await dbContext.SaveChangesAsync();

        public void Dispose() => dbContext.Dispose();

    }
}

