using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Configurations
{
    public class PlanConfigurations : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.ToTable(E =>
            {
                E.HasCheckConstraint("Check_Plan_Duration", "DurationDays BETWEEN 1 AND 365");
            });


            builder.Property(E => E.CreatedAt)
                    .HasDefaultValueSql("GETDATE()");
        }
    }
}
