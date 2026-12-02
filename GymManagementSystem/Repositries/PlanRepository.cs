using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Contract;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Repositries
{
    public class PlanRepository:IPlanRepository
    {
        private GymContext _dbContext;

        public PlanRepository(GymContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct=default)
        {
            var plans = await _dbContext.Plans.AsNoTracking().ToListAsync(ct);
            return plans;
        }

       public async Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Plans.FindAsync([id], ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct)
        {
            try
            {
              return await _dbContext.SaveChangesAsync() ;

            }catch(DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }
    }
}
