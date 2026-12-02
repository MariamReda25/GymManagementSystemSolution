using GymManagementSystem.Repositories.Contract;
using GymManagementSystem.Services.Contract;
using GymManagementSystem.ViewModels.PlanVMs;

namespace GymManagementSystem.Services
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMemebershipRepository _memberRepository;


        public PlanService(IPlanRepository planRepository, IMemebershipRepository memebershipRepository)
        {
            _planRepository = planRepository;
            _memberRepository = memebershipRepository;

        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync();

            // Manual Mapping
            var plansViewModels = plans.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive
            });

            return plansViewModels;
        }

        public async Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);

            // Bussiness Validation
            if (plan is null || !plan.IsActive)
                return null;

            
            if (await HasCurrentActiveMembershipAsync(id, ct))
                return null;

            var planToUpdate = new UpdatePlanViewModel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                Price = plan.Price,
                DurationDays = plan.DurationDays,
            };

            return planToUpdate;
        }

        public async Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel updatedPlan, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);

            // Bussiness Validation
            
            if (plan is null || !plan.IsActive)
                return false;


            if (await HasCurrentActiveMembershipAsync(id,ct))
                return false;


            // Update Plan
            plan.Price = updatedPlan.Price;
            plan.DurationDays = updatedPlan.DurationDays;
            plan.Description = updatedPlan.Description;

            plan.UpdatedAt = DateTime.Now;

            return await _planRepository.UpdateAsync(ct) > 0;

        }

        private async Task<bool> HasCurrentActiveMembershipAsync(int id,CancellationToken ct)
        {
            // Plan has Memberships "Retrive memberships with Id and Check EndDate"
            var hasActivememberships = await _memberRepository.AnyAsync(membership => membership.Id == id && membership.EndDate > DateTime.Now, ct);
            return hasActivememberships;
        }
    }
}
