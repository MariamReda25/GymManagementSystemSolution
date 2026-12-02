using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.Entities
{
    public class Plan:BaseEntity
    {
        public string Name { get; set; } = default!;

        
        public string Description { get; set; } = default!;

        public int DurationDays { get; set; }

        public decimal Price { get; set; }

        public bool IsActive { get; set; } = default!;

        #region Plan-MemberShip

        public ICollection<MemberShip> PlanSubsriptions { get; set; } = default!;
        #endregion

    }
}
