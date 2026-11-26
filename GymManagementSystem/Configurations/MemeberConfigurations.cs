using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Configurations
{
    public class MemeberConfigurations:GymUserConfigurations<Memeber>,IEntityTypeConfiguration<Memeber>
    {
        public new void Configure(EntityTypeBuilder<Memeber> builder)
        {

            builder.Property(E => E.CreatedAt)
                    .HasDefaultValueSql("GETDATE()")
                    .HasColumnName("JoinDate");

            base.Configure(builder);
        }

       
    }
}
