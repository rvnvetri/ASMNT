using Microsoft.EntityFrameworkCore;

namespace ASMNT.Server.Repositories
{
    public interface IBaseRepository<T, in TPk> where T : class
    {
        // Get all entities as IQueryable
        IQueryable<T> Query();

      

        // Add new entity
        Task<T> Add(T entity);

        //// Add multiple entities
        //Task AddRangeAsync(IEnumerable<T> entities);

        // Update entity
        void Update(T entity);

        //// Remove entity
        //void Remove(T entity);

        //// Remove by key
        //Task RemoveByIdAsync(object id);

        // Save changes (optional, if not using Unit of Work)
        Task<int> SaveChangesAsync();
    }
    public abstract class BaseRepository<T, TPk> : IBaseRepository<T, TPk> where T : class
    {
        private DbContext DbContext { get; }
        protected DbSet<T> DbSet { get; }

        public BaseRepository(DbContext context)
        {
            DbContext = context;
            DbSet = DbContext.Set<T>();
        }
        public virtual IQueryable<T> Query()
        {
            return DbSet.AsQueryable();
        }
        //public IQueryable<T> Query()
        //{
        //    return _dbSet.AsNoTracking();
        //}

        //public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
        //{
        //    return await _dbSet.Where(predicate).ToListAsync();
        //}

        //public async Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate)
        //{
        //    return await _dbSet.FirstOrDefaultAsync(predicate);
        //}

        //public async Task<T?> GetByIdAsync(object id)
        //{
        //    return await _dbSet.FindAsync(id);
        //}

        public async Task<T> Add(T entity)
        {
            await DbContext.Set<T>().AddAsync((T)ModifyEntity(entity));
            return entity;
        }
        public async Task<T?> GetById(TPk id)
        {
            return await DbContext.Set<T>().FindAsync(id);            
        }

        public async Task<List<T>> ListAsync()
        {
            return await DbSet.AsQueryable().ToListAsync();
        }

        private object ModifyEntity(object entity)
        {
            RemoveEmptyString(entity);
            return entity;
        }

        private void RemoveEmptyString(object entity)
        {
            foreach(var property in typeof(T).GetProperties())
            {
                var value = property.GetValue(entity, null);
                if(property.PropertyType == typeof(string) && value != null && value.ToString() == string.Empty)
                {
                    property.SetValue(entity, null);
                }
            }
        }
        //public async Task AddRangeAsync(IEnumerable<T> entities)
        //{
        //    await _dbSet.AddRangeAsync(entities);
        //}

        public void Update(T entity)
        {
            entity = (T)ModifyEntity(entity);
            DbContext.Entry(entity).State = EntityState.Modified;
        }

        //public void Remove(T entity)
        //{
        //    _dbSet.Remove(entity);
        //}

        //public async Task RemoveByIdAsync(object id)
        //{
        //    var entity = await GetByIdAsync(id);
        //    if (entity != null)
        //    {
        //        _dbSet.Remove(entity);
        //    }
        //}

        public async Task<int> SaveChangesAsync() => await DbContext.SaveChangesAsync();
        
    }
}
