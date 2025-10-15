using KhanExpress.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KhanExpress.Data.Repositories
{
    public interface IFoodRepository
    {
        Task<List<Curry>> GetCurriesAsync();
        Task<List<Rice>> GetRicesAsync();
        Task<List<Naan>> GetNaansAsync();
        Task<FoodItem?> GetFoodItemByIdAsync<T>(int id) where T : FoodItem;
    }
}
