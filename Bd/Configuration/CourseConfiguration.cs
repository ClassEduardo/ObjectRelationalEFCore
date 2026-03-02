using Bd.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bd.Configuration;

public class CourseConfiguration : IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> builder)
    {
        builder.ToTable("Courses");

        builder.Property(s => s.Title)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(s => s.MaxNumberOfStudents)
            .IsRequired()
            .HasMaxLength(256);

        builder.HasMany(s => s.Enrollments)
            .WithOne(e => e.Course)
            .HasForeignKey(e => e.CourseId);
    }
}