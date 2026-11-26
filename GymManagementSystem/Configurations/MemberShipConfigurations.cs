using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Configurations
{
    public class MemberShipConfigurations : IEntityTypeConfiguration<MemberShip>
    {
        public void Configure(EntityTypeBuilder<MemberShip> builder)
        {
            builder.HasKey(E => E.Id);

            builder.Property(E => E.CreatedAt)
                    .HasDefaultValueSql("GETDATE()");

            builder.Ignore(E => E.Status);

            builder.HasOne(M => M.Plan)
                    .WithMany(P => P.PlanSubsriptions)
                    .HasForeignKey(M => M.PlanId)
                    .OnDelete(DeleteBehavior.Restrict);
           
            builder.HasOne(M => M.Memeber)
                    .WithMany(P => P.MemberSubscriptions)
                    .HasForeignKey(M => M.MemberId)
                    .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
