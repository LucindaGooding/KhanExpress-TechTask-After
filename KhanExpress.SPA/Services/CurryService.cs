using KhanExpress.SPA.Database;
using KhanExpress.SPA.Entities;

namespace KhanExpress.SPA.Services
{
    public class CurryService : ICurryService
    {
        private readonly ApplicationDbContext _dbContext;

        public CurryService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IEnumerable<Curry> GetCurries() => _dbContext.Curries;

        public Curry GetCurry(int id) => _dbContext.Curries.First(c => c.Id == id);
    }
}
