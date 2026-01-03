using DonatingmedicineDAL.Data.Context;
using DonatingmedicineDAL.Entities;
using DonatingmedicineDAL.Reposotories.interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DonatingmedicineDAL.Reposotories.Classes
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity, new()
    {
        private readonly DonatingmedicineDBContext _dbcontext;

        public GenericRepository(DonatingmedicineDBContext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public async Task Add(TEntity entity)
        {
            await _dbcontext.Set<TEntity>().AddAsync(entity);
        }

        public void Delete(TEntity entity)
        {
            _dbcontext.Set<TEntity>().Remove(entity);
        }

        public async Task<IEnumerable<TEntity>> GetAll(Func<TEntity, bool>? condition = null!)
        {
            if (condition != null)
                return _dbcontext.Set<TEntity>().Where(condition).ToList(); 

            return await _dbcontext.Set<TEntity>().ToListAsync();
        }

        public async Task<TEntity?> GetById(int id)
        {
            return await _dbcontext.Set<TEntity>().FindAsync(id);
        }

        public void Update(TEntity entity)
        {
            _dbcontext.Set<TEntity>().Update(entity);
        }
    }
}
