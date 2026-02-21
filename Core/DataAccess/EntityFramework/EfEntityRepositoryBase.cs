using Core.Entities.Entity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Core.DataAccess.EntityFramework
{
    public class EfEntityRepositoryBase<Tcontext, TEntity> : IEntityRepository<TEntity>
        where TEntity : class, IEntity, new()
        where Tcontext : DbContext
    {
        protected readonly Tcontext _context;
        public EfEntityRepositoryBase(Tcontext tcontext)
        {
                _context = tcontext;
        }
        public Task<int> Add(TEntity entity)
        {
                var entityAdded = _context.Entry(entity);
                entityAdded.State = EntityState.Added;
                return _context.SaveChangesAsync();
        }

        public bool Delete(TEntity entity)
        {
            try
            {
                    var entityAdded = _context.Entry(entity);
                    entityAdded.State = EntityState.Deleted;
                    _context.SaveChanges();
                    return true;
            }
            catch (Exception)
            {
                return false;
            }


        }

        public TEntity Get(Expression<Func<TEntity, bool>> filter)
        {
                return _context.Set<TEntity>().SingleOrDefault(filter);
        }

        public List<TEntity> GetAll(Expression<Func<TEntity, bool>> filter = null)
        {
                return filter == null ? _context.Set<TEntity>().ToList() : _context.Set<TEntity>().Where(filter).ToList();
        }

        public bool Update(TEntity entity)
        {

                var entityAdded = _context.Entry(entity);
                entityAdded.State = EntityState.Modified;
                _context.SaveChanges();
                return true;

        }
    }
}
