using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace ProductionManagementSystem.Repositories
{
    public class GenericRepository<TEntity> where TEntity : class
    {
        protected ProductionManagementDBEntities CreateContext()
        {
            return DbContextFactory.Create();
        }

        protected virtual DbSet<TEntity> GetSet(ProductionManagementDBEntities context)
        {
            return context.Set<TEntity>();
        }

        public virtual List<TEntity> GetAll()
        {
            using (var context = CreateContext())
            {
                return GetSet(context).ToList();
            }
        }

        public virtual TEntity Add(TEntity entity)
        {
            using (var context = CreateContext())
            {
                GetSet(context).Add(entity);
                context.SaveChanges();
                return entity;
            }
        }

        public virtual void Update(TEntity entity)
        {
            using (var context = CreateContext())
            {
                context.Entry(entity).State = EntityState.Modified;
                context.SaveChanges();
            }
        }

        public virtual void DeleteById(int id)
        {
            using (var context = CreateContext())
            {
                var entity = GetSet(context).Find(id);
                if (entity == null)
                {
                    return;
                }

                GetSet(context).Remove(entity);
                context.SaveChanges();
            }
        }
    }
}
