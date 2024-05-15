using KhanExpress.SPA.Entities;

namespace KhanExpress.SPA.Services
{
    public interface ICurryService
    {
        IEnumerable<Curry> GetCurries();
        Curry GetCurry(int id);
    }
}