using Education_Platform.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Education_Platform.Configuration;

public class AcademicYearCourseConfiguration : IEntityTypeConfiguration<AcademicYearCourse>
{
    public void Configure(EntityTypeBuilder<AcademicYearCourse> builder)
    {
        builder.HasKey(ayc => new { ayc.AcademicYearId, ayc.CourseId });

        builder.HasOne(ayc => ayc.AcademicYear)
            .WithMany(ay => ay.AcademicYearCourses)
            .HasForeignKey(ayc => ayc.AcademicYearId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(ayc => ayc.Course)
            .WithMany(c => c.AcademicYearCourses)
            .HasForeignKey(ayc => ayc.CourseId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

