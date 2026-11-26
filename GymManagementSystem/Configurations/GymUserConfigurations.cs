using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Configurations
{
    public class GymUserConfigurations<T> : IEntityTypeConfiguration<T> where T:GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(E => E.Name)
                .HasColumnType("varchar")
                .HasMaxLength(50);

            builder.Property(E => E.Email)
                .HasColumnType("varchar")
                .HasMaxLength(100);

            builder.Property(E => E.Phone)
                .HasColumnType("varchar")
                .HasMaxLength(11);

            builder.HasIndex(E => E.Email).IsUnique();
            builder.HasIndex(E => E.Phone).IsUnique();

            builder.ComplexProperty(E => E.Address);

            builder.ToTable(E =>
            {
                E.HasCheckConstraint("Check_Email_Format", "Email LIKE '%_@_%._%'");
                E.HasCheckConstraint("Check_Phone_Format", "Len(Phone)=11 AND (Phone Like '010%' OR Phone Like '011%' OR Phone Like '012%' OR Phone Like '015%')");
            });
        }
    }
}
