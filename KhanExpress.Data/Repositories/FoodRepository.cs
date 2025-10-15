using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KhanExpress.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace KhanExpress.Data.Repositories
{
    public class FoodRepository : IFoodRepository
    {
        private readonly ApplicationDbContext _context;

        public FoodRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Curry>> GetCurriesAsync() => await _context.Curries.ToListAsync();
        public async Task<List<Rice>> GetRicesAsync() => await _context.Rices.ToListAsync();
        public async Task<List<Naan>> GetNaansAsync() => await _context.Naans.ToListAsync();

        public async Task<FoodItem?> GetFoodItemByIdAsync<T>(int id) where T : FoodItem
        {
            return await _context.Set<T>().FindAsync(id);
        }
    }
}
