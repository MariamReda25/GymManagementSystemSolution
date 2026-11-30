using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Contract;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositries
{
    // Primary Constructor Injection
    //public class MembershipRepository(GymContext dbContext) : IMemebershipRepository
    public class MembershipRepository : IMemebershipRepository
    {

        // Constructor Injection
        private readonly GymContext _dbContext;
        public MembershipRepository(GymContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct)
        {
            return await _dbContext.MemberShips.AnyAsync(predicate,ct);
        }
    }
}
