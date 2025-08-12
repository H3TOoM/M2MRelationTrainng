using M2MRelation.Data;
using M2MRelation.Repository.Base;

namespace M2MRelation.Repository
{
    public class UnitOfWork : IUnitOfWork
    {

        // Store repositories for each entity type to avoid creating them multiple times
        private readonly Dictionary<Type, object> _repositories = new();


        private readonly AppDbContext _context;
        public UnitOfWork(AppDbContext context)
        {
            _context = context;
        }
        public void Dispose()
        {
            _context.Dispose();
        }

        public IRepository<TEntity> Repository<TEntity>() where TEntity : class
        {
            var type = typeof(TEntity);

            // If repository for this entity doesn't exist, create and store it
            if (!_repositories.ContainsKey(type))
            {
                var repoInstance = new MainRepoistory<TEntity>(_context);
                _repositories[type] = repoInstance;
            }

            return (IRepository<TEntity>)_repositories[type];
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
