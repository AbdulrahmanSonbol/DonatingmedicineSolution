using DonatingmedicineDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DonatingmedicineDAL.Reposotories.interfaces
{
    public interface IGenericRepository<TEntity> where TEntity : BaseEntity, new()
    {

        Task<IEnumerable<TEntity>> GetAll(Func<TEntity, bool>? condition = null!);

        Task<TEntity?> GetById(int id);

        Task Add(TEntity entity);

        void Update(TEntity entity);

        void Delete(TEntity entity);

    }
}
