using Education_Platform.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Education_Platform.Configuration;

public class TeacherCourseConfiguration : IEntityTypeConfiguration<TeacherCourse>
{
    public void Configure(EntityTypeBuilder<TeacherCourse> builder)
    {
        builder.HasKey(tc => new { tc.TeacherId, tc.CourseId });

        builder.HasOne(tc => tc.Teacher)
            .WithMany(t => t.TeacherCourses)
            .HasForeignKey(tc => tc.TeacherId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(tc => tc.Course)
            .WithMany(c => c.TeacherCourses)
            .HasForeignKey(tc => tc.CourseId)
            .OnDelete(DeleteBehavior.Cascade);

        // Optional: If School_ClassId can be null, you might want to handle it accordingly
        builder.HasOne(tc => tc.School_Class)
            .WithMany(sc => sc.teaherAndSchoolClasses)
            .HasForeignKey(tc => tc.School_ClassId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

