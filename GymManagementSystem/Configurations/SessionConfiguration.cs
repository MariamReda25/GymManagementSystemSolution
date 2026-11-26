using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Configurations
{
    public class SessionConfiguration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.ToTable(E => {

                E.HasCheckConstraint("Check_Session_Capacity", "Capacity BETWEEN 1 AND 25");
                E.HasCheckConstraint("Check_Start_End", "EndDate > StartDate");
            });

            builder.Property(E => E.CreatedAt)
                    .HasDefaultValueSql("GETDATE()");

            builder.HasOne(S =>S.Trainner)
                    .WithMany(T => T.Sessions)
                    .HasForeignKey(S => S.TrainnerId)
                    .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
