using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Configurations
{
    public class TrainnerConfigurations :GymUserConfigurations<Trainner>, IEntityTypeConfiguration<Trainner>
    {
        public new void Configure(EntityTypeBuilder<Trainner> builder)
        {

            builder.Property(E => E.CreatedAt)
                    .HasDefaultValueSql("GETDATE()");

            base.Configure(builder);
        }
    }
}
