using ClinicManagement.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicManagement.Configurations
{
    public class DoctorConfiguration : IEntityTypeConfiguration<Doctor>
    {
        public void Configure(EntityTypeBuilder<Doctor> builder)
        {
            builder.Property(d => d.FullName).IsRequired().HasMaxLength(100);

            builder.Property(d => d.Email).IsRequired().HasMaxLength(100);
            builder.HasIndex(d => d.Email).IsUnique().HasFilter("[IsDeleted] = 0");

            builder.Property(d => d.Phone).IsRequired().HasMaxLength(20);
            builder.HasIndex(d => d.Phone).IsUnique().HasFilter("[IsDeleted] = 0");

            // Deleted doctors are hidden from all queries
            builder.HasQueryFilter(d => !d.IsDeleted);

            // Enum saved as text ("Consultant"), not as a number (0)
            builder.Property(d => d.Title).HasConversion<string>().HasMaxLength(20);

            // Clinic (1) --- (M) Doctor, no cascade delete
            builder.HasOne(d => d.Clinic)
                   .WithMany(c => c.Doctors)
                   .HasForeignKey(d => d.ClinicId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
